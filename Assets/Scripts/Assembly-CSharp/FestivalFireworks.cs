using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.GUI;
using UnityEngine;

public class FestivalFireworks : MonoBehaviour
{
	public static FestivalFireworks Instance;

	public Transform[] fireworkPrefab;

	public int fireworkCount;

	public float timeDelay = 0.2f;

	private List<GameObject> fireworks = new List<GameObject>();

	private Vector2 fireworkTransform = default(Vector2);

	private void Awake()
	{
		Instance = this;
	}

	public static void Play()
	{
		if (Instance == null)
		{
			Instance = GUIManager.Instance.GetComponentInChildren<FestivalFireworks>(true);
			if (Instance == null)
			{
				Debug.LogError("Fireworks is null");
				return;
			}
		}
		Instance.Open();
	}

	private bool TryOpen()
	{
		return Time.timeSinceLevelLoad >= 5f;
	}

	public void Open()
	{
		if (TryOpen())
		{
			base.gameObject.SetActive(true);
			StartCoroutine(FireworkShow());
		}
	}

	private void Close()
	{
		base.gameObject.SetActive(false);
	}

	private Vector2 NewFireworkTransform()
	{
		fireworkTransform.x = Random.Range(-450, 450);
		fireworkTransform.y = Random.Range(-250, 250);
		return fireworkTransform;
	}

	public IEnumerator FireworkShow()
	{
		AudioController.Play("firework");
		WaitForSeconds sec = new WaitForSeconds(0.2f);
		if (fireworks.Count < fireworkCount)
		{
			for (int i = 0; i < fireworkCount; i++)
			{
				Transform newItemObjectTransform = Object.Instantiate(fireworkPrefab[Random.Range(0, fireworkPrefab.Length)]);
				newItemObjectTransform.SetParent(base.transform);
				newItemObjectTransform.localScale = Vector3.one;
				newItemObjectTransform.localPosition = NewFireworkTransform();
				newItemObjectTransform.gameObject.SetActive(true);
				fireworks.Add(newItemObjectTransform.gameObject);
				yield return sec;
			}
		}
		else
		{
			foreach (GameObject firework in fireworks)
			{
				firework.transform.localPosition = NewFireworkTransform();
				firework.SetActive(true);
				yield return sec;
			}
		}
		yield return new WaitForSeconds(5f);
		foreach (GameObject firework2 in fireworks)
		{
			firework2.SetActive(false);
			yield return null;
		}
		Close();
	}
}
