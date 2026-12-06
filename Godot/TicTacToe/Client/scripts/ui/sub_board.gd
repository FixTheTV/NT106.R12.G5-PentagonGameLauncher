class_name SubBoard
extends Control

signal cell_pressed(cell: Vector2i)

@onready var border: PanelContainer = $Border
@onready var cells: GridContainer = $Border/InnerMargin/Cells
@onready var claim_overlay: Control = $ClaimOverlay
@onready var claim_mark: TextureRect = $ClaimOverlay/ClaimMark
@onready var draw_label: Label = $ClaimOverlay/DrawLabel

var _normal_style: StyleBoxFlat
var _active_style: StyleBoxFlat


func _ready() -> void:
	_normal_style = _make_border_style(Color("26344a"))
	_active_style = _make_border_style(Color("62e4cf"))
	for index in range(9):
		var slot := cells.get_child(index) as PanelContainer
		var button := slot.get_node("Button") as TextureButton
		button.pressed.connect(_on_button_pressed.bind(index))


func render_board(view: BoardView, macro: Vector2i, my_mark: int,
		input_enabled: bool, x_texture: Texture2D, o_texture: Texture2D) -> void:
	var macro_index := macro.y * 3 + macro.x
	var playable := input_enabled and view.phase == BoardView.Phase.PLAYING \
		and view.current_player == my_mark and view.get_board_status(macro) == BoardView.Mark.EMPTY \
		and (view.active_board == -1 or view.active_board == macro_index)
	var status := view.get_board_status(macro)
	border.add_theme_stylebox_override("panel", _active_style if playable else _normal_style)

	for index in range(9):
		var cell := Vector2i(index % 3, index / 3)
		var slot := cells.get_child(index) as PanelContainer
		var button := slot.get_node("Button") as TextureButton
		match view.get_cell(macro, cell):
			BoardView.Mark.X:
				button.texture_normal = x_texture
			BoardView.Mark.O:
				button.texture_normal = o_texture
			_:
				button.texture_normal = null
		button.disabled = not input_enabled or not view.can_select(macro, cell, my_mark)
		button.mouse_default_cursor_shape = Control.CURSOR_POINTING_HAND if not button.disabled else Control.CURSOR_ARROW

	claim_overlay.visible = status != BoardView.Mark.EMPTY
	claim_mark.visible = status == BoardView.Mark.X or status == BoardView.Mark.O
	draw_label.visible = status == BoardView.Mark.DRAW
	if claim_mark.visible:
		claim_mark.texture = x_texture if status == BoardView.Mark.X else o_texture


func _on_button_pressed(index: int) -> void:
	cell_pressed.emit(Vector2i(index % 3, index / 3))


func _make_border_style(color: Color) -> StyleBoxFlat:
	var style := StyleBoxFlat.new()
	style.bg_color = Color("101722")
	style.border_color = color
	style.set_border_width_all(3)
	style.set_corner_radius_all(5)
	return style
