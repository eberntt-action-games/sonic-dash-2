using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Foranj.SDK.Tutorial
{
	public abstract class TutorialAction : TutorialStage
	{
		private bool isBlocked;

		private GameObject UIBlockException;

		protected void UIBlock(GameObject _allowed = null)
		{
			UIBlockException = _allowed;
			if (!isBlocked)
			{
				GameCamera.OnClickUI += UIBlocker;
				isBlocked = true;
			}
		}

		protected void UIUnblock()
		{
			if (isBlocked)
			{
				GameCamera.OnClickUI -= UIBlocker;
				isBlocked = false;
			}
		}

		private void UIBlocker(List<RaycastResult> _raycastResults, PointerEventData _data)
		{
			if (UIBlockException == null)
			{
				_raycastResults.Clear();
				return;
			}
			for (int num = _raycastResults.Count - 1; num >= 0; num--)
			{
				if (_raycastResults[num].gameObject != UIBlockException)
				{
					_raycastResults.RemoveAt(num);
				}
			}
		}

		public override int GetCost()
		{
			return 0;
		}
	}
}
