extends Node
var router: Node
var game: Node
var match_id := ""
var tickets: Dictionary = {}
var users: Dictionary = {}
var pending: Dictionary = {}
var expires_at := 0
var ending := false

func _process(_delta: float) -> void:
	if expires_at > 0 and Time.get_ticks_msec() >= expires_at and game.phase == 0:
		expires_at = 0
		game._close_match("Players did not join in time.")
	if ending and pending.is_empty() and router.authenticated:
		router.send({"type":"ended", "match":match_id})
		router.remove_match(match_id)

func _entry(peer: int, id: String, ticket: String) -> void:
	if not router.authenticated or ending or id != match_id or not tickets.has(ticket) or users.has(peer):
		multiplayer.multiplayer_peer.disconnect_peer(peer)
		return
	if game._closing or game.phase != 0 or users.size() >= 2:
		multiplayer.multiplayer_peer.disconnect_peer(peer)
		return
	users[peer] = tickets[ticket]
	router.peers[peer] = self
	tickets.erase(ticket)
	game._on_peer_joined(peer)
func result(aborted: bool = false) -> void:
	var round_number: int = maxi(1, game.round_id)
	if pending.has(round_number) or match_id.is_empty():
		return
	var outcome: int = game._timeout_winner if game.finish_reason == 1 else game.board_state.outcome
	var winner: int = 0
	if not aborted:
		if outcome == BoardState.Mark.X:
			winner = users.get(game.x_peer, 0)
		elif outcome == BoardState.Mark.O:
			winner = users.get(game.o_peer, 0)
	pending[round_number] = {"type":"result", "match":match_id, "round":round_number, "winner":winner, "result":"Aborted" if aborted else ("Draw" if winner == 0 else "Win"), "reason":"Disconnect" if aborted else ("Timeout" if game.finish_reason == 1 else "Board")}
func ended() -> void:
	expires_at = 0
	ending = true
