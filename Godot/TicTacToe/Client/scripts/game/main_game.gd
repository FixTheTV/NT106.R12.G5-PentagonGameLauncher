extends Control

const X_TEXTURE: Texture2D = preload("res://Assets/O_path1250_X.png")
const O_TEXTURE: Texture2D = preload("res://Assets/O_path1252_O.png")
const CLICK_SOUND: AudioStream = preload("res://SFX/ClickSFX.mp3")
const TICK_SOUND: AudioStreamMP3 = preload("res://SFX/TimerTicking.mp3")
const VICTORY_SOUND: AudioStream = preload("res://SFX/Victory.mp3")
const DEFEAT_SOUND: AudioStream = preload("res://SFX/Defeat.mp3")

@onready var macro_grid: GridContainer = $SafeMargin/Layout/BoardArea/BoardFrame/BoardMargin/MacroGrid
@onready var turn_label: Label = $SafeMargin/Layout/StatusBar/TurnLabel
@onready var result_label: Label = $SafeMargin/Layout/StatusBar/ResultLabel
@onready var x_clock_label: Label = $SafeMargin/Layout/ClockBar/XClockLabel
@onready var o_clock_label: Label = $SafeMargin/Layout/ClockBar/OClockLabel
@onready var bottom_bar: HBoxContainer = $SafeMargin/Layout/BottomBar
@onready var vote_label: Label = $SafeMargin/Layout/BottomBar/VoteStatusLabel
@onready var yes_button: Button = $SafeMargin/Layout/BottomBar/RematchYesButton
@onready var no_button: Button = $SafeMargin/Layout/BottomBar/RematchNoButton
@onready var click_sfx: AudioStreamPlayer = $ClickSfx
@onready var tick_sfx: AudioStreamPlayer = $TickSfx
@onready var victory_sfx: AudioStreamPlayer = $VictorySfx
@onready var defeat_sfx: AudioStreamPlayer = $DefeatSfx

var view := BoardView.new()
var my_mark: int = BoardView.Mark.EMPTY
var sub_boards: Array[SubBoard] = []
var _connected: bool = false
var _pending_move: bool = false
var _vote_pending: bool = false
var _my_vote: int = -1
var _closing: bool = false
var _close_reason: String = ""
var _connection_message: String = "Đang kết nối server..."
var _move_message: String = ""


var player_name := ""
var opponent_name := ""

func _player_label(mark: int) -> String:
	var symbol := "X" if mark == BoardView.Mark.X else "O"
	if my_mark == BoardView.Mark.EMPTY:
		return symbol
	var username := player_name if mark == my_mark else opponent_name
	return "%s (%s)" % [username, symbol] if not username.is_empty() else symbol

func _ready() -> void:
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--player-name="):
			player_name = arg.trim_prefix("--player-name=").strip_edges()
		elif arg.begins_with("--opponent-name="):
			opponent_name = arg.trim_prefix("--opponent-name=").strip_edges()
	click_sfx.stream = CLICK_SOUND
	var ticking := TICK_SOUND.duplicate() as AudioStreamMP3
	ticking.loop = true
	tick_sfx.stream = ticking
	victory_sfx.stream = VICTORY_SOUND
	defeat_sfx.stream = DEFEAT_SOUND
	for index in range(9):
		var sub_board := macro_grid.get_child(index) as SubBoard
		sub_boards.append(sub_board)
		var macro := Vector2i(index % 3, index / 3)
		sub_board.cell_pressed.connect(_on_cell_pressed.bind(macro))
	yes_button.pressed.connect(_on_rematch_choice.bind(true))
	no_button.pressed.connect(_on_rematch_choice.bind(false))
	NetworkManager.connected.connect(_on_connected)
	NetworkManager.connection_lost.connect(_on_connection_lost)
	NetworkManager.mark_assigned.connect(_on_mark_assigned)
	NetworkManager.snapshot_received.connect(_on_snapshot_received)
	NetworkManager.clock_received.connect(_on_clock_received)
	NetworkManager.move_denied.connect(_on_move_denied)
	NetworkManager.rematch_status_received.connect(_on_rematch_status)
	NetworkManager.session_closed.connect(_on_session_closed)
	_refresh_view()
	NetworkManager.connect_from_args()


