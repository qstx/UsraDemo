using System;
using Ursa.SceneManagement;

namespace Ursa.Demo.Tests;

public sealed class TestNavigation : Behaviour
{
	public TestCatalog? catalog;
	private string error = string.Empty;

	public override void Awake() => catalog?.Validate();

	public static void Navigate(AssetReference target)
	{
		if (SceneManager.IsLoading) return;
		SceneManager.LoadScene(target);
		GUIUtility.ExitGUI();
	}

	public override void OnGUI()
	{
		float width = Math.Max(160, GUI.ViewportSize.X - 32);
		if (!SceneManager.IsLoading)
		{
			if (GUI.Button(new Rect(16, 12, Math.Min(156, width / 2), 32), "返回总菜单"))
			{
				if (catalog == null) error = "未配置测试目录。";
				else Request(catalog.menuScene, false);
			}
			if (GUI.Button(new Rect(184, 12, Math.Min(156, width / 2), 32), "重置本测试"))
				Request(SceneManager.GetActiveScene().AssetReference, true);
		}
		else GUI.Label(new Rect(16, 12, width, 32), "正在切换场景…");
		string message = error.Length == 0 ? SceneManager.LastLoadError : error;
		if (message.Length != 0) GUI.Label(new Rect(16, 48, width, 24), message);
	}

	private void Request(AssetReference target, bool reset)
	{
		try
		{
			SceneManager.LoadScene(target);
			if (reset && GameObject.GetComponent<OnGUITest>() != null) OnGUITest.ResetSharedState();
			error = string.Empty;
		}
		catch (InvalidOperationException failure) { error = failure.Message; return; }
		GUIUtility.ExitGUI();
	}
}
