extends Node2D
var lifetime := 0.0
var destination := Vector2.ZERO
func setup(start: Vector2, finish: Vector2):
	position = start
	destination = finish-start
	$Trail.points = PackedVector2Array([Vector2.ZERO,destination])
func _process(delta: float):
	lifetime += delta
	$Bullet.position = destination * minf(lifetime/0.065,1.0)
	modulate.a = 1.0-clampf(lifetime/0.12,0.0,1.0)
	if lifetime >= 0.12: queue_free()
