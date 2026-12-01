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

		if collider.name == "Paddle":

			paddle_hit.emit()
			
			var paddle_width = collider.get_node("CollisionShape2D").shape.size.x

			var offset = (global_position.x - collider.global_position.x) / (paddle_width / 2.0) * 2
			
			velocity.x = offset * speed * 2
			velocity.y = -speed
		else:
			velocity = velocity.bounce(collision.get_normal())
