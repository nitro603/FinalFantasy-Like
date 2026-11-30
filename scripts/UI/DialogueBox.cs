using System;
using Godot;

public partial class DialogueBox : Control
{
	[Export] public Label TextLabel;
	[Export] public Button ContinueButton;

	public event Action Finished;

	private string[] _lines = Array.Empty<string>();
	private int _lineIndex;

	public override void _Ready()
	{
		ContinueButton.Pressed += ShowNextLine;
		Hide();
	}

	public void PlayLines(string[] lines)
	{
		_lines = lines;
		_lineIndex = 0;

		if (_lines.Length == 0)
		{
			Finished?.Invoke();
			return;
		}

		Show();
		ShowNextLine();
	}

	private void ShowNextLine()
	{
		if (_lineIndex >= _lines.Length)
		{
			Hide();
			Finished?.Invoke();
			return;
		}

		TextLabel.Text = _lines[_lineIndex];
		_lineIndex++;
	}
}
