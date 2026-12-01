extends CharacterBody2D

@export var move_speed := 150.0

func _physics_process(delta):
	var direction := 0

	if Input.is_action_pressed("ui_left"):
		direction -= 1

	if Input.is_action_pressed("ui_right"):
		direction += 1

	velocity.x = direction * move_speed

	move_and_slide()
