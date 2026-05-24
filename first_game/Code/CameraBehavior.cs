using Sandbox;

public sealed class CameraBehavior : Component
{
	[Property] GameObject Target {get; set;}
	[Property] Vector3 Offset {get; set;} = new Vector3(350, 0, 75);
	
	protected override void OnUpdate()
	{
		WorldPosition = Target.WorldPosition + Offset;
	}
}
