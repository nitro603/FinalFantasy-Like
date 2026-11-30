using System.Threading.Tasks;
using Godot;

public partial class ChaseSequence : Node
{
	[Export] public BattleManager BattleManager;
	[Export] public ScrollingBackground Scroll;
	[Export] public ThiefActor Thief;
	[Export] public DialogueBox Dialogue;

	private bool _sequenceRunning;

	public override void _Ready()
	{
		BattleManager.BattleEnded += OnBattleEnded;
		Scroll.SectionAdvanceStarted += Thief.AppearForSection;
		Scroll.SectionAdvanced += OnSectionAdvanced;
		Dialogue.Finished += OnDialogueFinished;
	}

	private void OnBattleEnded(bool teamDefeated)
	{
		if (teamDefeated || _sequenceRunning || !Scroll.CanAdvance)
			return;

		_sequenceRunning = true;
		Scroll.AdvanceOneSection();
	}

	private void OnSectionAdvanced(int section)
	{
		Dialogue.PlayLines(GetLinesForSection(section));
	}

	private async void OnDialogueFinished()
	{
		await Thief.RunAwayAsync();
		_sequenceRunning = false;

		// Enemy spawning / next encounter can be added here later.
	}

	private static string[] GetLinesForSection(int section)
	{
		return section switch
		{
			1 => new[] { "Reina: Stop! You stole that from us!", "Thief: Then you’d better catch me!" },
			2 => new[] { "Pedrolino: You’re not getting away!", "Thief: You said that last time!" },
			3 => new[] { "Whiskers: Drop it, Monkey!", "Thief: Make me, Furball!" },
			4 => new[] { "Reina: We’re done playing games.", "Thief: Good. I was getting bored." },
			5 => new[] { "Pedrolino: No more running!", "Thief: You finally caught up..." },
			_ => new[] { "Reina: There you are!", "Thief: You again?" }
		};
	}
}
