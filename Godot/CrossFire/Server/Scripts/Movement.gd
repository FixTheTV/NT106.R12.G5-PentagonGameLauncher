extends RefCounted

const SPEED := 230.0

static func step_seconds() -> float:
 return 1.0 / Engine.physics_ticks_per_second

static func simulate_movement(body: CharacterBody2D, input: Vector2, delta: float, bounds: Rect2) -> void:
 var start := body.position
 var motion := input.limit_length(1.0) * SPEED * delta
 for slide in range(3):
  if motion.is_zero_approx(): break
  var collision := body.move_and_collide(motion)
  if collision == null: break
  motion = collision.get_remainder().slide(collision.get_normal())
 body.position = body.position.clamp(bounds.position + Vector2(22, 76), bounds.end - Vector2(22, 22))
 body.velocity = (body.position - start) / delta
