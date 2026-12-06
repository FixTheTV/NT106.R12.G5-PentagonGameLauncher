extends Node

enum Phase { WAITING, PLAYING, FINISHED, ABORTED }
const START_TIME_MS := 5 * 60 * 1000
const CLOCK_SYNC_INTERVAL_MS := 250

var bridge: Node
var reported_round := 0
var board_state := BoardState.new()
var phase: int = Phase.WAITING
var revision: int = 0
var round_id: int = 0
var x_peer: int = 0
var o_peer: int = 0
var x_vote: int = -1 # -1: undecided; 0: no; 1: yes.
var o_vote: int = -1
var _closing: bool = false
var x_ms: int = START_TIME_MS
var o_ms: int = START_TIME_MS
var finish_reason: int = 0 # 0: board result; 1: timeout.
var _timeout_winner: int = BoardState.Mark.EMPTY
var _last_tick_ms: int = 0
var _last_clock_sync_ms: int = 0


func _ready() -> void:
	pass


func _process(_delta: float) -> void:
	if phase != Phase.PLAYING or _closing:
		return
	_settle_clock()
	if phase != Phase.PLAYING:
		return
	var now := Time.get_ticks_msec()
	if now - _last_clock_sync_ms >= CLOCK_SYNC_INTERVAL_MS:
		_last_clock_sync_ms = now
		_broadcast_clock()


func _on_peer_joined(peer_id: int) -> void:
	if _closing or phase == Phase.FINISHED or phase == Phase.ABORTED:
		multiplayer.multiplayer_peer.disconnect_peer(peer_id)
		return
	if x_peer == 0:
		x_peer = peer_id
		NetworkManager.send_mark(peer_id, BoardState.Mark.X)
	elif o_peer == 0:
		o_peer = peer_id
		NetworkManager.send_mark(peer_id, BoardState.Mark.O)
		board_state.reset()
		revision = 0
		round_id = 1
		x_vote = -1
		o_vote = -1
		phase = Phase.PLAYING
		_start_clocks()
	else:
		multiplayer.multiplayer_peer.disconnect_peer(peer_id)
		return
	_broadcast_snapshot()
	print("Match %s peer %d joined; phase=%d" % [bridge.match_id, peer_id, phase])


func _on_peer_left(peer_id: int) -> void:
	if peer_id != x_peer and peer_id != o_peer:
		return
	if peer_id == x_peer:
		x_peer = 0
	else:
		o_peer = 0
	if _closing:
		return
	if phase == Phase.PLAYING or phase == Phase.FINISHED:
		_close_match("Đối thủ đã rời trận.")
	else:
		_broadcast_snapshot()
	print("Peer %d left; phase=%d" % [peer_id, phase])


func _on_move_requested(peer_id: int, macro_index: int, cell_index: int,
		known_revision: int, known_round_id: int) -> void:
	_settle_clock() # A move received after the deadline cannot rescue that clock.
	if phase != Phase.PLAYING or peer_id == 0 or _closing:
		_reject(peer_id, "Ván chưa bắt đầu hoặc đã kết thúc.")
		return
	var mark := BoardState.Mark.EMPTY
	if peer_id == x_peer:
		mark = BoardState.Mark.X
	elif peer_id == o_peer:
		mark = BoardState.Mark.O
	if mark != board_state.current_player:
		_reject(peer_id, "Chưa tới lượt của bạn.")
		return
	if known_revision != revision or known_round_id != round_id:
		_reject(peer_id, "Trạng thái bàn đã thay đổi.")
		return
	if macro_index < 0 or macro_index >= 9 or cell_index < 0 or cell_index >= 9:
		_reject(peer_id, "Tọa độ không hợp lệ.")
		return
	if not board_state.try_play(_coord(macro_index), _coord(cell_index)):
		_reject(peer_id, "Nước đi không hợp lệ.")
		return
	revision += 1
	if board_state.outcome != BoardState.Mark.EMPTY:
		phase = Phase.FINISHED
	_broadcast_snapshot()
	if phase == Phase.FINISHED:
		_broadcast_vote_status()


func _on_rematch_requested(peer_id: int, accept: bool, requested_round_id: int) -> void:
	if _closing or phase != Phase.FINISHED or requested_round_id != round_id:
		return
	if peer_id == x_peer:
		if x_vote != -1:
			return
		x_vote = 1 if accept else 0
	elif peer_id == o_peer:
		if o_vote != -1:
			return
		o_vote = 1 if accept else 0
	else:
		return
	_broadcast_vote_status()
	if not accept:
		_close_match("Một người chơi không chọn chơi lại.")
	elif x_vote == 1 and o_vote == 1:
		var previous_x := x_peer
		x_peer = o_peer
		o_peer = previous_x
		board_state.reset()
		revision = 0
		round_id += 1
		x_vote = -1
		o_vote = -1
		phase = Phase.PLAYING
		_start_clocks()
		NetworkManager.send_mark(x_peer, BoardState.Mark.X)
		NetworkManager.send_mark(o_peer, BoardState.Mark.O)
		_broadcast_snapshot()


