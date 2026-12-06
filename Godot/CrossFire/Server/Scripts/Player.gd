extends CharacterBody2D
const MOVEMENT = preload("res://Scripts/Movement.gd")
const MAX_HEALTH := 100
var health := MAX_HEALTH
var arena_bounds: Rect2
var aim_angle := 0.0
var weapon: Weapon
func _ready(): equip(0)
func equip(id: int):
 if health <= 0 or not WeaponCatalog.valid(id): return
 if weapon != null and weapon.weapon_id == id: return
 if weapon != null:
  remove_child(weapon)
  weapon.queue_free()
 weapon = WeaponCatalog.create(id)
 add_child(weapon)
func take_damage(amount: int):
 if health <= 0 or amount <= 0: return
 health = maxi(0,health-amount)
 if health == 0:
  velocity = Vector2.ZERO
  $Hurtbox.set_deferred("collision_layer",0)
  $HeadHitbox.set_deferred("collision_layer",0)
func simulate(direction: Vector2, angle: float, delta: float):
 if health <= 0:
  velocity = Vector2.ZERO
  return
 aim_angle = angle
 MOVEMENT.simulate_movement(self, direction, delta, arena_bounds)

func reset_round(spawn: Vector2):
 health = MAX_HEALTH
 velocity = Vector2.ZERO
 position = spawn
 $Hurtbox.collision_layer = 4
 $HeadHitbox.collision_layer = 4

var ammo := 0
var reload_left := 0.0

func receive_loadout(id: int):
 equip(id)
 ammo = weapon.magazine_size
 reload_left = 0.0

func advance_reload(delta: float):
 if reload_left <= 0: return
 reload_left = maxf(0.0, reload_left - delta)
 if reload_left == 0: ammo = weapon.magazine_size

func consume_ammo() -> bool:
 if ammo <= 0: return false
 ammo -= 1
 if ammo == 0: reload_left = weapon.reload_seconds
 return true
