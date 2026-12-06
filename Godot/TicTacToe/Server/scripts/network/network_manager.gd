extends Node

## This RPC script and its autoload name must be identical in both projects.
signal ticket_received(peer_id: int, match_id: String, ticket: String)
signal peer_joined(peer_id: int)
signal peer_left(peer_id: int)
signal move_requested(peer_id: int, macro_index: int, cell_index: int, revision: int, round_id: int)
signal rematch_requested(peer_id: int, accept: bool, round_id: int)
signal connected
signal connection_lost(message: String)
signal mark_assigned(mark: int)
signal snapshot_received(cells: PackedInt32Array, boards: PackedInt32Array,
	active_board: int, current_player: int, outcome: int, revision: int, phase: int,
	round_id: int, x_ms: int, o_ms: int, finish_reason: int)
signal clock_received(x_ms: int, o_ms: int, revision: int, round_id: int)
signal move_denied(message: String)
signal rematch_status_received(x_vote: int, o_vote: int, round_id: int)
signal session_closed(reason: String)

const DEBUG_HOST := "127.0.0.1"
const DEBUG_PORT := 7777

var _is_server: bool = false
var _connected: bool = false
var listen_port: int = DEBUG_PORT


func _ready() -> void:
	multiplayer.peer_connected.connect(func(id: int) -> void: peer_joined.emit(id))
	multiplayer.peer_disconnected.connect(func(id: int) -> void: peer_left.emit(id))
	multiplayer.connected_to_server.connect(_on_connected)
	multiplayer.connection_failed.connect(_on_connection_failed)
	multiplayer.server_disconnected.connect(_on_server_disconnected)


func start_server() -> Error:
	var port := _port_from_args()
	if port == -1:
		return ERR_INVALID_PARAMETER
	_is_server = true
	var peer := ENetMultiplayerPeer.new()
	var error := peer.create_server(port, 80)
	if error == OK:
		multiplayer.multiplayer_peer = peer
		listen_port = port
	else:
		_is_server = false
	return error


func connect_from_args() -> Error:
	var host := _option_from_args("--server-ip", DEBUG_HOST)
	var port := _port_from_args()
	if host.is_empty() or host.contains(" ") or port == -1:
		connection_lost.emit("IP hoặc port không hợp lệ.")
		return ERR_INVALID_PARAMETER
	var peer := ENetMultiplayerPeer.new()
	var error := peer.create_client(host, port)
	if error == OK:
		multiplayer.multiplayer_peer = peer
	else:
		connection_lost.emit("Không thể bắt đầu kết nối: %s" % error_string(error))
	return error


func send_move(macro_index: int, cell_index: int, revision: int, round_id: int) -> void:
	if _connected and not _is_server:
		request_move.rpc_id(1, macro_index, cell_index, revision, round_id)


func send_rematch_vote(accept: bool, round_id: int) -> void:
	if _connected and not _is_server:
		request_rematch.rpc_id(1, accept, round_id)


func send_mark(peer_id: int, mark: int) -> void:
	if _is_server:
		assign_mark.rpc_id(peer_id, mark)


func send_snapshot(peer_id: int, cells: PackedInt32Array, boards: PackedInt32Array,
		active_board: int, current_player: int, outcome: int, revision: int, phase: int,
		round_id: int, x_ms: int, o_ms: int, finish_reason: int) -> void:
	if _is_server:
		sync_board.rpc_id(peer_id, cells, boards, active_board, current_player, outcome,
			revision, phase, round_id, x_ms, o_ms, finish_reason)


func send_clock(peer_id: int, x_ms: int, o_ms: int, revision: int, round_id: int) -> void:
	if _is_server:
		sync_clock.rpc_id(peer_id, x_ms, o_ms, revision, round_id)


func send_rematch_status(peer_id: int, x_vote: int, o_vote: int, round_id: int) -> void:
	if _is_server:
		rematch_vote_status.rpc_id(peer_id, x_vote, o_vote, round_id)


func send_session_close(peer_id: int, reason: String) -> void:
	if _is_server:
		close_session.rpc_id(peer_id, reason)


func reject_move(peer_id: int, message: String) -> void:
	if _is_server:
		move_rejected.rpc_id(peer_id, message)


@rpc("any_peer", "call_remote", "reliable")
func request_move(macro_index: int, cell_index: int, revision: int, round_id: int) -> void:
	if _is_server:
		move_requested.emit(multiplayer.get_remote_sender_id(), macro_index, cell_index, revision, round_id)


@rpc("any_peer", "call_remote", "reliable")
func request_rematch(accept: bool, round_id: int) -> void:
	if _is_server:
		rematch_requested.emit(multiplayer.get_remote_sender_id(), accept, round_id)


@rpc("authority", "call_remote", "reliable")
func assign_mark(mark: int) -> void:
	if not _is_server:
		mark_assigned.emit(mark)


@rpc("authority", "call_remote", "reliable")
func sync_board(cells: PackedInt32Array, boards: PackedInt32Array,
		active_board: int, current_player: int, outcome: int, revision: int, phase: int,
		round_id: int, x_ms: int, o_ms: int, finish_reason: int) -> void:
	if not _is_server:
		snapshot_received.emit(cells, boards, active_board, current_player, outcome,
			revision, phase, round_id, x_ms, o_ms, finish_reason)


@rpc("authority", "call_remote", "unreliable_ordered")
func sync_clock(x_ms: int, o_ms: int, revision: int, round_id: int) -> void:
	if not _is_server:
		clock_received.emit(x_ms, o_ms, revision, round_id)


@rpc("authority", "call_remote", "reliable")
func rematch_vote_status(x_vote: int, o_vote: int, round_id: int) -> void:
	if not _is_server:
		rematch_status_received.emit(x_vote, o_vote, round_id)


@rpc("authority", "call_remote", "reliable")
func close_session(reason: String) -> void:
	if not _is_server:
		session_closed.emit(reason)


@rpc("authority", "call_remote", "reliable")
func move_rejected(message: String) -> void:
	if not _is_server:
		move_denied.emit(message)


func _on_connected() -> void:
	request_entry.rpc_id(1, _option_from_args("--match-id", ""), _option_from_args("--join-ticket", ""))
	_connected = true
	connected.emit()


func _on_connection_failed() -> void:
	_connected = false
	connection_lost.emit("Không kết nối được tới server.")


func _on_server_disconnected() -> void:
	_connected = false
	connection_lost.emit("Mất kết nối tới server.")


func _option_from_args(name: String, fallback: String) -> String:
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with(name + "="):
			return arg.substr(name.length() + 1)
	return fallback


func _port_from_args() -> int:
	var raw := _option_from_args("--server-port", str(DEBUG_PORT))
	if not raw.is_valid_int():
		return -1
	var port := int(raw)
	return port if port >= 1 and port <= 65535 else -1

@rpc("any_peer", "call_remote", "reliable")
func request_entry(match_id: String, ticket: String) -> void:
	if _is_server:
		ticket_received.emit(multiplayer.get_remote_sender_id(), match_id, ticket)
