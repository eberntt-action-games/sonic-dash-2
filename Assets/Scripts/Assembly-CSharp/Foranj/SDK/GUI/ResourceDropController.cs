using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.GUI
{
	public class ResourceDropController : MonoBehaviour
	{
		public DropResource dropResourcePrefab;

		public DropText dropTextPrefab;

		public AnimationCurve trajectoryCurve;

		private List<DropResource> dropPool;

		private const byte MAX_DROP_COUNT = 50;

		private const byte DROP_SPEED = 25;

		private const float POSITION_DISPERSION = 50f;

		private const float ROTATION_DISPERSION = 720f;

		private const float DROP_ANIMATION_DURATION = 1.5f;

		public static ResourceDropController Instance { get; private set; }

		private void Awake()
		{
			if (Instance == null)
			{
				Instance = this;
				dropPool = new List<DropResource>();
				for (int i = 0; i < 50; i++)
				{
					AddNewToPool(false);
				}
			}
		}

		public void Drop(int itemId, int count, GameObject gameObject, IDropTarget dropTarget)
		{
		}

		private void AddNewToPool(bool setActive)
		{
			DropResource dropResource = Object.Instantiate(dropResourcePrefab);
			dropResource.gameObject.SetActive(setActive);
			dropResource.gameObject.transform.SetParent(base.transform, false);
			dropPool.Add(dropResource);
		}

		private DropResource GetDropFromPool()
		{
			for (int i = 0; i < dropPool.Count; i++)
			{
				if (!dropPool[i].gameObject.activeSelf)
				{
					dropPool[i].gameObject.SetActive(true);
					return dropPool[i];
				}
			}
			AddNewToPool(true);
			return dropPool[dropPool.Count - 1];
		}

		private void ShowDropText(int dropCount, GameObject go)
		{
			DropText dropText = DropText.Instantiate(dropTextPrefab);
			dropText.transform.SetParent((go.layer != 5) ? base.transform : go.transform.parent);
			dropText.Initialize(string.Format("+{0}", dropCount.ToString()), go);
		}

		private IEnumerator DelayedDrop(int dropCount, GameObject go, Vector3 endPosition, Sprite sprite, IDropTarget targetSlider)
		{
			Vector3 wordPosition = go.transform.position;
			bool isUIObject = go.layer == 5;
			float dropProgress = 0f;
			float duration = (float)dropCount / 25f;
			int lastDropCount = 0;
			while (dropProgress <= 1f)
			{
				dropProgress += Time.deltaTime / duration;
				int needToDropTotalAtCurrent = (int)Mathf.Lerp(0f, dropCount, dropProgress);
				for (int i = 0; i < needToDropTotalAtCurrent - lastDropCount; i++)
				{
					Vector3 startPosition = ((!isUIObject) ? Camera.main.WorldToScreenPoint(wordPosition) : wordPosition);
					DropResource dr = GetDropFromPool();
					dr.image.sprite = sprite;
					dr.image.SetNativeSize();
					StartCoroutine(DropAnimation(dr, startPosition, endPosition, targetSlider));
				}
				yield return new WaitForEndOfFrame();
				lastDropCount = needToDropTotalAtCurrent;
			}
		}

		private IEnumerator DropAnimation(DropResource drop, Vector3 startPos, Vector3 targetPos, IDropTarget dropTarget)
		{
			float progress = 0f;
			float dispersMult = Random.Range(-50f, 50f);
			float rotationDirection = Random.Range(-720f, 720f);
			while (progress <= 1f)
			{
				progress += Time.deltaTime / 1.5f;
				float dispersion = trajectoryCurve.Evaluate(progress) * dispersMult;
				drop.transform.position = Vector3.Lerp(startPos, targetPos, progress) + new Vector3(dispersion, dispersion, 0f);
				drop.transform.Rotate(Vector3.forward, Time.deltaTime * rotationDirection);
				yield return new WaitForEndOfFrame();
			}
			drop.gameObject.SetActive(false);
			Animator targetAnimator = dropTarget.GetAnimator();
			if (targetAnimator != null)
			{
				targetAnimator.SetTrigger(dropTarget.GetAnimatorDropTriggerName());
			}
		}
	}
}
