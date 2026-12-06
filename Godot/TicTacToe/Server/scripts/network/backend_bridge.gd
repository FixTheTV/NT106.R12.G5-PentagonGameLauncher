extends Node
const Session = preload("res://scripts/game/game_session.gd")
const Context = preload("res://scripts/network/match_context.gd")
var tcp := StreamPeerTCP.new()
var buffer := PackedByteArray()
var authenticated := false
var hello_sent := false
var sessions: Dictionary = {}
var peers: Dictionary = {}
var rpc_windows: Dictionary = {}
var frame_started := 0
var last_retry := 0
var reconnect_at := 0

func _ready() -> void:
	NetworkManager.peer_joined.connect(_connected)
	NetworkManager.peer_left.connect(_left)
	NetworkManager.ticket_received.connect(_entry)
	NetworkManager.move_requested.connect(_move)
	NetworkManager.rematch_requested.connect(_rematch)
	var error := NetworkManager.start_server()
	if error != OK:
		push_error("Cannot listen on game UDP port: %s" % error_string(error))
		get_tree().quit(1)
	print("Multi-match server listening on UDP %d" % NetworkManager.listen_port)

func _process(_delta: float) -> void:
	tcp.poll()
	var now := Time.get_ticks_msec()
	if tcp.get_status() == StreamPeerTCP.STATUS_NONE or tcp.get_status() == StreamPeerTCP.STATUS_ERROR:
		if authenticated:
			for ctx in sessions.values():
				ctx.game._close_match("Backend disconnected.")
		authenticated = false
		hello_sent = false
		buffer.clear()
		if now >= reconnect_at:
			reconnect_at = now + 3000
			tcp.connect_to_host("127.0.0.1", 12346)
		return
	if tcp.get_status() != StreamPeerTCP.STATUS_CONNECTED:
		return
	if not hello_sent:
		hello_sent = true
		send({"type":"hello", "version":2, "matches":sessions.keys()})
	if not buffer.is_empty() and frame_started > 0 and now - frame_started > 10000:
		tcp.disconnect_from_host()
		return
	var available := tcp.get_available_bytes()
	if available > 0:
		var received := tcp.get_data(available)
		if received[0] != OK:
			tcp.disconnect_from_host()
			return
		if buffer.is_empty():
			frame_started = now
		buffer.append_array(received[1])
	while buffer.size() >= 6:
		var size := buffer.decode_s32(0)
		if size < 8 or size > 16008:
			tcp.disconnect_from_host()
			return
		if buffer.size() < size:
			break
		if buffer.decode_u16(4) != 3000 or buffer.decode_u16(6) != size - 8:
			tcp.disconnect_from_host()
			return
		var value = JSON.parse_string(buffer.slice(8, size).get_string_from_utf8())
		buffer = buffer.slice(size)
		frame_started = now if not buffer.is_empty() else 0
		if value is Dictionary:
			_receive(value)
	if authenticated and now - last_retry >= 2000:
		last_retry = now
		for ctx in sessions.values():
			for value in ctx.pending.values():
				send(value)

func _receive(value: Dictionary) -> void:
	var id: String = value.get("match", "")
	match value.get("type", ""):
		"hello_ok":
			authenticated = true
			for old_id in sessions.keys():
				if old_id not in value.get("matches", []):
					remove_match(old_id)
		"prepare":
			if not authenticated:
				return
			if sessions.has(id):
				send({"type":"prepared", "match":id})
				return
			if sessions.size() >= 32 or id.is_empty():
				send({"type":"rejected", "match":id})
				return
			var ctx = Context.new()
			ctx.router = self
			ctx.match_id = id
			ctx.game = Session.new()
			ctx.game.bridge = ctx
			for i in range(2):
				ctx.tickets[value.tickets[i]] = int(value.users[i])
			ctx.expires_at = Time.get_ticks_msec() + 30000
			sessions[id] = ctx
			add_child(ctx)
			ctx.add_child(ctx.game)
			send({"type":"prepared", "match":id})
		"result_ack":
			if sessions.has(id):
				sessions[id].pending.erase(int(value.round))
		"cancel":
			remove_match(id)

func remove_match(id: String) -> void:
	if not sessions.has(id):
		return
	var ctx = sessions[id]
	sessions.erase(id)
	for peer in ctx.users.keys():
		peers.erase(peer)
		if peer in multiplayer.get_peers():
			multiplayer.multiplayer_peer.disconnect_peer(peer)
	ctx.queue_free()

func _entry(peer: int, id: String, ticket: String) -> void:
	if not _allow_rpc(peer):
		return
	if peers.has(peer) or not sessions.has(id):
		multiplayer.multiplayer_peer.disconnect_peer(peer)
		return
	sessions[id]._entry(peer, id, ticket)

func _connected(peer: int) -> void:
	get_tree().create_timer(5.0).timeout.connect(func() -> void:
		if not peers.has(peer) and peer in multiplayer.get_peers():
			multiplayer.multiplayer_peer.disconnect_peer(peer))

func _left(peer: int) -> void:
	rpc_windows.erase(peer)
	if peers.has(peer):
		var ctx = peers[peer]
		peers.erase(peer)
		ctx.game._on_peer_left(peer)

func _move(peer: int, macro_index: int, cell: int, revision: int, round_id: int) -> void:
	if not _allow_rpc(peer):
		return
	if peers.has(peer):
		peers[peer].game._on_move_requested(peer, macro_index, cell, revision, round_id)

func _rematch(peer: int, accept: bool, round_id: int) -> void:
	if not _allow_rpc(peer):
		return
	if peers.has(peer):
		peers[peer].game._on_rematch_requested(peer, accept, round_id)

func send(value: Dictionary) -> void:
	var body := JSON.stringify(value).to_utf8_buffer()
	var packet := PackedByteArray()
	packet.resize(8)
	packet.encode_s32(0, body.size() + 8)
	packet.encode_u16(4, 3000)
	packet.encode_u16(6, body.size())
	packet.append_array(body)
	if tcp.put_data(packet) != OK:
		tcp.disconnect_from_host()

func _allow_rpc(peer: int) -> bool:
	var now := Time.get_ticks_msec()
	var window: Array = rpc_windows.get(peer, [])
	while not window.is_empty() and now - int(window[0]) >= 1000:
		window.pop_front()
	if window.size() >= 20:
		multiplayer.multiplayer_peer.disconnect_peer(peer)
		_left(peer)
		return false
	window.append(now)
	rpc_windows[peer] = window
	return true
