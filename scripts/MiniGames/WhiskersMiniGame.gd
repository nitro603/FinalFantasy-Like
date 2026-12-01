extends "res://scripts/MiniGames/MiniGameTemplate.gd"
@export var ball: Node2D
var score
signal completed(result)

func _ready() -> void:
	score = 0
	$UI/Label.text = str(score)
	ball.paddle_hit.connect(increase_score)
	ball.dropped.connect(ball_dropped)

func _process(delta: float) -> void:
	$UI/Label.text = str(score)
	if score == 10:
		win.emit()
		print("MINIGAME SUCESS!!!")
		queue_free()

func increase_score():
	score += 1
	$UI/Label.text = str(score)

func ball_dropped():
	loss.emit()
	queue_free()
