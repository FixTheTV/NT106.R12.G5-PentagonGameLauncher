extends Node
var tcp := StreamPeerTCP.new()
var buffer := PackedByteArray()
var authenticated := false
var hello_sent := false
var sessions: Dictionary = {}
var frame_started := 0
var last_retry := 0
var reconnect_at := 0

func _process(_delta: float) -> void:
	tcp.poll()
	var now := Time.get_ticks_msec()
	if tcp.get_status() == StreamPeerTCP.STATUS_NONE or tcp.get_status() == StreamPeerTCP.STATUS_ERROR:
		authenticated = false
		hello_sent = false
		buffer.clear()
		if now >= reconnect_at:
			reconnect_at = now + 3000
			tcp.disconnect_from_host()
			tcp.connect_to_host("127.0.0.1", 12347)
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
		for key in sessions.keys():
			var ctx: Dictionary = sessions[key]
			if not ctx.ending and ctx.users.size() < 2 and now >= ctx.expires:
				get_parent().close_match(key)
			if not sessions.has(key): continue
			finish_if_saved(key)
			for value in ctx.pending.values():
				send(value)

func _receive(value: Dictionary):
	var id: String = value.get("match","")
	match value.get("type",""):
		"hello_ok":
			authenticated = true
			for key in sessions.keys():
				if key not in value.matches:
					sessions.erase(key)
					get_parent().close_match(key, false)
		"prepare":
			if sessions.has(id):
				send({"type":"prepared","match":id})
				return
			if not authenticated or sessions.size() >= get_parent().MAX_MATCHES:
				send({"type":"rejected","match":id})
				return
			var tickets := {}
			for i in range(2): tickets[value.tickets[i]] = int(value.users[i])
			sessions[id] = {"tickets":tickets,"users":{},"pending":{},"series":0,"ending":false,"expires":Time.get_ticks_msec()+30000}
			send({"type":"prepared","match":id})
		"result_ack":
			if sessions.has(id):
				sessions[id].pending.erase(int(value.round))
				finish_if_saved(id)
		"cancel":
			get_parent().close_match(id)

func admit(peer: int, id: String, ticket: String) -> bool:
	if not authenticated: return false
	if not sessions.has(id): return false
	var ctx: Dictionary = sessions[id]
	if ctx.ending or not ctx.tickets.has(ticket): return false
	ctx.users[peer] = ctx.tickets[ticket]
	ctx.tickets.erase(ticket)
	return true

func report(id: String, winner: int, reason: String):
	if not sessions.has(id): return
	var ctx: Dictionary = sessions[id]
	if ctx.ending or (winner != 0 and not ctx.users.has(winner)): return
	ctx.series += 1
	var msg := {"type":"result","match":id,"round":ctx.series,"winner":ctx.users.get(winner, 0),"result":"Draw" if winner == 0 else "Win","reason":reason}
	ctx.pending[ctx.series] = msg
	if authenticated: send(msg)

func end_session(id: String):
	if not sessions.has(id): return
	sessions[id].ending = true
	finish_if_saved(id)

func finish_if_saved(id: String):
	if authenticated and sessions[id].ending and sessions[id].pending.is_empty():
		if send({"type":"ended","match":id}):
			sessions.erase(id)
func send(value: Dictionary) -> bool:
	var body := JSON.stringify(value).to_utf8_buffer()
	var packet := PackedByteArray()
	packet.resize(8)
	packet.encode_s32(0, body.size() + 8)
	packet.encode_u16(4, 3000)
	packet.encode_u16(6, body.size())
	packet.append_array(body)
	if tcp.put_data(packet) == OK: return true
	tcp.disconnect_from_host()
	return false
