using System;
using System.Collections.Generic;

namespace Ursa.Demo.Tests;

[CreateAssetMenu(MenuName = "Tests/测试目录")]
public sealed class TestCatalog : ScriptableObject
{
	public AssetReference menuScene;
	public string[] ids = Array.Empty<string>();
	public string[] titles = Array.Empty<string>();
	public string[] descriptions = Array.Empty<string>();
	public AssetReference[] scenes = Array.Empty<AssetReference>();
	public int Count => ids.Length;

	public void Validate(IReadOnlyList<AssetReference>? publishedScenes = null)
	{
		if (titles.Length != Count || descriptions.Length != Count || scenes.Length != Count)
			throw new InvalidOperationException("测试目录各列长度不一致。");
		var uniqueIds = new HashSet<string>(StringComparer.Ordinal);
		var uniqueScenes = new HashSet<AssetReference>();
		RequireScene(menuScene);
		uniqueScenes.Add(menuScene);
		for (int i = 0; i < Count; i++)
		{
			if (string.IsNullOrWhiteSpace(ids[i]) || !uniqueIds.Add(ids[i]) || string.IsNullOrWhiteSpace(titles[i]))
				throw new InvalidOperationException("测试目录存在空标题、空 ID 或重复 ID。");
			RequireScene(scenes[i]);
			if (!uniqueScenes.Add(scenes[i])) throw new InvalidOperationException("测试目录重复登记 Scene。");
		}
		if (publishedScenes != null)
		{
			if (publishedScenes.Count != uniqueScenes.Count || publishedScenes.Count == 0 || !publishedScenes[0].Equals(menuScene))
				throw new InvalidOperationException("测试目录与发布场景集合或菜单索引不一致。");
			foreach (AssetReference scene in publishedScenes)
				if (!uniqueScenes.Contains(scene)) throw new InvalidOperationException("发布列表存在未登记 Scene。");
		}
	}

	private static void RequireScene(AssetReference reference)
	{
		if (!Guid.TryParse(reference.Guid, out _) || reference.LocalFileId != 0)
			throw new InvalidOperationException("测试目录需要有效的 Scene 主资源引用。");
	}
}
