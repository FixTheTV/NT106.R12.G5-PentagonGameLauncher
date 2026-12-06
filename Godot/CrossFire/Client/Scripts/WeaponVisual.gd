extends Weapon
func aim(angle: float):
	position = Vector2(0,-24) + Vector2.from_angle(angle) * 14.0
	rotation = angle
	$Visual.scale.y = -1.0 if cos(angle) < 0 else 1.0
	z_index = -1 if sin(angle) < -0.2 else 1

var flash_time := 0.0
func fire_effect():
	flash_time = 0.075
func _process(delta: float):
	flash_time = maxf(0.0,flash_time-delta)
	$Muzzle/Flash.hide()
	$Visual/Sprite.position.x = 19.0 - 3.0 * (flash_time / 0.075)
