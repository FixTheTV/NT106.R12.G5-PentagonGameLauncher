extends Node
const MAX_ROUNDS := 5
const ROUNDS_TO_WIN := 3
@export_range(1.0, 300.0, 1.0) var combat_seconds := 150.0
@export var countdown_seconds := 5.0
@export var intermission_seconds := 2.0
var history: Array[Dictionary] = []
var world: Node2D
var phase := "waiting"
var round_number := 0
var scores: Dictionary = {}
var roster: Array = []
var round_results: Array[Dictionary] = []
var winner := 0
var remaining := 0.0
var match_id := 0
var recorded := false
var last_second := -1
func joined():
 if world.players.size() == 2 and phase == "waiting":
  match_id += 1
  roster = world.players.keys()
  scores = {roster[0]:0,roster[1]:0}
  round_results.clear()
  winner = 0
  recorded = false
  round_number = 0
  start_round()
 else: publish()
func start_round():
 round_number += 1
 var choices := [0,1,2]
 choices.shuffle()
 for id in roster:
  var player = world.players[id]
  var spawn = world.get_node("SpawnLeft") if player.get_meta("slot") == 0 else world.get_node("SpawnRight")
  player.reset_round(spawn.position)
  player.receive_loadout(choices.pop_back())
  world.get_node("Combat").remove_player(id)
  world.reset_input(id, Vector2i(match_id, round_number))
 phase = "countdown"
 remaining = countdown_seconds
 last_second = -1
 publish()
func tick(delta: float):
 if phase not in ["countdown", "combat", "round_end"]: return
 remaining = maxf(remaining - delta, 0)
 if remaining <= 0:
  match phase:
   "countdown":
    phase = "combat"
    remaining = combat_seconds
    last_second = int(ceil(remaining))
    publish()
   "combat": resolve_timeout()
   "round_end": start_round()
 elif int(ceil(remaining)) != last_second:
  last_second = int(ceil(remaining))
  publish()
func resolve_death():
 if phase != "combat": return
 for id in roster:
  if world.players[id].health <= 0:
   var opponent: int = roster[1] if id == roster[0] else roster[0]
   finish_round(opponent, "elimination")
   return

func resolve_timeout():
 var left: int = roster[0]
 var right: int = roster[1]
 var left_hp: int = world.players[left].health
 var right_hp: int = world.players[right].health
 var round_winner := 0
 if left_hp != right_hp:
  round_winner = left if left_hp > right_hp else right
 finish_round(round_winner, "timeout")

func finish_round(round_winner: int, reason: String):
 if round_winner != 0:
  scores[round_winner] += 1
 round_results.append({"round": round_number, "winner": round_winner, "reason": reason})
 winner = round_winner
 var left: int = roster[0]
 var right: int = roster[1]
 var left_score: int = scores[left]
 var right_score: int = scores[right]
 if maxi(left_score, right_score) >= ROUNDS_TO_WIN or round_number >= MAX_ROUNDS:
  phase = "finished"
  remaining = 0
  winner = 0 if left_score == right_score else (left if left_score > right_score else right)
  record_result("completed", winner)
 else:
  phase = "round_end"
  remaining = intermission_seconds
  last_second = -1
 publish()
func leaving(id: int):
 if roster.has(id) and phase in ["countdown","combat","round_end"]:
  var opponent: int = roster[1] if id == roster[0] else roster[0]
  record_result("forfeit",opponent)

func record_result(reason: String, winning_id: int):
 if recorded: return
 recorded = true
 var result := {"match_id":match_id,"players":roster.duplicate(),"scores":scores.duplicate(),"rounds":round_results.duplicate(true),"winner":winning_id,"reason":reason,"finished_at":Time.get_unix_time_from_system()}
 history.append(result)
 world.report_result(winning_id, reason)
 print("MATCH RESULT ",JSON.stringify(result))
func publish():
 if not multiplayer.has_multiplayer_peer() or multiplayer.get_peers().is_empty(): return
 var loadouts := {}
 for id in roster:
  var gun: Weapon = world.players[id].weapon
  loadouts[id] = {"id":gun.weapon_id,"name":gun.display_name,"damage":gun.damage,"pellets":gun.pellet_count,"range":gun.scan_range,"speed":gun.attack_speed,"mag":gun.magazine_size,"reload":gun.reload_seconds}
 world.send_to_players(&"match_state", [{"loadouts":loadouts,"phase":phase,"round":round_number,"players":roster,"scores":scores,"winner":winner,"seconds":int(ceil(remaining)),"match_id":match_id,"round_reason":round_results.back().reason if not round_results.is_empty() and phase in ["round_end","finished"] else ""}])
