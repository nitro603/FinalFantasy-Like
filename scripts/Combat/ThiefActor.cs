using System.Threading.Tasks;
using Godot;

public partial class ThiefActor : Node2D
{
	[Export] public Vector2 EntryPosition = new(-270, 78);
	[Export] public Vector2 MeetingPosition = new(40, 78);
	[Export] public Vector2 ExitPosition = new(0, 78);
	

	public void AppearForSection(int section)
	{
		Position = EntryPosition;
		Show();

		var tween = CreateTween();
		tween.TweenProperty(this, "position", MeetingPosition, 5f)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.Out);
	}

	public async Task RunAwayAsync()
	{
		var tween = CreateTween();
		tween.TweenProperty(this, "position", ExitPosition, 0.7f)
			.SetTrans(Tween.TransitionType.Sine)
			.SetEase(Tween.EaseType.In);

		await ToSignal(tween, Tween.SignalName.Finished);
		Hide();
	}
}
