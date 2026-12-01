extends CharacterBody2D

@export var speed := 75.0
@export var gravity := 400.0
signal paddle_hit
signal dropped

func _ready():
	velocity = Vector2(
		randf_range(1, 1),
		-1
	).normalized() * speed


func _physics_process(delta):

	# Apply gravity
	velocity.y += gravity * delta

	var collision = move_and_collide(velocity * delta)

	if collision:
		var collider = collision.get_collider()
		
		if collider.name == "MiniGameFloor":
			print("MR PRESIDENT GET DOWN")
			dropped.emit()
		if collider.name == "paddle":
			paddle_hit.emit()
			print("BANG")
		velocity = velocity.bounce(collision.get_normal())
