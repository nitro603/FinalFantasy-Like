using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Godot;
using Godot.Collections;

public partial class UIManager : Control {
	[Signal] public delegate void EnemiesSelectedEventHandler(Array<Combatant> targets);
	[Signal] public delegate void TargetSelectionCanceledEventHandler();

	
	[Export] public BattleManager BattleManager;
	[Export] public CommandMenu Menu;
	[Export] public GameController Controller;
	
	private readonly HashSet<Combatant> _connectedEnemies = new();
	private List<Combatant> Team;
	private List<Combatant> Enemies;
	private Combatant CurrentMember;
	private Queue<Combatant> Targets;
	private int TargetRange;
	private int CurrentRange;
	private bool SelectingTarget;
	
	// Called when the node enters the scene 5tree for the first time.
	public override void _Ready() {
		Team = BattleManager.GetTeam();
		Enemies = BattleManager.GetEnemies();
		Targets = new Queue<Combatant>();
		CurrentRange = 0;
		
		Controller.DecisionByPlayer += (character, action) => {
			var livingTeam = BattleManager.GetTeam().Where(member => !member.Dead).ToList();

			if (character < 0 || character >= livingTeam.Count)
				return;

			CurrentMember = livingTeam[character];
			TargetRange = CurrentMember.Data.TargetRange;
			
			string choice = action == 0 ? "Attack" : action == 1 ? "Ability" : action == 2 ? "Defend" : "Nurture";
			Debug.Print(CurrentMember.Data.Name + " has chosen to cast " + choice);
		};
		
		ConnectToEnemies();
		Menu.ConfirmButton.Pressed += () => OnConfirmButtonPressed();
		Menu.BackButton.Pressed += () => OnBackButtonPressed();
	}

	
	public void ConnectToEnemies() {
		RegisterSpawnedEnemies(Enemies);
	}
	
	public void OnConfirmButtonPressed() {
		if (Targets.Count > 0) {
			Array<Combatant> targets = new Array<Combatant>(Targets);
			CurrentRange = 0;
			SelectingTarget = false;
			Menu.Open();
			EmitSignal(SignalName.EnemiesSelected, targets);
			HideEnemies();
			ClearEnemiesSelected();
			
		}
	}
	public void OnBackButtonPressed() {
		Menu.Open();
		HideEnemies();

		if (SelectingTarget) {
			SelectingTarget = false;
			CurrentRange = 0;
			ClearEnemiesSelected();
			EmitSignal(SignalName.TargetSelectionCanceled);
		}
	}
	
	public void RegisterSpawnedEnemies(IEnumerable<Combatant> newEnemies)
	{
		foreach (Combatant enemy in newEnemies)
		{
			if (enemy == null || !_connectedEnemies.Add(enemy))
				continue;

			enemy.Panel.EnemySelect.Pressed += () => SelectEnemy(enemy);
		}
	}
	
	private void SelectEnemy(Combatant enemy)
	{
		Targets.Enqueue(enemy);
		CurrentRange++;

		if (CurrentRange > TargetRange)
		{
			Combatant priorEnemy = Targets.Dequeue();
			priorEnemy.SetHighlighted(false);
			CurrentRange--;
		}

		HighlightEnemies();
	}
	public void TargetSelectionMode() {
		SelectingTarget = true;
		Menu.Lock();
		ShowEnemies(); 
	}
	

	public void ShowEnemies() {
		foreach (var member in Enemies) {
			Debug.Print(member.Data.Name);
			member.Panel.EnemySelect.Show();
		}
	}
	public void HideEnemies() {
		foreach (var member in Enemies) {
			member.Panel.EnemySelect.Hide();
		}
	}

	public void ClearEnemiesSelected() {
		foreach (var member in Enemies) {
			member.SetHighlighted(false);
		}
		Targets = new Queue<Combatant>();
	}

	public void HighlightEnemies() {
		foreach (var enemy in Targets) {
			enemy.SetHighlighted(true);
		}
	}

}
