extends Node

const MAX_MATCHES := 32
const JOIN_GRACE_SECONDS := 5.0
const WORLD := preload("res://Scenes/World.tscn")

var arenas: Dictionary = {}
var matches_by_peer: Dictionary = {}
var awaiting_entry: Dictionary = {}

func _ready():
 Network.entry_requested.connect(_entry)
 Network.vote_received.connect(_vote)
 multiplayer.peer_connected.connect(_await_entry)
 multiplayer.peer_disconnected.connect(_left)
 if Network.start(true) != OK:
  $BackendBridge.set_process(false)
  get_tree().quit(1)

func _await_entry(peer: int):
 var timer := get_tree().create_timer(JOIN_GRACE_SECONDS)
 awaiting_entry[peer] = timer
 await timer.timeout
 if awaiting_entry.get(peer) == timer:
  awaiting_entry.erase(peer)
  multiplayer.multiplayer_peer.disconnect_peer(peer)

func _entry(peer: int, key: String, ticket: String, skin: int, username: String):
 if not awaiting_entry.has(peer): return
 awaiting_entry.erase(peer)
 var arena = arenas.get(key)
 if arena != null and (arena.world.closing or arena.world.players.size() >= 2):
  multiplayer.multiplayer_peer.disconnect_peer(peer)
  return
 if key.is_empty():
  var enet := multiplayer.multiplayer_peer as ENetMultiplayerPeer
  if not ticket.is_empty() or enet.get_peer(peer).get_remote_address() not in ["127.0.0.1", "::1"]:
   multiplayer.multiplayer_peer.disconnect_peer(peer)
   return
 elif not $BackendBridge.admit(peer, key, ticket):
  multiplayer.multiplayer_peer.disconnect_peer(peer)
  return
 if arena == null: arena = _create_arena(key)
 matches_by_peer[peer] = key
 arena.world.join_player(peer, skin, username)

func _create_arena(key: String) -> Dictionary:
 # Each match needs its own physics space, including its copy of the map.
 var viewport := SubViewport.new()
 viewport.render_target_update_mode = SubViewport.UPDATE_DISABLED
 viewport.world_2d = World2D.new()
 add_child(viewport)
 var world := WORLD.instantiate()
 world.host = self
 world.session_key = key
 viewport.add_child(world)
 var arena := {"viewport": viewport, "world": world}
 arenas[key] = arena
 return arena

func _left(peer: int):
 awaiting_entry.erase(peer)
 if not matches_by_peer.has(peer): return
 var key: String = matches_by_peer[peer]
 matches_by_peer.erase(peer)
 Network.inputs.erase(peer)
 if not arenas.has(key): return
 arenas[key].world.player_left(peer)
 close_match(key)

func _vote(peer: int, accept: bool):
 if matches_by_peer.has(peer):
  arenas[matches_by_peer[peer]].world.vote(peer, accept)

func close_match(key: String, notify_backend := true):
 if not arenas.has(key):
  if notify_backend: $BackendBridge.end_session(key)
  return
 var arena: Dictionary = arenas[key]
 var world = arena.world
 if world.closing: return
 world.closing = true
 world.set_physics_process(false)
 for peer in world.players:
  if peer in multiplayer.get_peers(): Network.return_to_launcher.rpc_id(peer)
 if notify_backend: $BackendBridge.end_session(key)
 await get_tree().create_timer(0.5).timeout
 for peer in world.players.keys():
  matches_by_peer.erase(peer)
  Network.inputs.erase(peer)
  if peer in multiplayer.get_peers(): multiplayer.multiplayer_peer.disconnect_peer(peer)
 arenas.erase(key)
 arena.viewport.queue_free()

func report(key: String, winner: int, reason: String):
 $BackendBridge.report(key, winner, reason)
