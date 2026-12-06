extends CanvasLayer

var server: Node
var match_id: LineEdit
var status: RichTextLabel
var tick_timer: Timer

func _ready():
 server = get_parent()
 if DisplayServer.get_name() == "headless": return
 var background := ColorRect.new()
 background.color = Color("#0b0d10")
 add_child(background)
 background.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
 var margin := MarginContainer.new()
 background.add_child(margin)
 margin.set_anchors_and_offsets_preset(Control.PRESET_FULL_RECT)
 for edge in ["left", "right", "top", "bottom"]:
  margin.add_theme_constant_override("margin_" + edge, 20)
 var column := VBoxContainer.new()
 column.add_theme_constant_override("separation", 12)
 margin.add_child(column)
 var title := Label.new()
 title.text = "CrossFire Server"
 title.add_theme_font_size_override("font_size", 24)
 column.add_child(title)
 match_id = LineEdit.new()
 match_id.placeholder_text = "Nhập match ID đầy đủ hoặc tiền tố"
 column.add_child(match_id)
 status = RichTextLabel.new()
 status.selection_enabled = true
 status.size_flags_vertical = Control.SIZE_EXPAND_FILL
 column.add_child(status)
 match_id.text_changed.connect(func(_value): refresh())
 tick_timer = Timer.new()
 tick_timer.wait_time = 0.25
 tick_timer.timeout.connect(refresh)
 add_child(tick_timer)
 tick_timer.start()
 call_deferred("refresh")

func refresh():
 var lines := PackedStringArray()
 lines.append("Phòng đang chạy: %d | Backend: %s" % [
  server.arenas.size(),
  "đã kết nối" if server.get_node("BackendBridge").authenticated else "chưa kết nối"
 ])
 lines.append("")
 var query := match_id.text.strip_edges().to_lower()
 var matches: Array[String] = []
 for key in server.arenas:
  var display: String = key if not key.is_empty() else "local"
  if query.is_empty(): lines.append(display)
  elif display == query:
   matches.assign([key])
   break
  elif display.begins_with(query): matches.append(key)
 if query.is_empty():
  if server.arenas.is_empty(): lines.append("Chưa có trận.")
 elif matches.size() != 1:
  lines.append("Không tìm thấy trận." if matches.is_empty() else "Có nhiều kết quả. Nhập thêm ký tự.")
 else:
  describe_match(matches[0], lines)
 status.text = "\n".join(lines)

func describe_match(key: String, lines: PackedStringArray):
 var world = server.arenas[key].world
 var manager = world.get_node("MatchManager")
 lines.append("Match: " + (key if not key.is_empty() else "local"))
 lines.append("Series %d | Round %d | %s | %.1f s | Server tick %d" % [
  manager.match_id, manager.round_number, manager.phase, manager.remaining, world.server_tick
 ])
 for peer in world.players:
  var player = world.players[peer]
  var input: Dictionary = Network.inputs.get(peer, {})
  lines.append("")
  lines.append("%s  (peer %d)  |  điểm %d" % [
   player.get_meta("username"), peer, manager.scores.get(peer, 0)
  ])
  lines.append("  Position: (%.2f, %.2f)  |  Velocity: (%.2f, %.2f)" % [
   player.position.x, player.position.y, player.velocity.x, player.velocity.y
  ])
  lines.append("  HP: %d  |  Ammo: %d  |  %s" % [
   player.health, player.ammo, player.weapon.display_name
  ])
  lines.append("  Last processed tick: %d  |  Last received tick: %d  |  Queue: %d" % [
   input.get("last_processed_tick", -1), input.get("received_tick", -1),
   input.get("pending", {}).size()
  ])
