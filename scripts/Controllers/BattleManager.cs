using Godot;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Linq;

public partial class BattleManager : Node {
	[Signal] public delegate void BattleEndedEventHandler(bool teamDefeated);
	[Signal] public delegate void RoundCompletedEventHandler();

	private AudioManager Audio;
	private TurnQueue Queue;
	private List<Combatant> Team;
	private List<Combatant> Enemies;
	private bool _battleRunning;
	private bool _battleEnded;

	public override void _Ready() {
		var combatants = FindChildren("*", "Node", true, false).OfType<Combatant>().ToList();
		Audio = GetNode<AudioManager>("/root/AudioManager");
		Audio.PlayBattleMusic();
		Team = new List<Combatant>();
		Enemies = new List<Combatant>();
		GroupCombatants(combatants);
		SetOpponents();

		Queue = new TurnQueue(combatants);
	}

	
	
	public async void StartBattle() {
		if (_battleRunning || _battleEnded)
			return;

		_battleRunning = true;
		try {
			await RunBattleAsync();
		}
		finally {
			_battleRunning = false;
		}
	}
	
	private async Task RunBattleAsync() {
		if (FinishBattleIfOver())
			return;

		MakeEnemyDecisions();
		foreach (var character in Queue.CurrentTurnOrder.ToList()) {
			RemoveDead();
			if (FinishBattleIfOver()){
				return;
			}
			if (character.Decision.Action != 0 || character.Dead)
					continue;

			var targets = ResolveTargets(character);
			if (targets.Count == 0)
				continue;

			await BasicAttackAsync(character, targets);

			RemoveDead();
			if (FinishBattleIfOver())
				return;
		}

		EndRound();
		if (!FinishBattleIfOver())
			EmitSignal(SignalName.RoundCompleted);
	}
	
	private bool FinishBattleIfOver()
	{
		if (_battleEnded)
			return true;

		bool teamDefeated = Team.Count == 0 || Team.All(member => member.Dead);
		bool enemiesDefeated = Enemies.Count == 0 || Enemies.All(enemy => enemy.Dead);

		if (!teamDefeated && !enemiesDefeated)
			return false;

		_battleEnded = true;

		

		EmitSignal(SignalName.BattleEnded, teamDefeated);
		return true;
	}
	

	private List<Combatant> ResolveTargets(Combatant attacker) {
	   var picked = attacker.Decision.Targets ?? new List<Combatant>();
	   var opponents = (attacker.Data.Enemy ? Team : Enemies).Where(o => !o.Dead).ToList();

	   var chosen = picked
		  .Where(t => t != null && opponents.Contains(t))
		  .ToList();

	   if (chosen.Count == 0 && opponents.Count > 0)
		  chosen.Add(opponents[0]); 

	   return chosen;
	}
	
	private void EndRound() {
		
		foreach (var dead in Enemies.Where(e => e.Dead).ToList()) {
		   Enemies.Remove(dead);
		   dead.QueueFree();
		}
		Queue = new TurnQueue(Team.Concat(Enemies).Where(c => !c.Dead).ToList());
	}

	public void RemoveDead() {
		foreach (var dead in Enemies.Where(e => e.Dead).ToList()) {
			Enemies.Remove(dead);
			dead.QueueFree();
		}
	}

	private bool BattleOver() {
	   return Team.All(c => c.Dead) || Enemies.All(c => c.Dead);
	}
	
	// Hits every target in the list. Returns true if at least one of them was defeated.
	private async Task BasicAttackAsync(Combatant attacker, List<Combatant> targets) {
		await attacker.PlayOneShotAsync("Attack");

		foreach (var target in targets) {
			if (target == null || target.Dead)
				continue;

			CalculationResult result = DamageCalculator.basicAttack(
				attacker.Data.AttackDmg,
				target.Data.Defense
			);

			target.TakeDamage(result.Damage);
			Audio.PlayHit();
			foreach (var member in targets) {
				Debug.Print( "(" + attacker.Data.Name + ") attacks (" + member.Data.Name + ") with " + result.Damage + " attack points");
			}
			

			await target.PlayOneShotAsync("Hit");
		}
	}
	public void RegisterEnemies(IEnumerable<Combatant> newEnemies)
	{
		foreach (Combatant enemy in newEnemies)
		{
			if (enemy == null || Enemies.Contains(enemy))
				continue;

			Enemies.Add(enemy);
			enemy.SetAI(new AutoBattler(Team));
		}

		_battleEnded = false;
	}

	public List<Combatant> GetTeam() {
		return Team;
	}

	public List<Combatant> GetEnemies() {
		return Enemies;
	}

	private void MakeEnemyDecisions() {
		foreach (var member in Enemies) {
			member.GenerateDecision();
		}
	}

	private void GroupCombatants(List<Combatant> list) {
		foreach (var combatant in list) {
			if (combatant.Data.Enemy) {
				Enemies.Add(combatant);
			}
			else {
				Team.Add(combatant);
			}
		}
	}

	private void SetOpponents() {
		foreach (var member in Enemies) {
			member.SetAI(new AutoBattler(Team));
		}
	}
}
