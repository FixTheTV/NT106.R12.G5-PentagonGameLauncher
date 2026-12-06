extends Node2D

var radius := 0.0

func set_radius(value: float):
 if is_equal_approx(radius, value): return
 radius = value
 queue_redraw()

func _draw():
 if radius <= 0.0: return
 draw_arc(Vector2.ZERO, radius, 0.0, TAU, 160, Color(0.27, 0.91, 1.0, 0.5), 2.0, true)
 draw_dashed_line(Vector2.ZERO, Vector2(radius, 0), Color(0.27, 0.91, 1.0, 0.32), 1.5, 10.0)
