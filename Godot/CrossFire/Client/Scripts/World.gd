extends Node2D
@export var server_mode := false
var players: Dictionary = {}
var fighting := false
var round_loadouts: Dictionary = {}
var round_epoch := Vector2i.ZERO
var pending_snapshot: Array = []
var show_range := false
var current_camera: Camera2D
var zoom_tween: Tween
const PLAYER = preload("res://Scenes/Player.tscn")
const NORMAL_ZOOM := 0.88
const SNIPER_ZOOM := 0.76
const SNIPER_ID := 1
const COMBAT_VFX = preload("res://Scripts/CombatVfx.gd")
const SHOT_SHAKE := [Vector2(2.0, 28.0), Vector2(7.0, 45.0), Vector2(5.0, 36.0)]
func _ready():
 Network.state_received.connect(_state)
 Network.shot_received.connect(_shot)
 Network.match_received.connect(_match_state)
 Network.connection_status.connect(func(text): $HUD/Status.text = text; $HUD/Briefing/Card.text = text if not text.begins_with("Connected") else "WAITING FOR OPPONENT")
 multiplayer.server_disconnected.connect(_server_disconnected)
 Network.returning.connect(func(): get_tree().quit())
 $HUD/Result/Center/Panel/Margin/Content/Actions/Yes.pressed.connect(_vote.bind(true))
 $HUD/Result/Center/Panel/Margin/Content/Actions/No.pressed.connect(_vote.bind(false))
 Network.start(false)
func _physics_process(_delta: float):
 if not pending_snapshot.is_empty():
  var rows: Array = pending_snapshot[1]
  if rows.is_empty() or Vector2i(rows[0][6], rows[0][7]) == round_epoch:
   _apply_snapshot(pending_snapshot[0], rows)
   pending_snapshot.clear()
 var id := multiplayer.get_unique_id() if multiplayer.has_multiplayer_peer() else 0
 if not players.has(id): return
 var direction := Vector2(float(Input.is_physical_key_pressed(KEY_D) or Input.is_physical_key_pressed(KEY_RIGHT))-float(Input.is_physical_key_pressed(KEY_A) or Input.is_physical_key_pressed(KEY_LEFT)),float(Input.is_physical_key_pressed(KEY_S) or Input.is_physical_key_pressed(KEY_DOWN))-float(Input.is_physical_key_pressed(KEY_W) or Input.is_physical_key_pressed(KEY_UP)))
 if not DisplayServer.window_is_focused(): direction = Vector2.ZERO
 var player = players[id]
 if not fighting or player.dead or player.epoch != round_epoch: return
 var fire := Input.is_mouse_button_pressed(MOUSE_BUTTON_LEFT) and DisplayServer.window_is_focused()
 var command := [Network.next_input_tick(), direction, 0.0, fire]
 if player.predict(command):
  # Aim from the same post-movement tick the server will use for this shot.
  var shoulder: Vector2 = player.get_node("Visual").global_position + Vector2(0, -24)
  var angle := (get_global_mouse_position() - shoulder).angle()
  command[2] = angle
  player.set_aim(angle)
  Network.send_input(round_epoch, player.recent_commands())

func _state(tick: int, rows: Array):
 pending_snapshot = [tick, rows]

func _apply_snapshot(tick: int, rows: Array):
 var present: Array = []
 for row in rows:
  var id: int = row[0]
  present.append(id)
  if not players.has(id):
   var player = PLAYER.instantiate()
   $Players.add_child(player)
   player.position = row[1]
   player.local = id == multiplayer.get_unique_id()
   player.arena_bounds = Rect2($ArenaBounds.bounds)
   player.collision_mask = 1 if player.local else 0
   player.get_node("Visual/Camera2D").enabled = player.local
   if player.local: _configure_camera(player.get_node("Visual/Camera2D"))
   player.setup_identity(row[11],row[12])
   players[id] = player
  var player = players[id]
  if player.epoch != round_epoch:
   player.reset_epoch(round_epoch, row[1])
  if row[4] > 0:
   if player.local: player.reconcile(row[1], row[2], row[13])
   else: player.buffer_remote(tick, row[1])
  if players[id].local:
   $HUD/Ammo.text = "Reloading %.1f s" % row[10] if row[10] > 0 else "Ammo   %d / %d" % [row[8],row[9]]
  players[id].apply_state(row[1],row[2],row[3],row[4],row[5])
 for id in players.keys():
  if not present.has(id): players[id].queue_free(); players.erase(id)

