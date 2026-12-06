extends Node
var cooldowns: Dictionary = {}
var rng := RandomNumberGenerator.new()
func _ready(): rng.randomize()
func remove_player(id: int): cooldowns.erase(id)
func try_fire(id: int, player: CharacterBody2D, angle: float):
 if player.health <= 0: return
 var now := Time.get_ticks_msec()
 if now < cooldowns.get(id,0): return
 if not player.consume_ammo(): return
 var weapon: Weapon = player.weapon
 # Cooldown belongs to the player, so switching guns cannot bypass it.
 cooldowns[id] = now + int(ceil(1000.0 / maxf(weapon.attack_speed,0.01)))
 var direction := Vector2.from_angle(angle)
 var shoulder := player.position + Vector2(0,-24)
 var muzzle := shoulder + direction * 60.0
 var space := player.get_world_2d().direct_space_state
 var query := PhysicsRayQueryParameters2D.create(shoulder,muzzle,5,[player.get_rid(),player.get_node("Hurtbox").get_rid(),player.get_node("HeadHitbox").get_rid()])
 query.collide_with_areas = true
 query.hit_from_inside = true
 var obstruction := space.intersect_ray(query)
 # All pellets share one muzzle, with independently randomized angles on server.
 var traces: Array = []
 var impacts: Dictionary = {}
 for ray_angle in weapon.shot_angles(angle,rng):
  var start := muzzle
  var hit := obstruction
  var finish: Vector2
  if obstruction.is_empty():
   query.from = muzzle
   query.to = muzzle + Vector2.from_angle(ray_angle) * weapon.scan_range
   hit = space.intersect_ray(query)
   finish = query.to if hit.is_empty() else hit.position
  else:
   start = shoulder
   finish = hit.position
  traces.append([start, finish, obstruction.is_empty()])
  if not hit.is_empty() and hit.collider is Area2D:
   var target = hit.collider.get_parent()
   if target.health > 0:
    var victim := int(target.get_meta("peer_id"))
    var multiplier := float(hit.collider.get_meta("damage_multiplier", 1.0))
    target.take_damage(roundi(weapon.damage * multiplier))
    var previous: Dictionary = impacts.get(victim, {})
    var headshot := multiplier > 1.0
    if previous.get("headshot", false) and not headshot:
     previous["died"] = target.health <= 0
     previous["body_position"] = target.position
    else:
     impacts[victim] = {"headshot": headshot, "died": target.health <= 0, "body_position": target.position, "point": finish, "direction": Vector2.from_angle(ray_angle) if obstruction.is_empty() else direction}
 get_parent().send_to_players(&"shot", [get_parent().combat_epoch(), id, weapon.weapon_id, traces, impacts])
