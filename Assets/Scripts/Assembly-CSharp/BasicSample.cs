using UnityEngine;

public class BasicSample : MonoBehaviour
{
	private string _path;

	private void OnGUI()
	{
		GUI.matrix = Matrix4x4.TRS(s: new Vector3((float)Screen.width / 800f, (float)Screen.height / 600f, 1f), pos: Vector3.zero, q: Quaternion.identity);
		GUILayout.Space(20f);
		GUILayout.BeginHorizontal();
		GUILayout.Space(20f);
		GUILayout.BeginVertical();

		if (GUILayout.Button("Open File"))
		{
			WriteResult(EditorFileDialog.OpenFile("Open File", "", ""));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Open File Async"))
		{
			WriteResult(EditorFileDialog.OpenFile("Open File", "", ""));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Open File Multiple"))
		{
			WriteResult(Single(EditorFileDialog.OpenFile("Open File", "", "")));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Open File Extension"))
		{
			WriteResult(Single(EditorFileDialog.OpenFile("Open File", "", "txt")));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Open File Directory"))
		{
			WriteResult(Single(EditorFileDialog.OpenFile("Open File", Application.dataPath, "")));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Open File Filter"))
		{
			WriteResult(Single(EditorFileDialog.OpenFile("Open File", "", "")));
		}

		GUILayout.Space(15f);

		if (GUILayout.Button("Open Folder"))
		{
			WriteResult(Single(EditorFileDialog.OpenFolder("Select Folder", "")));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Open Folder Async"))
		{
			WriteResult(Single(EditorFileDialog.OpenFolder("Select Folder", "")));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Open Folder Directory"))
		{
			WriteResult(Single(EditorFileDialog.OpenFolder("Select Folder", Application.dataPath)));
		}

		GUILayout.Space(15f);

		if (GUILayout.Button("Save File"))
		{
			_path = EditorFileDialog.SaveFile("Save File", "", "", "");
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Save File Async"))
		{
			WriteResult(EditorFileDialog.SaveFile("Save File", "", "", ""));
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Save File Default Name"))
		{
			_path = EditorFileDialog.SaveFile("Save File", "", "MySaveFile", "");
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Save File Default Name Ext"))
		{
			_path = EditorFileDialog.SaveFile("Save File", "", "MySaveFile", "dat");
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Save File Directory"))
		{
			_path = EditorFileDialog.SaveFile("Save File", Application.dataPath, "", "");
		}
		GUILayout.Space(5f);

		if (GUILayout.Button("Save File Filter"))
		{
			_path = EditorFileDialog.SaveFile("Save File", "", "MySaveFile", "bin");
		}

		GUILayout.EndVertical();
		GUILayout.Space(20f);
		GUILayout.Label(_path);
		GUILayout.EndHorizontal();
	}

	private static string[] Single(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return new string[0];
		}
		return new string[1] { path };
	}

	public void WriteResult(string[] paths)
	{
		if (paths != null && paths.Length != 0)
		{
			_path = "";
			foreach (string text in paths)
			{
				_path = _path + text + "\n";
			}
		}
	}

	public void WriteResult(string path)
	{
		_path = path;
	}
}
