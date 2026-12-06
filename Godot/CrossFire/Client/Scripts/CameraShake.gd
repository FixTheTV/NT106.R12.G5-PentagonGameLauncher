extends Camera2D

var base_offset := Vector2.ZERO
var amplitude := 0.0
var decay_per_second := 1.0

func _ready() -> void:
 base_offset = offset
 set_process(false)

func shake(strength: float, decay: float) -> void:
 amplitude = maxf(amplitude, strength)
 decay_per_second = maxf(decay, 1.0)
 set_process(true)

func _process(delta: float) -> void:
 amplitude = move_toward(amplitude, 0.0, decay_per_second * delta)
 if amplitude <= 0.0:
  offset = base_offset
  set_process(false)
  return
 offset = base_offset + Vector2(randf_range(-amplitude, amplitude), randf_range(-amplitude, amplitude))
