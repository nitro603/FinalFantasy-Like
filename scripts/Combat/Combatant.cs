using System.Diagnostics;
using System.Threading.Tasks;
using Godot;


public partial class Combatant : PanelContainer{
	[Export] public int MaxHp = 100;
	[Export] public int CurrentHp = 100; 
	[Export] public CombatantStats Data;
	[Export] public UnitStatusPanel Panel;
	
	private AnimationTree _animationTree;
	private AnimationNodeStateMachinePlayback _playback;
	private AnimationPlayer _animationPlayer;
	private Sprite2D Sprite;
	private AutoBattler _CombatantAI;
	public BattleAction Decision;
	public bool Highlighted;
	public bool Dead;


	public override void _Ready() {
		Sprite = GetNode<Sprite2D>("VBoxContainer/Control/Character/Texture");
		_animationTree = GetNode<AnimationTree>("AnimationTree");
		_animationPlayer = GetNode<AnimationPlayer>("AnimationPlayer");
		Sprite.SetTexture(Data.Sprite);
		Panel.SetValues(CurrentHp, MaxHp);

		_animationTree.Active = true;
		_playback = (AnimationNodeStateMachinePlayback)
		_animationTree.Get("parameters/playback");
		
		if (_playback != null)
			_playback.Travel("Idle");
	}
	
	public void SetThinking(bool thinking) {
		Debug.Print(thinking.ToString());
		if (Dead || _playback == null)
			return;

		_playback.Travel(thinking ? "Thinking" : "Idle");
	}
	
	public async Task PlayOneShotAsync(StringName stateName) {
		if (_playback == null || _animationPlayer == null)
			return;

		// This must match a state name in the AnimationTree state machine,
		// such as "Attack" or "Hit".
		_playback.Travel(stateName);
		

		// The animation assigned to that state should be non-looping.
		await ToSignal(
			_animationTree,
			AnimationMixer.SignalName.AnimationFinished
		);

		// Don't switch a defeated combatant back to idle.
		if (!Dead)
			_playback.Travel("Idle");
	}

	public void TakeDamage(int opponentDamage) {
		Panel.ReduceByAttack(opponentDamage);
		CurrentHp = CurrentHp - opponentDamage < 0 ? 0 : CurrentHp - opponentDamage;
		Dead = CurrentHp == 0;
		
		if (Dead)
			Modulate = new Color(1, 1, 1, 0);
	}

	public void SetAI(AutoBattler ai) {
		_CombatantAI = ai;
	}

	public void GenerateDecision() {
		Decision = _CombatantAI.Choose();
	}

	public void SetHighlighted(bool highlighted) {
		Sprite.Modulate = highlighted ? Colors.Red : Colors.White;
	}

}
