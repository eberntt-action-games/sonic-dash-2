using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.Road;
using UnityEngine;
using UnityEngine.UI;

public class RoadHighlight : MonoBehaviour
{
	private delegate void EventHandler();

	public static RoadHighlight instance;

	[SerializeField]
	private Transform highlight;

	[SerializeField]
	private Image sprite;

	[SerializeField]
	private TweenAlpha alphaTweener;

	private RoadPoint currentPoint;

	private void Awake()
	{
		instance = this;
	}

	private void OnDestroy()
	{
		instance = null;
	}

	private void Start()
	{
		alphaTweener.duration = 0.2f;
	}

	public void HighlightEnableRoad(RoadPoint goalPoint)
	{
		if ((currentPoint == null || currentPoint.Point != goalPoint.Point) && goalPoint.Road.EditMode && goalPoint.IsAvailible())
		{
			ShowHighlight(new Vector3(goalPoint.PointToWorld.x, 0f, goalPoint.PointToWorld.y), new Vector2(goalPoint.Road.CellWidth, goalPoint.Road.CellHeight));
			currentPoint = goalPoint;
		}
	}

	public void HighlightLine(RoadPoint[] roadPoints)
	{
		if (roadPoints.Length == 0)
		{
			return;
		}
		RoadPoint roadPoint = roadPoints.First();
		RoadBase road = roadPoint.Road;
		Vector2 size = ((!road.HavePoint(roadPoint.Point + Vector2.left * road.CellWidth) && !road.HavePoint(roadPoint.Point + Vector2.right * road.CellWidth)) ? new Vector2(road.CellWidth, road.CellHeight * (float)roadPoints.Length) : new Vector2(road.CellWidth * (float)roadPoints.Length, road.CellHeight));
		float num = float.MaxValue;
		float num2 = float.MaxValue;
		foreach (RoadPoint roadPoint2 in roadPoints)
		{
			if (roadPoint2.PointToWorld.x < num)
			{
				num = roadPoint2.PointToWorld.x;
			}
			if (roadPoint2.PointToWorld.y < num2)
			{
				num2 = roadPoint2.PointToWorld.y;
			}
		}
		Vector3 position = new Vector3(num + (size.x - road.CellWidth) / 2f, 0f, num2 + (size.y - road.CellHeight) / 2f);
		ShowHighlight(position, size);
	}

	public void HideDeleteButton()
	{
		if (Path.Instance != null)
		{
			Path.Instance.DeleteButton.gameObject.SetActive(false);
		}
	}

	private void ShowHighlight(Vector3 position, Vector2 size)
	{
		StartCoroutine(ShowRoutine(delegate
		{
			sprite.gameObject.SetActive(true);
			alphaTweener.onFinished = null;
			alphaTweener.PlayForward();
			sprite.rectTransform.sizeDelta = new Vector2(200f * size.x, 200f * size.y);
			highlight.position = new Vector3(position.x, position.y, position.z) + new Vector3(0.1f, 0.1f, 0.1f);
		}));
	}

	private IEnumerator ShowRoutine(EventHandler onShow)
	{
		if (sprite.gameObject.activeSelf)
		{
			Hide();
		}
		while (sprite.gameObject.activeSelf)
		{
			yield return null;
		}
		onShow();
	}

	public void Hide()
	{
		alphaTweener.onFinished = new List<EventDelegate>
		{
			new EventDelegate(delegate
			{
				sprite.gameObject.SetActive(false);
			})
		};
		alphaTweener.PlayReverse();
	}
}