func _configure_camera(camera: Camera2D):
 var bounds: Rect2i = $ArenaBounds.bounds
 camera.limit_left = bounds.position.x
 camera.limit_top = bounds.position.y
 camera.limit_right = bounds.end.x
 camera.limit_bottom = bounds.end.y
 current_camera = camera
 camera.zoom = Vector2.ONE * NORMAL_ZOOM
 _update_camera_zoom()
 camera.make_current()

func _update_camera_zoom():
 if not is_instance_valid(current_camera): return
 var loadout: Dictionary = round_loadouts.get(multiplayer.get_unique_id(), {})
 var zoom := SNIPER_ZOOM if loadout.get("id", -1) == SNIPER_ID else NORMAL_ZOOM
 var target := Vector2.ONE * zoom
 if zoom_tween != null: zoom_tween.kill()
 if current_camera.zoom.is_equal_approx(target): return
 zoom_tween = create_tween()
 zoom_tween.tween_property(current_camera, "zoom", target, 0.2).set_trans(Tween.TRANS_SINE)

func _unhandled_key_input(event: InputEvent):
 if not (event is InputEventKey and event.pressed and not event.echo and event.physical_keycode == KEY_R):
  return
 if not fighting or not multiplayer.has_multiplayer_peer(): return
 var player = players.get(multiplayer.get_unique_id())
 if player == null or player.dead: return
 show_range = not show_range
 get_viewport().set_input_as_handled()

func _process(_delta: float):
 var id := multiplayer.get_unique_id() if multiplayer.has_multiplayer_peer() else 0
 var player = players.get(id)
 var loadout: Dictionary = round_loadouts.get(id, {})
 var distance: float = loadout.get("range", 0.0)
 var in_combat: bool = fighting and player != null and not player.dead and player.epoch == round_epoch
 $HUD/Range.visible = in_combat
 $RangeRing.visible = in_combat and show_range and distance > 0.0
 if $RangeRing.visible:
  var muzzle: Node2D = player.get_node("Visual/Weapon/Muzzle")
  $RangeRing.global_transform = muzzle.global_transform
  $RangeRing.set_radius(distance)
  $HUD/Range.text = "R | Range: %d px" % int(distance)
 elif in_combat:
  $HUD/Range.text = "R | Show weapon range"

func _local_tracer_start(trace: Array, muzzle: Node2D) -> Vector2:
 var origin: Vector2 = trace[0]
 if not is_instance_valid(muzzle) or trace.size() < 3 or not trace[2]: return origin
 var local_origin := muzzle.global_position
 var end: Vector2 = trace[1]
 var ray := (end - origin).normalized()
 if origin.distance_to(local_origin) > 96.0: return origin
 if ray.dot(muzzle.global_transform.x.normalized()) < 0.8: return origin
 if (end - local_origin).dot(ray) <= 0.0: return origin
 return local_origin

func _shot(epoch: Vector2i, shooter: int, weapon_id: int, traces: Array, impacts: Dictionary):
 if epoch != round_epoch: return
 var loadout: Dictionary = round_loadouts.get(shooter, {})
 $MatchAudio.gunshot(shooter, weapon_id, float(loadout.get("speed", 0.0)))
 var local_muzzle: Node2D
 if players.has(shooter):
  var player = players[shooter]
  var gun = player.get_node("Visual/Weapon")
  var muzzle: Node2D = gun.get_node("Muzzle")
  gun.fire_effect()
  COMBAT_VFX.muzzle_flash(self, muzzle.global_position, gun.global_transform.x)
  if player.local and WeaponCatalog.valid(weapon_id):
   local_muzzle = muzzle
   var settings: Vector2 = SHOT_SHAKE[weapon_id]
   player.get_node("Visual/Camera2D").shake(settings.x, settings.y)
 elif not traces.is_empty():
  var trace: Array = traces[0]
  COMBAT_VFX.muzzle_flash(self, trace[0], trace[1] - trace[0])
 for trace in traces:
  var effect = preload("res://Scenes/ShotEffect.tscn").instantiate()
  add_child(effect)
  effect.setup(_local_tracer_start(trace, local_muzzle), trace[1])
 for victim in impacts:
  if players.has(victim): players[victim].hit_effect()
  var impact: Dictionary = impacts[victim]
  if impact.died and players.has(victim):
   var player = players[victim]
   if player.epoch == epoch: player.confirm_death(impact.body_position)
  $MatchAudio.impact(impact.headshot, impact.died)
  if impact.has("point") and impact.has("direction"):
   COMBAT_VFX.hit_impact(self, impact.point, impact.direction, impact.headshot)
  elif players.has(victim) and not traces.is_empty():
   var trace: Array = traces[0]
   COMBAT_VFX.hit_impact(self, players[victim].global_position, trace[1] - trace[0], impact.headshot)
 if not impacts.is_empty() and shooter == multiplayer.get_unique_id():
  $HUD/Crosshair.confirm_hit()

