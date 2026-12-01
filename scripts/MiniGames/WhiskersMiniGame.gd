extends "res://scripts/MiniGames/MiniGameTemplate.gd"
@export var ball: Node2D
var score = 0
signal completed(result)

func _ready() -> void:
	ball.paddle_hit.connect(increase_score)
	ball.dropped.connect(ball_dropped)

func _process(delta: float) -> void:
	if score == 10:
		win.emit()
		queue_free()

func increase_score():
	score += 1

func ball_dropped():
	loss.emit()
	queue_free()
