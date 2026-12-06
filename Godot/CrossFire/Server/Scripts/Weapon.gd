class_name Weapon
extends Node2D
## Attack speed is shots per second; range is measured from the muzzle in pixels.
@export var weapon_id: int = 0
@export var display_name: String = "Pistol"
@export var scan_range: float = 600.0
@export var attack_speed: float = 4.0
@export var damage: int = 20
@export var pellet_count: int = 1
@export var spread_degrees: float = 0.0

func shot_angles(angle: float, rng: RandomNumberGenerator) -> Array[float]:
 var result: Array[float] = []
 for i in range(pellet_count):
  result.append(angle + deg_to_rad(rng.randf_range(-spread_degrees / 2.0, spread_degrees / 2.0)))
 return result

@export_range(1,100) var magazine_size: int = 12
@export_range(0.1,10.0) var reload_seconds: float = 1.2
