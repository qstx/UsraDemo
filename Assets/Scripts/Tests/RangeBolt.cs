namespace Ursa.Demo.Tests;

public sealed class RangeBolt : Behaviour
{
	private RangeController? shooter;
	private bool spent;
	public Vector3 position;

	internal float WorldRadius => GetComponent<SphereColliderComponent>()!.Radius * Transform.LocalScale.X;

	internal void Launch(RangeController owner, Vector3 origin, Vector3 velocity)
	{
		shooter = owner;
		position = Transform.Position = origin;
		GetComponent<RigidbodyComponent>()!.LinearVelocity = velocity;
		GameObject.Destroy(2);
	}

	public override void LateUpdate() => position = Transform.Position;

	public override void OnCollisionEnter(Collision collision)
	{
		if (spent) return;
		spent = true;
		if (shooter != null && collision.GameObject == shooter.target) shooter.Hit();
		GameObject.Destroy();
	}
}
