using Godot;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

public partial class GameController : Node {
	[Signal] public delegate void DecisionByPlayerEventHandler(int character, int action);
	
	[Export] public BattleManager BattleManager;
	[Export] public UIManager UIManager;
	[Export] public CommandMenu Menu;

	public List<Combatant> Team;
	public List<Combatant> LivingTeam;
	public List<Combatant> Enemies;
	public List<Combatant> Targets;
	public Combatant CurrentTeamMember;
	public Combatant Target;
	public bool targeting;
	public int CurrentPos;
	public int CurrentAction;
	
	
	// Called when the node enters the scene tree for the first time. 
	public override void _Ready() {
		Team = BattleManager.GetTeam();
		Enemies = BattleManager.GetEnemies();
		LivingTeam = Team;
		Targets = new List<Combatant>();
		CurrentPos = 0;

		StartTurn();
		StartThinking();
	}

	public void StartTurn() {
		BattleManager.RoundCompleted += () =>
		{
			GetLivingMembers();
			CurrentPos = 0;
			Menu.Open();
			StartThinking();
		};
		Menu.ActionChosen += action => {
			CurrentAction = action;
			GetLivingMembers();

			CurrentTeamMember = LivingTeam[CurrentPos];
			if (action == 0 || action == 1) {
				UIManager.TargetSelectionMode();
				targeting = true;
			}
			else {
				CurrentTeamMember.SetThinking(false);
			}

			CurrentTeamMember.Decision = new BattleAction(CurrentAction);

			EmitSignal(SignalName.DecisionByPlayer, CurrentPos, action);
			if (!targeting) {
				AdvanceToNextCharacter();
			}
		};
		UIManager.EnemiesSelected += targets => {
			GetLivingMembers();

			CurrentTeamMember.Decision = new BattleAction(CurrentAction, targets.ToList());
			CurrentTeamMember.SetThinking(false);

			AdvanceToNextCharacter();
			targeting = false;
		};
		
		UIManager.TargetSelectionCanceled += () => {
			targeting = false;
			GetLivingMembers();

			if (CurrentPos >= 0 && CurrentPos < LivingTeam.Count) {
				CurrentTeamMember = LivingTeam[CurrentPos];
				CurrentTeamMember.SetThinking(true);
			}
		};
		
	}
	
	private void StartThinking() {
		GetLivingMembers();

		if (CurrentPos >= LivingTeam.Count)
			CurrentPos = LivingTeam.Count - 1;

		LivingTeam[CurrentPos].SetThinking(true);
	}
	
	private void AdvanceToNextCharacter() {
		GetLivingMembers();

		CurrentPos++;

		if (CurrentPos >= LivingTeam.Count) {
			Menu.Close();
			BattleManager.StartBattle();
			CurrentPos = 0;
			return;
		}

		StartThinking();
	}
	
	public void PrepareEncounter()
	{
		GetLivingMembers();

		if (LivingTeam.Count == 0)
			return;

		CurrentPos = 0;
		Menu.Open();
		StartThinking();
	}

	public void GetLivingMembers() {
		LivingTeam = Team.Where(character => !character.Dead).ToList();
	}
}