func _on_cell_pressed(cell: Vector2i, macro: Vector2i) -> void:
	if not _connected or _closing or _pending_move or not view.can_select(macro, cell, my_mark):
		return
	_play_click()
	_pending_move = true
	_move_message = ""
	_refresh_view()
	NetworkManager.send_move(macro.y * 3 + macro.x, cell.y * 3 + cell.x,
		view.revision, view.round_id)


func _on_rematch_choice(accept: bool) -> void:
	if not _connected or _closing or view.phase != BoardView.Phase.FINISHED:
		return
	if _vote_pending or _my_vote != -1:
		return
	_play_click()
	_vote_pending = true
	_refresh_view()
	NetworkManager.send_rematch_vote(accept, view.round_id)


func _on_connected() -> void:
	_connected = true
	_connection_message = "Đang chờ server xếp trận..."
	_refresh_view()


func _on_connection_lost(message: String) -> void:
	if _closing:
		return
	_connected = false
	_pending_move = false
	_connection_message = message
	_refresh_view()


func _on_mark_assigned(mark: int) -> void:
	if mark != BoardView.Mark.X and mark != BoardView.Mark.O:
		return
	my_mark = mark
	_refresh_view()


func _on_snapshot_received(cells: PackedInt32Array, boards: PackedInt32Array,
		active_board: int, current_player: int, outcome: int, revision: int,
		phase: int, round_id: int, x_ms: int, o_ms: int, finish_reason: int) -> void:
	var old_round := view.round_id
	var old_revision := view.revision
	var old_phase := view.phase
	var was_pending := _pending_move
	if not view.apply_snapshot(cells, boards, active_board, current_player,
			outcome, revision, phase, round_id, x_ms, o_ms, finish_reason):
		push_warning("Server sent an invalid board snapshot")
		return
	if round_id != old_round:
		_vote_pending = false
		_my_vote = -1
		victory_sfx.stop()
		defeat_sfx.stop()
	elif revision > old_revision and not was_pending and phase == BoardView.Phase.PLAYING:
		_play_click() # Opponent's accepted move.
	if phase == BoardView.Phase.FINISHED and old_phase != BoardView.Phase.FINISHED:
		_play_result_sound()
	_pending_move = false
	_move_message = ""
	_refresh_view()


func _on_clock_received(x_ms: int, o_ms: int, revision: int, round_id: int) -> void:
	if view.apply_clock(x_ms, o_ms, revision, round_id):
		_refresh_clocks()


func _on_move_denied(message: String) -> void:
	_pending_move = false
	_move_message = message
	_refresh_view()


func _on_rematch_status(x_vote: int, o_vote: int, round_id: int) -> void:
	if round_id != view.round_id:
		return
	_my_vote = x_vote if my_mark == BoardView.Mark.X else o_vote
	_vote_pending = false
	_refresh_view()


func _on_session_closed(reason: String) -> void:
	if _closing:
		return
	_closing = true
	_close_reason = reason
	_refresh_view()
	await get_tree().create_timer(2.0).timeout
	get_tree().quit()


