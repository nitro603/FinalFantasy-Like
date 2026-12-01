extends Node

signal win
signal loss

@export var target_scene: PackedScene

var score := 0
var misses := 0

const SCORE_TO_WIN := 15
const MAX_MISSES := 5

func _ready():
	$SpawnTimer.timeout.connect(spawn_target)
	
	
func spawn_target():
	var target = target_scene.instantiate()

	target.position = Vector2(
		randf_range(100, 700),
		randf_range(100, 400)
	)

	target.clicked.connect(
		func():
			score += 1

			$CanvasLayer/ScoreLabel.text = str(score)

			target.queue_free()

			if score >= SCORE_TO_WIN:
				win.emit()
	)

	$Targets.add_child(target)

	start_target_lifetime(target)
	
func start_target_lifetime(target):

	await get_tree().create_timer(1.5).timeout

	if is_instance_valid(target):

		misses += 1

		target.queue_free()

		if misses >= MAX_MISSES:
			loss.emit()
