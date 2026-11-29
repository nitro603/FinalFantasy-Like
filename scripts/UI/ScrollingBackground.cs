using Godot;
using System;

public partial class ScrollingBackground : TextureRect {

	private const float SectionWidth = 320f;

	private const float ScrollDuration = 5f;

	private const int SectionCount = 6;

	private int section;

	public void AdvanceOneSection() {
		if (section >= SectionCount - 1) {
			return;
		}

		section++;

		var tween = CreateTween();
		tween.TweenProperty(
				this, 
				"position", 
				new Vector2(-SectionWidth * section, Position.Y), 
				ScrollDuration)
			.SetTrans(Tween.TransitionType.Linear);
	}
}
