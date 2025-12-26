using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace yutokun
{
	public class ExampleSheetLoader : MonoBehaviour
	{
		[SerializeField]
		private Text result;

		[SerializeField]
		private TextAsset[] examples;

		private int index = -1;

		private void Start()
		{
			ShowNextSheet();
		}

		private void Update()
		{
			if (UnityEngine.Input.GetKeyDown(KeyCode.Return))
			{
				ShowNextSheet();
			}
		}

		private void ShowNextSheet()
		{
			index = (int)Mathf.Repeat(index + 1, examples.Length);
			string text = Stylize(CSVParser.LoadFromString(examples[index].text));
			UnityEngine.Debug.Log(text);
			result.text = text;
		}

		private static string Stylize(List<List<string>> sheet)
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (List<string> item in sheet)
			{
				stringBuilder.Append("| ");
				foreach (string item2 in item)
				{
					stringBuilder.Append(item2);
					stringBuilder.Append(" | ");
				}
				stringBuilder.AppendLine();
			}
			return stringBuilder.ToString();
		}
	}
}
