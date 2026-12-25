using System;
using System.Collections;
using Ursa.SceneManagement;

namespace Ursa.Demo.Tests;

public sealed class RangeController : Behaviour
{
	public CameraComponent? followCamera;
	public GameObject? target;
	public AssetReference boltPrefab;
	public int health = 100;
	public int shots;
	public int hits;
	public bool coolingDown;
	public bool paused;
	public string activeScenePath = string.Empty;
	public bool grounded;
	public bool sliding;
	public Vector3 position;
	public Vector3 cameraPosition;
	public float heading;

	private const float MoveSpeed = 5;
	private bool fireRequested;
	private bool pauseRequested;
	private CharacterControllerComponent controller = null!;
	private float verticalSpeed;
	private float pitch = 16;

	public override void Awake()
	{
		activeScenePath = SceneManager.GetActiveScene().Path;
		controller = GetComponent<CharacterControllerComponent>() ??
			throw new InvalidOperationException("靶场角色缺少 CharacterController。");
		if (followCamera == null || target == null || string.IsNullOrEmpty(boltPrefab.Guid))
			throw new InvalidOperationException("靶场缺少镜头、标靶或投射物引用。");
	}

	public override void FixedUpdate()
	{
		var input = Input.Current;
		float dt = Time.FixedDeltaTime;
		Vector3 axes = new(input.GetAxisRaw(InputAxis.Horizontal), 0, -input.GetAxisRaw(InputAxis.Vertical));
		Vector3 planar = Transform.Rotation * axes.Normalized;
		verticalSpeed = controller.IsGrounded ? -1 : verticalSpeed - 18 * dt;
		var flags = controller.Move((planar * MoveSpeed + Vector3.Up * verticalSpeed) * dt);
		if ((flags & CollisionFlags.Above) != 0) verticalSpeed = 0;
		grounded = controller.IsGrounded;
		sliding = (flags & CollisionFlags.Sides) != 0;
	}

	public override void Update()
	{
		var input = Input.Current;
		bool fire = fireRequested;
		bool toggle = pauseRequested;
		fireRequested = pauseRequested = false;
		if (toggle || input.GetKeyDown(KeyCode.P))
		{
			TogglePause();
			return;
		}
		if (paused) return;
		if (input.GetMouseButton(MouseButton.Right) && !input.GetMouseButtonDown(MouseButton.Right))
		{
			heading += input.MouseDelta.X * 0.2f;
			pitch = Math.Clamp(pitch - input.MouseDelta.Y * 0.2f, 5, 55);
		}
		heading += ((input.GetKey(KeyCode.Right) ? 1 : 0) - (input.GetKey(KeyCode.Left) ? 1 : 0)) * 120 * Time.DeltaTime;
		Transform.Rotation = Quaternion.AngleAxis(-heading, Vector3.Up);
		if (fire || input.GetKeyDown(KeyCode.Space) || input.GetMouseButtonDown(MouseButton.Left)) Fire();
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

	internal void Hit()
	{
		if (health <= 0) return;
		health -= 25;
		++hits;
	}

	private void Fire()
	{
		if (paused || coolingDown || health == 0 || SceneManager.IsLoading) return;
		Vector3 origin = Transform.Position + Vector3.Up * 1.25f;
		Vector3 forward = -Transform.Forward;
		var bolt = GameObject.Instantiate(boltPrefab).GetComponent<RangeBolt>()!;
		// Move runs before the next physics step. Leave room for one full forward step.
		float radius = bolt.WorldRadius;
		float offset = controller.Settings.Radius + radius + MoveSpeed * Time.FixedDeltaTime + 0.03f;
		if (Physics.Raycast(origin, forward, offset + radius))
		{
			bolt.GameObject.Destroy();
			return;
		}
		bolt.Launch(this, origin + forward * offset, forward * 15);
		++shots;
		StartCoroutine(Cooldown());
	}

	private IEnumerator Cooldown()
	{
		coolingDown = true;
		yield return new WaitForSeconds(0.75f);
		coolingDown = false;
	}

	private void TogglePause()
	{
		paused = !paused;
		Time.TimeScale = paused ? 0 : 1;
	}

	public override void OnGUI()
	{
		var size = GUI.ViewportSize;
		if (GUI.Button(new Rect(size.X - 148, 12, 132, 32), paused ? "继续  P" : "暂停  P"))
			pauseRequested = true;
		if (GUI.Button(new Rect(size.X - 176, size.Y - 56, 160, 40),
			health == 0 ? "已完成" : paused ? "已暂停" : coolingDown ? "冷却中" : "发射  Space"))
			fireRequested = !paused && !coolingDown;
		GUI.Label(new Rect(16, 54, 400, 28), $"标靶生命  {health} / 100     命中  {hits}     发射  {shots}");
		GUI.Label(new Rect(16, size.Y - 52, size.X - 200, 32),
			$"WASD 移动    右键转向    左键射击    {(grounded ? "接地" : "空中")}    高度 {MathF.Max(0, position.Y):F2}");
		if (paused || health == 0)
			GUI.Label(new Rect(size.X * 0.5f - 107, 68, 260, 32), paused ? "已暂停    按 P 继续" : "训练完成    点击重置再来一轮");
	}
}
