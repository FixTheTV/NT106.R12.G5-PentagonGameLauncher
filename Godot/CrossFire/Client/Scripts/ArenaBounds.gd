@tool
extends Node2D

@export var bounds := Rect2i(-1280, -720, 3840, 2160):
 set(value):
  bounds = value
  _refresh_floor()
  queue_redraw()

func _ready():
 _refresh_floor()

func _refresh_floor():
 var floor_polygon := get_node_or_null("Floor") as Polygon2D
 if floor_polygon == null: return
 var start := Vector2(bounds.position)
 var finish := Vector2(bounds.end)
 floor_polygon.polygon = PackedVector2Array([start, Vector2(finish.x, start.y), finish, Vector2(start.x, finish.y)])

func _draw():
 if Engine.is_editor_hint():
  draw_rect(Rect2(bounds), Color(0.28, 0.86, 1.0), false, 8.0)