func _refresh_view() -> void:
	_refresh_clocks()
	var input_enabled := _connected and not _pending_move and not _closing
	for index in range(9):
		var macro := Vector2i(index % 3, index / 3)
		sub_boards[index].render_board(view, macro, my_mark, input_enabled, X_TEXTURE, O_TEXTURE)

	var show_rematch := _connected and not _closing and view.phase == BoardView.Phase.FINISHED
	yes_button.visible = show_rematch
	no_button.visible = show_rematch
	yes_button.disabled = _vote_pending or _my_vote != -1
	no_button.disabled = _vote_pending or _my_vote != -1
	if _closing:
		vote_label.text = "Đang đóng game..."
	elif not _connected:
		vote_label.text = "Chưa kết nối"
	elif view.phase == BoardView.Phase.WAITING:
		vote_label.text = "Chờ người chơi thứ hai"
	elif view.phase == BoardView.Phase.PLAYING:
		vote_label.text = "Đến lượt bạn: chọn ô trong bàn sáng" if my_mark == view.current_player else "Đợi đối thủ đánh..."
	elif _my_vote == 1:
		vote_label.text = "Đã chọn chơi lại. Chờ đối thủ..."
	elif _vote_pending:
		vote_label.text = "Đang gửi lựa chọn..."
	else:
		vote_label.text = "Chơi ván nữa?"

	if _closing:
		turn_label.text = _close_reason
		result_label.text = "Game sẽ tự đóng..."
		return
	if not _connected:
		turn_label.text = _connection_message
		result_label.text = ""
		return
	var mark_text := "X" if my_mark == BoardView.Mark.X else "O"
	match view.phase:
		BoardView.Phase.WAITING:
			turn_label.text = "Bạn là %s" % mark_text if my_mark != BoardView.Mark.EMPTY else "Đang xếp trận"
			result_label.text = "Chờ người chơi thứ hai..."
		BoardView.Phase.ABORTED:
			turn_label.text = "Ván đã dừng"
			result_label.text = "Đối thủ đã rời trận."
		BoardView.Phase.FINISHED:
			turn_label.text = "Ván đã kết thúc"
			if view.outcome == BoardView.Mark.DRAW:
				result_label.text = "Hòa!"
			else:
				result_label.text = "%s thắng!" % _player_label(view.outcome)
				if view.finish_reason == BoardView.FinishReason.TIMEOUT:
					result_label.text += " Đối thủ hết giờ."
		_:
			turn_label.text = "Lượt của %s" % _player_label(view.current_player)
			if _move_message != "":
				result_label.text = _move_message
			elif view.active_board == -1:
				result_label.text = "Được chọn bàn bất kỳ"
			else:
				result_label.text = "Bàn bắt buộc: (%d, %d)" % [
					view.active_board % 3 + 1, view.active_board / 3 + 1]


func _refresh_clocks() -> void:
	x_clock_label.text = "%s   %s" % [_player_label(BoardView.Mark.X), _format_clock(view.x_ms)]
	o_clock_label.text = "%s   %s" % [_player_label(BoardView.Mark.O), _format_clock(view.o_ms)]
	var x_active := _connected and view.phase == BoardView.Phase.PLAYING \
		and view.current_player == BoardView.Mark.X
	var o_active := _connected and view.phase == BoardView.Phase.PLAYING \
		and view.current_player == BoardView.Mark.O
	x_clock_label.add_theme_color_override("font_color", Color("ff6666") if x_active else Color("718094"))
	o_clock_label.add_theme_color_override("font_color", Color("668aff") if o_active else Color("718094"))
	_update_tick_sound()


func _format_clock(milliseconds: int) -> String:
	var seconds := (milliseconds + 999) / 1000
	return "%d:%02d" % [seconds / 60, seconds % 60]


func _play_click() -> void:
	click_sfx.stop()
	click_sfx.play()


func _play_result_sound() -> void:
	click_sfx.stop()
	tick_sfx.stop()
	victory_sfx.stop()
	defeat_sfx.stop()
	if view.outcome == BoardView.Mark.DRAW:
		return
	if view.outcome == my_mark:
		victory_sfx.play()
	else:
		defeat_sfx.play()


func _update_tick_sound() -> void:
	var remaining := view.x_ms if view.current_player == BoardView.Mark.X else view.o_ms
	var should_tick := _connected and not _closing and view.phase == BoardView.Phase.PLAYING \
		and remaining > 0 and remaining <= 10_000
	if should_tick and not tick_sfx.playing:
		tick_sfx.play()
	elif not should_tick and tick_sfx.playing:
		tick_sfx.stop()
