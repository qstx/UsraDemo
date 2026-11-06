using System;
using Ursa.SceneManagement;

namespace Ursa.Demo.Tests;

public sealed class TestMenu : Behaviour
{
	public TestCatalog? catalog;
	public string activeScenePath = string.Empty;
	private string error = string.Empty;
	private bool valid;
	private int page;

	public override void Awake()
	{
		activeScenePath = SceneManager.GetActiveScene().Path;
		try { (catalog ?? throw new InvalidOperationException("未配置测试目录。")).Validate(); valid = true; }
		catch (Exception failure) { error = failure.Message; }
	}

	public override void OnGUI()
	{
		Vector2 size = GUI.ViewportSize;
		float width = Math.Max(160, Math.Min(760, size.X - 32));
		GUI.Label(new Rect(16, 16, width, 32), "Ursa 功能测试");
		GUI.Label(new Rect(16, 52, width, 28), "选择独立测试场景。操作结果由场景显示，请按说明检查。");
		if (catalog == null || !valid)
		{
			GUI.Label(new Rect(16, 90, width, 50), error);
			return;
		}
		int perPage = Math.Max(1, (int)((size.Y - 180) / 96));
		int pages = Math.Max(1, (catalog.Count + perPage - 1) / perPage);
		page = Math.Min(page, pages - 1);
		for (int i = page * perPage; i < Math.Min(catalog.Count, (page + 1) * perPage); i++)
		{
			GUI.PushId(i);
			float y = 100 + (i - page * perPage) * 96;
			if (!SceneManager.IsLoading && GUI.Button(new Rect(16, y, width, 36), catalog.titles[i]))
			{
				try { SceneManager.LoadScene(catalog.scenes[i]); error = string.Empty; }
				catch (InvalidOperationException failure) { error = failure.Message; GUIUtility.ExitGUI(); }
				GUIUtility.ExitGUI();
			}
			GUI.Label(new Rect(16, y + 42, width, 40), catalog.descriptions[i]);
			GUI.PopId();
		}
		if (pages > 1)
		{
			if (GUI.Button(new Rect(16, size.Y - 64, 120, 30), "上一页")) { page = (page + pages - 1) % pages; GUIUtility.ExitGUI(); }
			if (GUI.Button(new Rect(148, size.Y - 64, 120, 30), "下一页")) { page = (page + 1) % pages; GUIUtility.ExitGUI(); }
		}
		GUI.Label(new Rect(16, size.Y - 30, width, 24), SceneManager.IsLoading ? "正在加载…" : error.Length != 0 ? error : SceneManager.LastLoadError);
	}
}
