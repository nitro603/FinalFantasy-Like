using Godot;

public partial class ScrollingBackground : TextureRect
{
	[Signal]
	public delegate void SectionAdvanceStartedEventHandler(int section);

	[Signal]
	public delegate void SectionAdvancedEventHandler(int section);

	private const float SectionWidth = 320f;
	private const float ScrollDuration = 5f;
	private const int SectionCount = 6;

	private Vector2 _startPosition;
	private int _section;
	private bool _isScrolling;

	public int CurrentSection => _section;
	public bool CanAdvance => !_isScrolling && _section < SectionCount - 1;

	public override void _Ready()
	{
		_startPosition = Position;
	}

	public void AdvanceOneSection()
	{
		if (!CanAdvance)
			return;

		_section++;
		_isScrolling = true;

		EmitSignal(SignalName.SectionAdvanceStarted, _section);

		var target = _startPosition + new Vector2(SectionWidth * _section, 0);
		var tween = CreateTween();
		tween.TweenProperty(this, "position", target, ScrollDuration)
			.SetTrans(Tween.TransitionType.Linear);

		tween.Finished += () =>
		{
			_isScrolling = false;
			EmitSignal(SignalName.SectionAdvanced, _section);
		};
	}
}
