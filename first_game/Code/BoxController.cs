using Sandbox;

public sealed class BoxController : Component
{

	[RequireComponent] Rigidbody rb {get; set;}

	[Property] public float ForceStrength {get; set;} = 150000f;
	[Property] public float MaxAngularSpeed {get; set;} = 3500f;
	[Property] public float AngularDamping {get; set;} = 80f;
	[Property] public float IdleAngularDamping {get; set;} = 6f;

	protected override void OnStart()
	{
		rb.AngularDamping = AngularDamping;
	}

	protected override void OnFixedUpdate()
	{
		var torqueDirection = GetTorqueDirection();
		if ( torqueDirection is null )
		{
			rb.AngularDamping = IdleAngularDamping;
			return;
		}

		rb.AngularDamping = AngularDamping;
		ClampAngularVelocity();

		var angularSpeedInMoveDirection = Vector3.Dot( rb.AngularVelocity, torqueDirection.Value );
		if ( angularSpeedInMoveDirection >= MaxAngularSpeed )
		{
			return;
		}

		rb.ApplyTorque( torqueDirection.Value * ForceStrength );
	}

	Vector3? GetTorqueDirection()
	{
		if ( Input.Down( "forward" ) )
		{
			return new Vector3( -1, 0, 0 );
		}

		if ( Input.Down( "left" ) )
		{
			return new Vector3( 0, -1, 0 );
		}

		if ( Input.Down( "right" ) )
		{
			return new Vector3( 0, 1, 0 );
		}

		if ( Input.Down( "backward" ) )
		{
			return new Vector3( 1, 0, 0 );
		}

		return null;
	}

	void ClampAngularVelocity()
	{
		var angularSpeed = rb.AngularVelocity.Length;
		if ( angularSpeed <= MaxAngularSpeed )
		{
			return;
		}

		rb.AngularVelocity = rb.AngularVelocity.Normal * MaxAngularSpeed;
	}
}
