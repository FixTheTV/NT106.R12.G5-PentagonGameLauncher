extends Sprite2D
var hit_time := 0.0
func _ready(): Input.mouse_mode = Input.MOUSE_MODE_HIDDEN
func confirm_hit(): hit_time = 0.15
func _process(delta: float):
	position = get_viewport().get_mouse_position()
	visible = DisplayServer.window_is_focused()
	hit_time = maxf(0.0,hit_time-delta)
	modulate = Color(1,0.3,0.3) if hit_time > 0 else Color.WHITE
func _exit_tree(): Input.mouse_mode = Input.MOUSE_MODE_VISIBLE
