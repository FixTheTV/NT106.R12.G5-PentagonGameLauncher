extends RefCounted

signal trying_lan
signal exhausted(message: String)

const ATTEMPT_SECONDS := 6.0

var _api: MultiplayerAPI
var _tree: SceneTree
var _pending: ENetMultiplayerPeer
var _lan_host := ""
var _lan_port := 0


func start(api: MultiplayerAPI, tree: SceneTree, host: String, port: int) -> Error:
	_api = api
	_tree = tree
	for arg in OS.get_cmdline_user_args():
		if arg.begins_with("--lan-server-ip="):
			_lan_host = arg.trim_prefix("--lan-server-ip=")
		elif arg.begins_with("--lan-server-port="):
			_lan_port = arg.trim_prefix("--lan-server-port=").to_int()
	if not _valid(_lan_host, _lan_port) or (_lan_host == host and _lan_port == port):
		_lan_host = ""
	_api.connection_failed.connect(_on_failure)
	_api.connected_to_server.connect(_on_connected)
	var error := _open(host, port)
	return error if error == OK else _fallback_or_finish(error)


func _open(host: String, port: int) -> Error:
	if not _valid(host, port):
		return ERR_INVALID_PARAMETER
	var peer := ENetMultiplayerPeer.new()
	var error := peer.create_client(host, port)
	if error != OK:
		return error
	_pending = peer
	_api.multiplayer_peer = peer
	_tree.create_timer(ATTEMPT_SECONDS).timeout.connect(func() -> void:
		if _pending == peer and peer.get_connection_status() != MultiplayerPeer.CONNECTION_CONNECTED:
			_advance(peer))
	return OK


func _valid(host: String, port: int) -> bool:
	return not host.is_empty() and not host.contains(" ") and port >= 1 and port <= 65535


func _on_failure() -> void:
	if _pending != null:
		_advance.call_deferred(_pending)


func _advance(peer: ENetMultiplayerPeer) -> void:
	if _pending != peer:
		return
	_pending = null
	if _api.multiplayer_peer == peer:
		_api.multiplayer_peer = null
	peer.close()
	_fallback_or_finish(ERR_CANT_CONNECT)


func _fallback_or_finish(error: Error) -> Error:
	if not _lan_host.is_empty():
		var host := _lan_host
		_lan_host = ""
		trying_lan.emit()
		error = _open(host, _lan_port)
		if error == OK:
			return OK
	_stop()
	exhausted.emit("Không kết nối được tới game server: %s" % error_string(error))
	return error


func _on_connected() -> void:
	_pending = null
	_stop()


func _stop() -> void:
	_api.connection_failed.disconnect(_on_failure)
	_api.connected_to_server.disconnect(_on_connected)
