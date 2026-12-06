class_name BoardState
extends RefCounted

## Coordinates use Vector2i(column, row), each component in 0..2.
## This class has no scene, input, or networking dependencies.

enum Mark { EMPTY, X, O, DRAW }

const FREE_BOARD := Vector2i(-1, -1)
const WIN_LINES = [
	[0, 1, 2], [3, 4, 5], [6, 7, 8],
	[0, 3, 6], [1, 4, 7], [2, 5, 8],
	[0, 4, 8], [2, 4, 6],
]

var current_player: int = Mark.X
var active_macro_board: Vector2i = FREE_BOARD
var outcome: int = Mark.EMPTY # EMPTY: ongoing; X/O: winner; DRAW: draw.

var _cells: Array[PackedInt32Array] = []
var _board_status := PackedInt32Array()
var _move_history := PackedInt32Array() # Pairs: macro index, cell index.


func _init() -> void:
	reset()


func reset() -> void:
	_cells.clear()
	for i in range(9):
		var board := PackedInt32Array()
		board.resize(9)
		_cells.append(board)
	_board_status = PackedInt32Array()
	_board_status.resize(9)
	_move_history = PackedInt32Array()
	current_player = Mark.X
	active_macro_board = FREE_BOARD
	outcome = Mark.EMPTY


func get_cell(macro: Vector2i, cell: Vector2i) -> int:
	assert(_in_bounds(macro) and _in_bounds(cell))
	return _cells[_index(macro)][_index(cell)]


func get_board_status(macro: Vector2i) -> int:
	assert(_in_bounds(macro))
	return _board_status[_index(macro)]


func is_board_playable(macro: Vector2i) -> bool:
	if not _in_bounds(macro) or outcome != Mark.EMPTY:
		return false
	return _board_status[_index(macro)] == Mark.EMPTY and (
		active_macro_board == FREE_BOARD or active_macro_board == macro
	)


func can_play(macro: Vector2i, cell: Vector2i) -> bool:
	return _in_bounds(cell) and is_board_playable(macro) and (
		_cells[_index(macro)][_index(cell)] == Mark.EMPTY
	)


func try_play(macro: Vector2i, cell: Vector2i) -> bool:
	if not can_play(macro, cell):
		return false

	var macro_index := _index(macro)
	var cell_index := _index(cell)
	var board: PackedInt32Array = _cells[macro_index]
	board[cell_index] = current_player
	_cells[macro_index] = board
	_move_history.append(macro_index)
	_move_history.append(cell_index)

	var local_winner := _line_winner(_cells[macro_index])
	if local_winner != Mark.EMPTY:
		_board_status[macro_index] = local_winner
	elif _is_full(_cells[macro_index]):
		_board_status[macro_index] = Mark.DRAW

	outcome = _line_winner(_board_status)
	if outcome == Mark.EMPTY and _all_boards_finished():
		outcome = Mark.DRAW

	if outcome != Mark.EMPTY:
		active_macro_board = FREE_BOARD
	else:
		active_macro_board = cell if _board_status[cell_index] == Mark.EMPTY else FREE_BOARD
		current_player = Mark.O if current_player == Mark.X else Mark.X
	return true


func get_move_history() -> PackedInt32Array:
	return _move_history.duplicate()


## Rebuild from authoritative moves. Invalid history leaves this state unchanged.
func load_moves(history: PackedInt32Array) -> bool:
	if history.size() % 2 != 0:
		return false
	var rebuilt := BoardState.new()
	for i in range(0, history.size(), 2):
		var macro_index := history[i]
		var cell_index := history[i + 1]
		if macro_index < 0 or macro_index >= 9 or cell_index < 0 or cell_index >= 9:
			return false
		if not rebuilt.try_play(_coord(macro_index), _coord(cell_index)):
			return false
	_cells.clear()
	for board in rebuilt._cells:
		_cells.append(board.duplicate())
	_board_status = rebuilt._board_status.duplicate()
	_move_history = rebuilt._move_history.duplicate()
	current_player = rebuilt.current_player
	active_macro_board = rebuilt.active_macro_board
	outcome = rebuilt.outcome
	return true


func _line_winner(values: PackedInt32Array) -> int:
	for line in WIN_LINES:
		var first: int = values[line[0]]
		if first != Mark.X and first != Mark.O:
			continue
		if first == values[line[1]] and first == values[line[2]]:
			return first
	return Mark.EMPTY


func _is_full(values: PackedInt32Array) -> bool:
	for value in values:
		if value == Mark.EMPTY:
			return false
	return true


func _all_boards_finished() -> bool:
	for status in _board_status:
		if status == Mark.EMPTY:
			return false
	return true


func _in_bounds(position: Vector2i) -> bool:
	return position.x >= 0 and position.x < 3 and position.y >= 0 and position.y < 3


func _index(position: Vector2i) -> int:
	return position.y * 3 + position.x


func _coord(index: int) -> Vector2i:
	return Vector2i(index % 3, index / 3)