func _start_clocks() -> void:
	x_ms = START_TIME_MS
	o_ms = START_TIME_MS
	finish_reason = 0
	_timeout_winner = BoardState.Mark.EMPTY
	_last_tick_ms = Time.get_ticks_msec()
	_last_clock_sync_ms = _last_tick_ms


func _settle_clock() -> void:
	if phase != Phase.PLAYING or _closing:
		return
	var now := Time.get_ticks_msec()
	var elapsed := maxi(0, now - _last_tick_ms)
	_last_tick_ms = now
	if board_state.current_player == BoardState.Mark.X:
		x_ms = maxi(0, x_ms - elapsed)
		if x_ms == 0:
			_timeout_winner = BoardState.Mark.O
	else:
		o_ms = maxi(0, o_ms - elapsed)
		if o_ms == 0:
			_timeout_winner = BoardState.Mark.X
	if _timeout_winner != BoardState.Mark.EMPTY:
		finish_reason = 1
		phase = Phase.FINISHED
		_broadcast_snapshot()
		_broadcast_vote_status()


func _broadcast_clock() -> void:
	if x_peer != 0:
		NetworkManager.send_clock(x_peer, x_ms, o_ms, revision, round_id)
	if o_peer != 0:
		NetworkManager.send_clock(o_peer, x_ms, o_ms, revision, round_id)


func _broadcast_vote_status() -> void:
	if x_peer != 0:
		NetworkManager.send_rematch_status(x_peer, x_vote, o_vote, round_id)
	if o_peer != 0:
		NetworkManager.send_rematch_status(o_peer, x_vote, o_vote, round_id)


func _close_match(reason: String) -> void:
	if _closing:
		return
	if phase != Phase.FINISHED and reported_round != maxi(1, round_id):
		bridge.result(true)
	_closing = true
	phase = Phase.ABORTED
	if x_peer != 0:
		NetworkManager.send_session_close(x_peer, reason)
	if o_peer != 0:
		NetworkManager.send_session_close(o_peer, reason)
	get_tree().create_timer(5.0).timeout.connect(_reset_session)


func _reset_session() -> void:
	# Forget old players before disconnecting so peer_left cannot close a new session.
	var old_peers := [x_peer, o_peer]
	x_peer = 0
	o_peer = 0
	for peer_id in old_peers:
		if peer_id == 0 or peer_id not in multiplayer.get_peers():
			continue
		multiplayer.multiplayer_peer.disconnect_peer(peer_id)
	board_state.reset()
	revision = 0
	round_id = 0
	x_vote = -1
	o_vote = -1
	x_ms = START_TIME_MS
	o_ms = START_TIME_MS
	finish_reason = 0
	_timeout_winner = BoardState.Mark.EMPTY
	_last_tick_ms = 0
	_last_clock_sync_ms = 0
	phase = Phase.WAITING
	reported_round = 0
	bridge.ended()
	_closing = false
	print("Session cleared; waiting for two new players on UDP %d" % NetworkManager.listen_port)


func _reject(peer_id: int, message: String) -> void:
	if peer_id != x_peer and peer_id != o_peer:
		return
	NetworkManager.reject_move(peer_id, message)
	_send_snapshot(peer_id)


func _broadcast_snapshot() -> void:
	if phase == Phase.FINISHED and reported_round != round_id:
		reported_round = round_id
		bridge.result()
	if x_peer != 0:
		_send_snapshot(x_peer)
	if o_peer != 0:
		_send_snapshot(o_peer)


func _send_snapshot(peer_id: int) -> void:
	var cells := PackedInt32Array()
	var boards := PackedInt32Array()
	for macro_index in range(9):
		var macro := _coord(macro_index)
		boards.append(board_state.get_board_status(macro))
		for cell_index in range(9):
			cells.append(board_state.get_cell(macro, _coord(cell_index)))
	var active := board_state.active_macro_board
	var active_index := -1 if active == BoardState.FREE_BOARD else active.y * 3 + active.x
	var result := _timeout_winner if finish_reason == 1 else board_state.outcome
	NetworkManager.send_snapshot(peer_id, cells, boards, active_index,
		board_state.current_player, result, revision, phase, round_id,
		x_ms, o_ms, finish_reason)


func _coord(index: int) -> Vector2i:
	return Vector2i(index % 3, index / 3)