func _match_state(state: Dictionary):
 var epoch := Vector2i(state.match_id, state.round)
 if round_epoch != epoch:
  show_range = false
 round_epoch = epoch
 var new_loadouts: Dictionary = state.get("loadouts", {})
 if round_loadouts != new_loadouts:
  round_loadouts = new_loadouts
  _update_camera_zoom()
 var my_id := multiplayer.get_unique_id()
 var my_score: int = state.scores.get(my_id,0)
 var other_score := 0
 for id in state.scores:
  if id != my_id: other_score = state.scores[id]
 var header := "BO5 | You %d - %d Opponent | Round %d" % [my_score,other_score,state.round]
 var finished: bool = state.phase == "finished"
 if finished and not $HUD/Result.visible:
  $MatchAudio.match_finished(state.winner, my_id)
  $HUD/Result/Center/Panel/Margin/Content/Actions/Yes.disabled = false
  $HUD/Result/Center/Panel/Margin/Content/Actions/Yes.text = "Play again"
 if not finished and $HUD/Result.visible:
  $MatchAudio.match_active()
 $HUD/Result.visible = finished
 $HUD/Match.visible = not finished
 $HUD/Status.visible = not finished
 Input.mouse_mode = Input.MOUSE_MODE_VISIBLE if state.phase == "finished" else Input.MOUSE_MODE_HIDDEN
 fighting = state.phase == "combat"
 $HUD/Ammo.visible = fighting
 $HUD/Crosshair.visible = fighting
 $HUD/Briefing.visible = state.phase in ["waiting","countdown"]
 if state.phase == "waiting":
  $HUD/Briefing/Card.text = "WAITING FOR OPPONENT\n1 / 2 players connected"
 elif state.phase == "countdown":
  var gun: Dictionary = state.loadouts[my_id]
  var preview = WeaponCatalog.create(gun.id)
  $HUD/Briefing/Gun.texture = preview.get_node("Visual/Sprite").texture
  preview.free()
  $HUD/Briefing/Card.text = "ROUND %d    /    STARTS IN %d\n%s\n\nDamage %d × %d     Range %d px     %.1f shots/s\nMagazine %d     Reload %.1f s     Health 100" % [state.round,state.seconds,gun.name,gun.damage,gun.pellets,gun.range,gun.speed,gun.mag,gun.reload]
 $HUD/Briefing/Gun.visible = state.phase == "countdown"
 match state.phase:
  "waiting": $HUD/Match.text = "Waiting for another player..."
  "countdown": $HUD/Match.text = header + " | Starts in %d" % state.seconds
  "combat":
   var seconds: int = state.seconds
   $HUD/Match.text = header + " | %d:%02d" % [floori(seconds / 60.0), seconds % 60]
  "round_end":
   var outcome := "Round drawn" if state.winner == 0 else ("Round won!" if state.winner == my_id else "Round lost")
   var reason := "Time up | " if state.get("round_reason") == "timeout" else ""
   $HUD/Match.text = header + " | " + reason + outcome
  "finished":
   var title := "DRAW" if state.winner == 0 else ("VICTORY" if state.winner == my_id else "DEFEAT")
   $HUD/Result/Center/Panel/Margin/Content/Title.text = title
   $HUD/Result/Center/Panel/Margin/Content/Score.text = "You  %d  -  %d  Opponent" % [my_score, other_score]

func _server_disconnected():
 pending_snapshot.clear()
 $MatchAudio.stop_music()
 fighting = false
 $HUD/Briefing.hide()
 $HUD/Ammo.hide()
 $HUD/Crosshair.hide()
 $HUD/Result.hide()
 $HUD/Match.show()
 $HUD/Match.text = "Server disconnected"
 Input.mouse_mode = Input.MOUSE_MODE_VISIBLE

func _vote(accept: bool):
 Network.vote_rematch.rpc_id(1,accept)
 $HUD/Result/Center/Panel/Margin/Content/Actions/Yes.disabled = true
 if accept: $HUD/Result/Center/Panel/Margin/Content/Actions/Yes.text = "Waiting for opponent..."
