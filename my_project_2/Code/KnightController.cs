using Sandbox;

public sealed class KnightController : Component
{
	[RequireComponent] SkinnedModelRenderer model { get; set; }
	protected override void OnUpdate()
	{
		model.Set( "isRunning", Input.Down( "Forward" ) );
	}
}
