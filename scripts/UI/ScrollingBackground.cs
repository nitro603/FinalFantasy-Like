using Godot;
using System;

public partial class ScrollingBackground : TextureRect {

	private const float SectionWidth = 320f;
	private const float ScrollDuration = 5f;
	private const int SectionCount = 6;
	private Vector2 _startPosition;

	public override void _Ready()
	{
		_startPosition = Position;
	}

	private int section;

	public void AdvanceOneSection() {
		if (section >= SectionCount - 1)
			return;

		section++;

		var target = _startPosition + new Vector2(SectionWidth * section, 0);
		var tween = CreateTween();
		tween.TweenProperty(this, "position", target, ScrollDuration)
			.SetTrans(Tween.TransitionType.Linear);
	}
}
