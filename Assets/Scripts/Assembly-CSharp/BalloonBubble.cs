using System.Collections;
using UnityEngine;

public class BalloonBubble : Bubble
{
	public Sprite[] sprite = new Sprite[3];

	public SpriteRenderer image;

	private IEnumerator MoveUp()
	{
		Transform trans = base.transform;
		Vector3 curPos = Vector3.zero;
		while (true)
		{
			curPos.x = 0f;
			curPos.z = 0f;
			curPos.y += 3f * Time.deltaTime;
			trans.localPosition = curPos;
			yield return null;
		}
	}

	public void Reset()
	{
		image.sprite = sprite[Random.Range(0, 3)];
		StopCoroutine(MoveUp());
		StartCoroutine(MoveUp());
	}

	public void StopBaloon()
	{
		StopCoroutine(MoveUp());
		Object.Destroy(this);
	}
}
