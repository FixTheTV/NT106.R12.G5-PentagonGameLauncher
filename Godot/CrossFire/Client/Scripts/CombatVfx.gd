extends RefCounted

static func muzzle_flash(parent: Node2D, at: Vector2, direction: Vector2) -> void:
 _burst(parent, at, direction, 9, Color("#ffe38a"), 0.09, 180.0, 35.0)

static func hit_impact(parent: Node2D, at: Vector2, direction: Vector2, headshot: bool) -> void:
 _burst(parent, at, direction, 24 if headshot else 10, Color("#ff3b50"), 0.24, 210.0, 32.0)
 if headshot:
  _headshot_mark(parent, at)

static func _burst(
 parent: Node2D, at: Vector2, direction: Vector2, count: int,
 tint: Color, duration: float, speed: float, spread: float
) -> void:
 var burst := CPUParticles2D.new()
 burst.emitting = false
 burst.one_shot = true
 burst.explosiveness = 1.0
 burst.amount = count
 burst.lifetime = duration
 burst.direction = direction.normalized() if not direction.is_zero_approx() else Vector2.RIGHT
 burst.spread = spread
 burst.gravity = Vector2.ZERO
 burst.initial_velocity_min = speed * 0.4
 burst.initial_velocity_max = speed
 burst.scale_amount_min = 2.0
 burst.scale_amount_max = 5.0
 burst.color = tint
 burst.z_index = 12
 var fade := Gradient.new()
 fade.set_color(0, Color.WHITE)
 fade.set_color(1, Color(1, 1, 1, 0))
 burst.color_ramp = fade
 parent.add_child(burst)
 burst.global_position = at
 burst.finished.connect(burst.queue_free)
 burst.emitting = true

static func _headshot_mark(parent: Node2D, at: Vector2) -> void:
 var mark := Label.new()
 mark.text = "!"
 mark.mouse_filter = Control.MOUSE_FILTER_IGNORE
 mark.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
 mark.add_theme_font_size_override("font_size", 32)
 mark.add_theme_color_override("font_color", Color("#ff596b"))
 mark.add_theme_color_override("font_outline_color", Color("#201019"))
 mark.add_theme_constant_override("outline_size", 5)
 mark.size = Vector2(40, 44)
 mark.z_index = 13
 parent.add_child(mark)
 mark.global_position = at + Vector2(-20, -42)
 var tween := mark.create_tween().set_parallel(true)
 tween.tween_property(mark, "position:y", mark.position.y - 38.0, 0.36).set_trans(Tween.TRANS_BACK).set_ease(Tween.EASE_OUT)
 tween.tween_property(mark, "modulate:a", 0.0, 0.23).set_delay(0.14)
 tween.chain().tween_callback(mark.queue_free)
