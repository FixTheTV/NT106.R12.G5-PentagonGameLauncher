extends CharacterBody2D

const MOVEMENT = preload("res://Scripts/Movement.gd")
const CORRECTION_EPSILON := 2.0
const INTERPOLATION_SECONDS := 0.1
const MAX_PREDICTION_TICKS := 120
var local := false
var arena_bounds: Rect2
var epoch := Vector2i(-1, -1)
var history: Array[Dictionary] = []
var last_ack := -1
var acknowledged_position := Vector2.ZERO
var remote_states: Array[Dictionary] = []
var render_tick := -1.0
var dead := false
var health := 100
var weapon_id := 0
var hit_tween: Tween
func setup_identity(skin: int, username: String):
 $Visual/Body.sprite_frames = load("res://Scenes/Characters/Character%d.tres" % skin)
 $Visual/Username.text = username if not username.is_empty() else ("You" if local else "Opponent")
 $Visual/Username.modulate = Color("#ffdc58") if local else Color("#ff6666")

func apply_state(pos: Vector2, vel: Vector2, angle: float, hp: int = 100, equipped_id: int = 0):
 if hp <= 0:
  confirm_death(pos)
  return
 if dead: return
 health = hp
 if equipped_id != weapon_id:
  var old = $Visual/Weapon
  $Visual.remove_child(old)
  old.queue_free()
  var gun = WeaponCatalog.create(equipped_id)
  gun.name = "Weapon"
  $Visual.add_child(gun)
  weapon_id = equipped_id
 var visual_velocity := velocity if local else vel
 $Visual/Body.play("run" if visual_velocity.length_squared() > 1 else "idle")
 $Visual/Weapon.visible = health > 0
 $Visual/Health.text = "%d / 100 | %s" % [health,$Visual/Weapon.display_name] if health > 0 else "DEAD"
 $Visual/Health.modulate = Color.WHITE if health > 0 else Color(1,0.3,0.3)
 if not local: set_aim(angle)
func set_aim(angle: float):
 if health <= 0: return
 $Visual/Weapon.aim(angle)
 $Visual/Body.flip_h = cos(angle) < 0
func reset_epoch(value: Vector2i, at: Vector2):
 epoch = value
 dead = false
 health = 100
 position = at
 velocity = Vector2.ZERO
 $Visual.position = Vector2.ZERO
 history.clear()
 remote_states.clear()
 last_ack = -1
 acknowledged_position = at
 render_tick = -1.0

func predict(command: Array) -> bool:
 if dead or history.size() >= MAX_PREDICTION_TICKS: return false
 MOVEMENT.simulate_movement(self, command[1], MOVEMENT.step_seconds(), arena_bounds)
 history.append({"command": command, "position": position})
 $Visual/Body.play("run" if velocity.length_squared() > 1 else "idle")
 return true

func recent_commands() -> Array:
 var commands: Array = []
 for index in range(maxi(0, history.size() - 4), history.size()):
  commands.append(history[index].command)
 return commands

func reconcile(at: Vector2, server_velocity: Vector2, ack: int):
 if dead or ack < last_ack: return
 var predicted_at_ack := acknowledged_position
 var found := ack == last_ack
 while not history.is_empty() and history.front().command[0] <= ack:
  var entry: Dictionary = history.pop_front()
  if entry.command[0] == ack:
   predicted_at_ack = entry.position
   found = true
 last_ack = ack
 acknowledged_position = predicted_at_ack
 if found and predicted_at_ack.distance_to(at) <= CORRECTION_EPSILON: return
 var old_visual: Vector2 = $Visual.global_position
 position = at
 velocity = server_velocity
 acknowledged_position = at
 for entry in history:
  MOVEMENT.simulate_movement(self, entry.command[1], MOVEMENT.step_seconds(), arena_bounds)
  entry.position = position
 $Visual.position = (old_visual - global_position).limit_length(48.0)

func buffer_remote(tick: int, at: Vector2):
 if dead: return
 remote_states.append({"tick": tick, "position": at})
 if remote_states.size() > 16: remote_states.pop_front()

func confirm_death(at: Vector2):
 if dead: return
 dead = true
 health = 0
 history.clear()
 remote_states.clear()
 velocity = Vector2.ZERO
 position = at
 $Visual.position = Vector2.ZERO
 $Visual/Body.play("death")
 $Visual/Weapon.hide()
 $Visual/Health.text = "DEAD"
 $Visual/Health.modulate = Color(1, 0.3, 0.3)

func _process(delta: float):
 if dead: return
 if local:
  $Visual.position *= exp(-18.0 * delta)
  return
 if remote_states.is_empty(): return
 var ticks_per_second := float(Engine.physics_ticks_per_second)
 var newest: float = remote_states.back().tick
 var oldest: float = remote_states.front().tick
 var desired := maxf(oldest, newest - INTERPOLATION_SECONDS * ticks_per_second)
 if render_tick < oldest or render_tick < desired - 6.0:
  render_tick = desired
 else:
  # Slow down if arrival jitter has eaten into the interpolation buffer.
  var rate := clampf(1.0 + (desired - render_tick) * 0.08, 0.5, 1.5)
  render_tick = minf(render_tick + delta * ticks_per_second * rate, newest)
 while remote_states.size() > 1 and remote_states[1].tick <= render_tick:
  remote_states.pop_front()
 var from: Dictionary = remote_states.front()
 if remote_states.size() == 1:
  position = from.position
 else:
  var to: Dictionary = remote_states[1]
  var weight := clampf(inverse_lerp(from.tick, to.tick, render_tick), 0.0, 1.0)
  position = from.position.lerp(to.position, weight)
func hit_effect():
 if hit_tween != null: hit_tween.kill()
 $Visual/Body.modulate = Color(1,0.3,0.3)
 hit_tween = create_tween()
 hit_tween.tween_property($Visual/Body,"modulate",Color.WHITE,0.15)
