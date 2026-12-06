extends Node
var is_server := false
var _connection = preload("res://Scripts/LanGameConnection.gd").new()
var inputs: Dictionary = {}
var sequence := 0
var last_snapshot_tick := -1
signal state_received(server_tick: int, rows: Array)
signal shot_received(epoch: Vector2i, shooter: int, weapon_id: int, traces: Array, impacts: Dictionary)
signal connection_status(message: String)
func start(server: bool):
 is_server = server
 var peer := ENetMultiplayerPeer.new()
 var host := "127.0.0.1"
 var port := 7778
 for arg in OS.get_cmdline_user_args():
  if arg.begins_with("--server-ip="): host = arg.trim_prefix("--server-ip=")
  if arg.begins_with("--server-port="): port = int(arg.trim_prefix("--server-port="))
 if not server:
  multiplayer.connected_to_server.connect(submit_entry)
  multiplayer.connected_to_server.connect(func(): connection_status.emit("Connected | WASD / arrows: move | Mouse: aim | Left click: fire"))
  multiplayer.server_disconnected.connect(func(): state_received.emit(last_snapshot_tick, []); connection_status.emit("Server disconnected. Restart client to reconnect."); multiplayer.multiplayer_peer = null)
  _connection.trying_lan.connect(func(): connection_status.emit("Đang thử kết nối qua LAN..."))
  _connection.exhausted.connect(func(message: String): connection_status.emit(message))
  _connection.start(multiplayer, get_tree(), host, port)
  return
 var err := peer.create_server(port,2)
 if err != OK:
  connection_status.emit("Network error: " + error_string(err))
  push_error(error_string(err))
  return
 multiplayer.multiplayer_peer = peer
 print("TOPDOWN SERVER READY UDP ",port)
func next_input_tick() -> int:
 sequence += 1
 return sequence

func send_input(epoch: Vector2i, commands: Array):
 if not multiplayer.has_multiplayer_peer() or multiplayer.multiplayer_peer.get_connection_status() != MultiplayerPeer.CONNECTION_CONNECTED: return
 input_state.rpc_id(1, epoch, commands)

@rpc("any_peer", "call_remote", "unreliable_ordered", 1)
func input_state(epoch: Vector2i, commands: Array):
 if not is_server or commands.is_empty() or commands.size() > 4: return
 var id := multiplayer.get_remote_sender_id()
 if not inputs.has(id): return
 var state: Dictionary = inputs[id]
 if state.epoch != epoch: return
 var packets: Array = []
 for command in commands:
  if not command is Array or command.size() != 4: return
  if not command[0] is int or not command[1] is Vector2 or not command[2] is float or not command[3] is bool: return
  if command[0] < 1 or not command[1].is_finite() or not is_finite(command[2]): return
  if not packets.is_empty() and command[0] <= packets.back()[0]: return
  packets.append(command)
 var newest: Array = packets.back()
 if newest[0] <= state.received_tick: return
 state.received_tick = newest[0]
 state.angle = wrapf(newest[2], -PI, PI)
 state.fire = newest[3]
 state.time = Time.get_ticks_msec()
 for command in packets:
  var tick: int = command[0]
  if tick > state.last_processed_tick:
   state.pending[tick] = command[1].limit_length(1.0)
 while state.pending.size() > 12:
  state.pending.erase(state.pending.keys().min())

@rpc("authority", "call_remote", "unreliable_ordered", 2)
func snapshot(server_tick: int, rows: Array):
 if is_server or server_tick <= last_snapshot_tick: return
 last_snapshot_tick = server_tick
 state_received.emit(server_tick, rows)

@rpc("authority", "call_remote", "reliable", 3)
func shot(epoch: Vector2i, shooter: int, weapon_id: int, traces: Array, impacts: Dictionary):
 if not is_server: shot_received.emit(epoch, shooter, weapon_id, traces, impacts)

signal match_received(state: Dictionary)
@rpc("authority", "call_remote", "reliable", 4)
func match_state(state: Dictionary):
 if not is_server: match_received.emit(state)

signal entry_requested(peer: int, match_key: String, ticket: String, skin: int, username: String)
signal vote_received(peer: int, accept: bool)
signal returning
@rpc("any_peer","call_remote","reliable")
func enter_series(match_key: String, ticket: String, skin: int, username: String):
 if is_server: entry_requested.emit(multiplayer.get_remote_sender_id(),match_key,ticket,skin,username)
@rpc("any_peer","call_remote","reliable")
func vote_rematch(accept: bool):
 if is_server: vote_received.emit(multiplayer.get_remote_sender_id(),accept)
@rpc("authority","call_remote","reliable")
func return_to_launcher():
 if not is_server: returning.emit()

func submit_entry():
 var key := ""
 var ticket := ""
 var skin := 2
 var username := ""
 for arg in OS.get_cmdline_user_args():
  if arg.begins_with("--match-id="): key = arg.trim_prefix("--match-id=")
  if arg.begins_with("--join-ticket="): ticket = arg.trim_prefix("--join-ticket=")
  if arg.begins_with("--character-id="): skin = arg.trim_prefix("--character-id=").to_int()
  if arg.begins_with("--player-name="): username = arg.trim_prefix("--player-name=")
 enter_series.rpc_id(1,key,ticket,skin,username)
