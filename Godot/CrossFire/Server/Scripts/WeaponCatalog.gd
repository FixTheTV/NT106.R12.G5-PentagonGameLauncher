class_name WeaponCatalog
extends RefCounted
const SCENES = [preload("res://Scenes/Weapons/Pistol.tscn"), preload("res://Scenes/Weapons/Sniper.tscn"), preload("res://Scenes/Weapons/Shotgun.tscn")]
static func valid(id: int) -> bool: return id >= 0 and id < SCENES.size()
static func create(id: int) -> Weapon: return SCENES[id].instantiate() as Weapon
