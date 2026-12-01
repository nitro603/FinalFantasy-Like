extends Node
@export var game_controler: Node
#@export var reina_minigame: Node
@export var whiskers_minigame: PackedScene
#@export var pedrolino_minigame: Node
#@export var baby_minigame: Node

signal Sucess
signal Failure

var current_character

# Called when the node enters the scene tree for the first time.
func _ready() -> void:
	game_controler.DecisionByPlayer.connect(spawn_mini_game)
	'''
	print(whiskers_minigame)
	reina_minigame.win.connect(mini_game_win)
	pedrolino_minigame.win.connect(mini_game_win)
	baby_minigame.win.connect(mini_game_win)
	reina_minigame.loss.connect(mini_game_loss)
	pedrolino_minigame.loss.connect(mini_game_loss)
	baby_minigame.loss.connect(mini_game_loss)
	'''


# Called every frame. 'delta' is the elapsed time since the previous frame.
func _process(_delta: float) -> void:
	pass

func spawn_mini_game(character: int, action: int):
	print("but my income backwards")
	current_character = character
	if action == 1:
		if character == 0:
			pass
			#$PedrolinoMiniGame.show()
		if character == 1:
			pass
			#$ReinaMiniGame.show()
		if character == 2:
			var newscene = whiskers_minigame.instantiate()
			add_child(newscene)
			#whiskers_minigame.win.connect(mini_game_win)
			#whiskers_minigame.loss.connect(mini_game_loss)
	if action == 3:
		pass
		#$BabyMiniGame.show()

func mini_game_win():
	Sucess.emit(current_character)
	
func mini_game_loss():
	Failure.emit(current_character)
