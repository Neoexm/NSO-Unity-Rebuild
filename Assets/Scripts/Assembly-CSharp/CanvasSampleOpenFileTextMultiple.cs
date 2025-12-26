using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CanvasSampleOpenFileTextMultiple : MonoBehaviour, IPointerDownHandler, IEventSystemHandler
{
	public Text output;

	public void OnPointerDown(PointerEventData eventData)
	{
	}

	private void Start()
	{
		GetComponent<Button>().onClick.AddListener(OnClick);
	}

	private void OnClick()
	{
		string path = EditorFileDialog.OpenFile("Open File", "", "");
		if (!string.IsNullOrEmpty(path))
		{
			List<string> list = new List<string>(1);
			list.Add(new Uri(path).AbsoluteUri);
			StartCoroutine(OutputRoutine(list.ToArray()));
		}
	}

	private IEnumerator OutputRoutine(string[] urlArr)
	{
		string outputText = "";
		for (int i = 0; i < urlArr.Length; i++)
		{
			WWW loader = new WWW(urlArr[i]);
			yield return loader;
			outputText += loader.text;
		}
		output.text = outputText;
	}
}
