using System;
using Ursa.SceneManagement;

namespace Ursa.Demo.Tests;

public sealed class RangeController : Behaviour
{
	public CameraComponent? followCamera;
	public string activeScenePath = string.Empty;
	public bool grounded;
	public bool sliding;
	public Vector3 position;
	public Vector3 cameraPosition;
	public float heading;

	private CharacterControllerComponent controller = null!;
	private float verticalSpeed;
	private float pitch = 16;

	public override void Awake()
	{
		activeScenePath = SceneManager.GetActiveScene().Path;
		controller = GetComponent<CharacterControllerComponent>() ??
			throw new InvalidOperationException("靶场角色缺少 CharacterController。");
		if (followCamera == null) throw new InvalidOperationException("靶场未设置跟随相机。");
	}

	public override void FixedUpdate()
	{
		var input = Input.Current;
		float dt = Time.FixedDeltaTime;
		Vector3 axes = new(input.GetAxisRaw(InputAxis.Horizontal), 0, -input.GetAxisRaw(InputAxis.Vertical));
		Vector3 planar = Transform.Rotation * axes.Normalized;
		verticalSpeed = controller.IsGrounded ? -1 : verticalSpeed - 18 * dt;
		var flags = controller.Move((planar * 5 + Vector3.Up * verticalSpeed) * dt);
		if ((flags & CollisionFlags.Above) != 0) verticalSpeed = 0;
		grounded = controller.IsGrounded;
		sliding = (flags & CollisionFlags.Sides) != 0;
	}

	public override void Update()
	{
		var input = Input.Current;
		if (!input.IsFocused || Time.TimeScale == 0) return;
		if (input.GetMouseButton(MouseButton.Right) && !input.GetMouseButtonDown(MouseButton.Right))
		{
			heading += input.MouseDelta.X * 0.2f;
			pitch = Math.Clamp(pitch - input.MouseDelta.Y * 0.2f, 5, 55);
		}
		heading += ((input.GetKey(KeyCode.Right) ? 1 : 0) - (input.GetKey(KeyCode.Left) ? 1 : 0)) * 120 * Time.DeltaTime;
		Transform.Rotation = Quaternion.AngleAxis(-heading, Vector3.Up);
	}

	public override void LateUpdate()
	{
		position = Transform.Position;
		var focus = position + Vector3.Up * 1.53f;
		var back = Quaternion.AngleAxis(-pitch, Transform.Right) * Transform.Forward;
		float distance = Physics.Raycast(focus, back, out var hit, 5.6f) ? Math.Max(0.22f, hit.Distance - 0.18f) : 5.6f;
		var camera = followCamera!;
		camera.Transform.Position = focus + back * distance;
		camera.LookAt(focus);
		cameraPosition = camera.Transform.Position;
	}

	public override void OnGUI()
	{
		var size = GUI.ViewportSize;
		GUI.Label(new Rect(16, size.Y - 46, size.X - 32, 32),
			$"WASD 移动    右键拖动转向    左侧坡道    右侧滑墙    {(grounded ? "接地" : "空中")}    高度 {MathF.Max(0, position.Y):F2}");
	}
}
