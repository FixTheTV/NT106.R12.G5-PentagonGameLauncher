class_name BoardView
extends RefCounted

## A renderable copy of server data. It never decides whether a move is valid.
enum Mark { EMPTY, X, O, DRAW }
enum Phase { WAITING, PLAYING, FINISHED, ABORTED }
enum FinishReason { BOARD, TIMEOUT }
const START_TIME_MS := 5 * 60 * 1000

var cells := PackedInt32Array()
var boards := PackedInt32Array()
var active_board: int = -1
var current_player: int = Mark.X
var outcome: int = Mark.EMPTY
var revision: int = -1
var round_id: int = 0
var phase: int = Phase.WAITING
var x_ms: int = START_TIME_MS
var o_ms: int = START_TIME_MS
var finish_reason: int = FinishReason.BOARD


func _init() -> void:
	cells.resize(81)
	boards.resize(9)


func apply_snapshot(new_cells: PackedInt32Array, new_boards: PackedInt32Array,
		new_active: int, new_player: int, new_outcome: int,
		new_revision: int, new_phase: int, new_round_id: int,
		new_x_ms: int, new_o_ms: int, new_finish_reason: int) -> bool:
	if new_cells.size() != 81 or new_boards.size() != 9:
		return false
	if new_round_id < round_id or (new_round_id == round_id and new_revision < revision):
		return false
	if new_round_id < 0 or new_revision < 0:
		return false
	if new_active < -1 or new_active > 8 or new_player not in [Mark.X, Mark.O]:
		return false
	if new_outcome < Mark.EMPTY or new_outcome > Mark.DRAW:
		return false
	if new_phase < Phase.WAITING or new_phase > Phase.ABORTED:
		return false
	if not _clock_values_valid(new_x_ms, new_o_ms):
		return false
	if new_finish_reason < FinishReason.BOARD or new_finish_reason > FinishReason.TIMEOUT:
		return false
	for mark in new_cells:
		if mark < Mark.EMPTY or mark > Mark.O:
			return false
	for status in new_boards:
		if status < Mark.EMPTY or status > Mark.DRAW:
			return false
	cells = new_cells.duplicate()
	boards = new_boards.duplicate()
	active_board = new_active
	current_player = new_player
	outcome = new_outcome
	revision = new_revision
	round_id = new_round_id
	phase = new_phase
	x_ms = new_x_ms
	o_ms = new_o_ms
	finish_reason = new_finish_reason
	return true


func apply_clock(new_x_ms: int, new_o_ms: int,
		clock_revision: int, clock_round_id: int) -> bool:
	if phase != Phase.PLAYING or clock_round_id != round_id or clock_revision != revision:
		return false
	if not _clock_values_valid(new_x_ms, new_o_ms):
		return false
	if new_x_ms > x_ms or new_o_ms > o_ms:
		return false
	x_ms = new_x_ms
	o_ms = new_o_ms
	return true


func _clock_values_valid(new_x_ms: int, new_o_ms: int) -> bool:
	return new_x_ms >= 0 and new_x_ms <= START_TIME_MS \
		and new_o_ms >= 0 and new_o_ms <= START_TIME_MS


func get_cell(macro: Vector2i, cell: Vector2i) -> int:
	return cells[(macro.y * 3 + macro.x) * 9 + cell.y * 3 + cell.x]


func get_board_status(macro: Vector2i) -> int:
	return boards[macro.y * 3 + macro.x]


## UI affordance only; the server validates the move independently.
func can_select(macro: Vector2i, cell: Vector2i, my_mark: int) -> bool:
	if phase != Phase.PLAYING or my_mark != current_player:
		return false
	if macro.x < 0 or macro.x > 2 or macro.y < 0 or macro.y > 2:
		return false
	if cell.x < 0 or cell.x > 2 or cell.y < 0 or cell.y > 2:
		return false
	var index := macro.y * 3 + macro.x
	return boards[index] == Mark.EMPTY and (active_board == -1 or active_board == index) \
		and get_cell(macro, cell) == Mark.EMPTY
