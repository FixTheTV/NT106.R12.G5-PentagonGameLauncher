extends Node

const GUNSHOTS = [
 preload("res://SFX/PistolFired.ogg"),
 preload("res://SFX/SniperFired.ogg"),
 preload("res://SFX/ShotgunNew.ogg"),
]
const HIT = preload("res://SFX/PlayerHitSound.ogg")
const HEADSHOT = preload("res://SFX/Headshot.ogg")
const DIE = preload("res://SFX/Die.ogg")
const WIN = preload("res://SFX/Win.ogg")
const LOSE = preload("res://SFX/Lose.ogg")
const BACKGROUND = preload("res://SFX/IntenseBG.ogg")

@export var gunshot_volume_db := -9.0
@export var impact_volume_db := -8.0
@export var result_volume_db := -6.0
@export var music_volume_db := -22.0

var effects: Dictionary = {}
var gunshot_players: Dictionary[int, AudioStreamPlayer] = {}
var next_gunshot_at: Dictionary[int, int] = {}
var music: AudioStreamPlayer

func _ready():

 for sound in [HIT, HEADSHOT, DIE]:
  effects[sound] = _make_player(sound, impact_volume_db, 4)
 for sound in [WIN, LOSE]:
  effects[sound] = _make_player(sound, result_volume_db, 1)
 var loop_stream := BACKGROUND.duplicate() as AudioStreamOggVorbis
 loop_stream.loop = true
 music = _make_player(loop_stream, music_volume_db, 1)
 music.play()

func gunshot(shooter: int, weapon_id: int, attack_speed: float):
 if not WeaponCatalog.valid(weapon_id) or attack_speed <= 0.0: return
 var now := Time.get_ticks_msec()
 if now < next_gunshot_at.get(shooter, 0): return
 next_gunshot_at[shooter] = now + ceili(1000.0 / attack_speed)

 var sound: AudioStream = GUNSHOTS[weapon_id]
 var player: AudioStreamPlayer = gunshot_players.get(shooter)
 if player == null:
  player = _make_player(sound, gunshot_volume_db, 1)
  gunshot_players[shooter] = player
 elif player.stream != sound:
  player.stream = sound
 player.play()

func impact(headshot: bool, died: bool):
 effects[HEADSHOT if headshot else HIT].play()
 if died: effects[DIE].play()

func match_finished(winner: int, local_peer: int):
 music.volume_db = music_volume_db - 10.0
 if winner != 0:
  effects[WIN if winner == local_peer else LOSE].play()

func match_active():
 music.volume_db = music_volume_db
 effects[WIN].stop()
 effects[LOSE].stop()

func stop_music():
 music.stop()
 for player in gunshot_players.values(): player.queue_free()
 gunshot_players.clear()
 next_gunshot_at.clear()

func _make_player(sound: AudioStream, volume_db: float, voices: int) -> AudioStreamPlayer:
 var player := AudioStreamPlayer.new()
 player.stream = sound
 player.volume_db = volume_db
 player.max_polyphony = voices
 add_child(player)
 return player
