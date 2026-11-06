using System;
using System.Collections.Generic;
using Ursa.SceneManagement;

namespace Ursa.Demo.Tests;

public sealed class OnGUITest : Behaviour
{
	public Texture? image;
	public int clicks;
	public int edits;
	public bool toggle;
	public float slider = 0.35f;
	public string text = "中文 / Unicode 😀";
	public string otherText = "独立焦点";
	public int updates;
	public int simulatedW;
	public int consumedW;
	public int customCaptures;
	public int unconsumedClicks;
	public int layouts;
	public int repaints;
	public int guiEvents;
	public int dynamicActions;
	public int clippedClicks;
	public int visits;
	public string activeScenePath = string.Empty;
	public static int Visits;
	private readonly Queue<string> events = new();
	private readonly List<int> items = new() { 1, 2 };
	private int nextItem = 3;
	private int page;
	private string customText = "拖出区域再释放，捕获仍属于此控件";

	public static void ResetSharedState() => Visits = 0;
	public override void Awake() { visits = ++Visits; activeScenePath = SceneManager.GetActiveScene().Path; }
	public override void Update() { updates++; if (Input.GetKeyDown(KeyCode.W)) simulatedW++; }

	public override void OnGUI()
	{
		Event e = Event.Current;
		guiEvents++;
		if (e.Type == EventType.Layout) layouts++;
		else if (e.Type == EventType.Repaint) repaints++;
		else
		{
			if (events.Count == 8) events.Dequeue();
			events.Enqueue($"{guiEvents}: {e.Type} / {e.KeyCode} {e.Text} {e.CommandName}");
		}
		float width = Math.Max(200, Math.Min(980, GUI.ViewportSize.X - 32));
		GUI.Label(new Rect(16, 76, width, 28), "OnGUI：真实输入观察页（不自动宣告通过）");
		GUI.Label(new Rect(16, 106, width, 24), $"模拟帧 {Time.FrameCount} / Update {updates} / GUI {guiEvents} / Layout {layouts} / Repaint {repaints}");
		GUI.Label(new Rect(16, 132, width, 24), $"动作 {clicks} / 编辑 {edits} / 动态变更 {dynamicActions} / 本次运行进入次数 {Visits}");
		if (GUI.Button(new Rect(16, 166, 144, 30), "基础控件")) { page = 0; GUIUtility.ExitGUI(); }
		if (GUI.Button(new Rect(172, 166, 144, 30), "捕获与身份")) { page = 1; GUIUtility.ExitGUI(); }
		if (GUI.Button(new Rect(328, 166, 144, 30), "文本与裁剪")) { page = 2; GUIUtility.ExitGUI(); }
		GUI.Changed = false;
		if (page == 0) Basic(width);
		else if (page == 1) Capture(width, e);
		else TextAndClipping(width);
		if (GUI.Changed) edits++;
		float logY = Math.Max(430, GUI.ViewportSize.Y - 204);
		GUI.Label(new Rect(16, logY, width, 24), "最近 8 个输入事件；Pause 中应继续变化，Update 应冻结：");
		string[] snapshots = events.ToArray();
		// Keep the same passive control structure in Layout and its input event.
		for (int row = 0; row < 8; row++)
			GUI.Label(new Rect(16, logY + 26 + row * 20, width, 20), row < snapshots.Length ? snapshots[row] : string.Empty);
	}

	private void Basic(float width)
	{
		if (GUI.Button(new Rect(16, 214, 160, 32), "单击计数 +1")) clicks++;
		toggle = GUI.Toggle(new Rect(192, 214, 180, 32), toggle, "独立 Toggle");
		slider = GUI.HorizontalSlider(new Rect(16, 262, Math.Min(360, width), 28), slider, 0, 1);
		GUI.Label(new Rect(392, 262, 200, 28), $"Slider {slider:F3}");
		text = GUI.TextField(new Rect(16, 310, Math.Min(420, width), 32), text);
		if (image != null) GUI.DrawTexture(new Rect(460, 310, 80, 64), image);
		GUI.Label(new Rect(16, 358, width, 24), "按钮在释放时计一次；拖到外面释放不计。Tab 可切换焦点。");
	}

	private void Capture(float width, Event e)
	{
		Rect area = new(16, 214, Math.Min(420, width), 48);
		int id = GUIUtility.GetControlId(710, FocusType.Passive, area);
		EventType type = e.GetTypeForControl(id);
		if (type == EventType.MouseDown && e.Button == 0 && area.Contains(e.MousePosition))
		{
			GUIUtility.HotControl = id; customCaptures++; customText = "已捕获：请拖到区域外释放"; e.Use();
		}
		else if (GUIUtility.HotControl == id && type == EventType.MouseDrag) e.Use();
		else if (GUIUtility.HotControl == id && type == EventType.MouseUp && e.Button == 0)
		{
			GUIUtility.HotControl = 0; customText = "已在区域内或外释放"; e.Use();
		}
		if (e.Type == EventType.KeyDown && e.KeyCode == KeyCode.W) { consumedW++; e.Use(); }
		if (GUI.Button(area, "此下游重叠按钮不应增加次数")) unconsumedClicks++;
		GUI.Label(new Rect(16, 270, width, 24), $"{customText}；捕获 {customCaptures} / 下游 {unconsumedClicks}");
		GUI.Label(new Rect(16, 298, width, 24), $"此页 W 被 Use：GUI {consumedW} / 模拟 {simulatedW}；基础页 W 为未消费对照。");
		if (GUI.Button(new Rect(16, 334, 180, 30), "添加动态项并 ExitGUI"))
		{
			if (items.Count < 4) items.Add(nextItem++); dynamicActions++; GUIUtility.ExitGUI();
		}
		for (int i = 0; i < items.Count; i++)
		{
			GUI.PushId(items[i]);
			if (GUI.Button(new Rect(212 + i * 120, 334, 112, 30), $"移除 #{items[i]}"))
			{
				items.RemoveAt(i); dynamicActions++; GUIUtility.ExitGUI();
			}
			GUI.PopId();
		}
	}

	private void TextAndClipping(float width)
	{
		text = GUI.TextField(new Rect(16, 214, Math.Min(420, width), 32), text);
		otherText = GUI.TextField(new Rect(16, 258, Math.Min(420, width), 32), otherText);
		GUI.Label(new Rect(16, 298, width, 24), "Tab / Shift+Tab 切焦点；Shift+方向选择；Ctrl+A/C/X/V。两个字段独立。");
		GUI.BeginGroup(new Rect(16, 338, Math.Min(420, width), 60));
		GUI.BeginGroup(new Rect(20, 4, 180, 48));
		if (GUI.Button(new Rect(120, 0, 180, 36), "右侧被裁剪")) clippedClicks++;
		GUI.EndGroup(); GUI.EndGroup();
		GUI.Label(new Rect(460, 338, 300, 48), $"裁剪内可点、外不可点：{clippedClicks}");
	}
}
