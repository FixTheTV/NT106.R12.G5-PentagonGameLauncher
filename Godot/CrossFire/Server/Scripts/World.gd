extends Node2D

const PLAYER = preload("res://Scenes/Player.tscn")
var host: Node
var session_key: String
var players: Dictionary = {}
const MOVEMENT = preload("res://Scripts/Movement.gd")
var server_tick := 0
var votes := {}
var closing := false

func _ready():
 $MatchManager.world = self

func join_player(id: int, skin: int, username: String):
 var slot := players.size()
 var player = PLAYER.instantiate()
 player.arena_bounds = Rect2($ArenaBounds.bounds)
 player.position = $SpawnLeft.position if slot == 0 else $SpawnRight.position
 player.set_meta("slot", slot)
 player.set_meta("peer_id", id)
 player.set_meta("skin", skin if skin in [1, 2, 3] else 2)
 player.set_meta("username", username.strip_edges().left(40))
 $Players.add_child(player)
 players[id] = player
 reset_input(id, Vector2i.ZERO)
 $MatchManager.joined()

func player_left(id: int):
 if not closing: $MatchManager.leaving(id)
 players[id].queue_free()
 players.erase(id)

func vote(id: int, accept: bool):
 if closing or $MatchManager.phase != "finished" or not players.has(id): return
 if not accept:
  host.close_match(session_key)
  return
 votes[id] = true
 if votes.size() == 2:
  votes.clear()
  $MatchManager.phase = "waiting"
  $MatchManager.joined()

func send_to_players(method: StringName, args: Array):
 for peer in players:
  Network.callv("rpc_id", [peer, method] + args)

func report_result(winner: int, reason: String):
 host.report(session_key, winner, reason)

func reset_input(id: int, epoch: Vector2i):
 Network.inputs[id] = {
  "epoch": epoch, "pending": {}, "received_tick": -1, "last_processed_tick": -1,
  "angle": 0.0, "fire": false, "time": -1000
 }

func combat_epoch() -> Vector2i:
 return Vector2i($MatchManager.match_id, $MatchManager.round_number)

func _physics_process(delta: float):
 server_tick += 1
 var step := MOVEMENT.step_seconds()
 $MatchManager.tick(delta)
 for id in players:
  var command: Dictionary = Network.inputs[id]
  if $MatchManager.phase == "combat": players[id].advance_reload(delta)
  var direction := Vector2.ZERO
  command.fire = false
  var can_move: bool = $MatchManager.phase == "combat" and players[id].health > 0 and Time.get_ticks_msec() - command.time < 300
  if can_move and not command.pending.is_empty():
   var tick: int = command.pending.keys().min()
   var input: Array = command.pending[tick]
   direction = input[0]
   command.angle = input[1]
   command.fire = input[2]
   command.pending.erase(tick)
   command.last_processed_tick = tick
  elif not can_move:
   command.pending.clear()
  players[id].simulate(direction, command.angle, step)
 for id in players:
  if $MatchManager.phase != "combat": break
  var command: Dictionary = Network.inputs[id]
  if command.get("fire",false) and Time.get_ticks_msec()-command.time < 300:
   $Combat.try_fire(id,players[id],command.angle)
   $MatchManager.resolve_death()
 if server_tick % 3 == 0:
  var rows: Array = []
  for id in players:
   rows.append([id,players[id].position,players[id].velocity,players[id].aim_angle,players[id].health,players[id].weapon.weapon_id,$MatchManager.match_id,$MatchManager.round_number,players[id].ammo,players[id].weapon.magazine_size,players[id].reload_left,players[id].get_meta("skin"),players[id].get_meta("username"),Network.inputs[id].last_processed_tick])
  if not rows.is_empty(): send_to_players(&"snapshot", [server_tick, rows])
