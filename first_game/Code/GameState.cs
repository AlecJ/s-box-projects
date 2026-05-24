using Sandbox;

public sealed class GameState : Component
{

	private int Score {get; set;}

	public void AddScore(int amount)
	{
		Score += amount;
	}
	
	protected override void OnUpdate()
	{
		Gizmo.Draw.ScreenText(
			$"Score: {Score}",
			new Vector2(10, 10)
		);
	}
}
