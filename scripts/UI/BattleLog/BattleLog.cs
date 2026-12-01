using Godot;

public partial class BattleLog : RichTextLabel
{
	[Export] public BattleManager BattleManager;

	public override void _Ready()
	{
		BattleManager.BattleLogEntry += OnBattleLogEntry;
		BattleManager.BattleStarted += OnBattleStarted;
		Clear();
	}

	private void OnBattleStarted()
	{
		Clear();
	}

	private void OnBattleLogEntry(string message)
	{
		AppendText(message + "\n");
		ScrollToLine(GetLineCount() - 1);
	}
}
