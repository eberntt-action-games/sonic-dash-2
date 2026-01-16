using System.Collections;
using Foranj.SDK;
using Foranj.SDK.Entities;
using UnityEngine;
using UnityEngine.UI;

public class ShopHint : MonoBehaviour
{
	[SerializeField]
	private GUIList descriptionItems;

	[SerializeField]
	private Image hintIcon;

	[SerializeField]
	private Text hintName;

	[SerializeField]
	private Text hintText;

	[SerializeField]
	private Animator animator;

	public void Init(EntityData entity)
	{
		descriptionItems.Clear();
		hintName.text = entity.name.Localize();
		hintIcon.sprite = entity.icon;
		hintText.enabled = false;
		EntityCategory category = entity.Category;
		if (category == EntityCategory.Factory || category == EntityCategory.Farm || category == EntityCategory.Yard)
		{
			int num = 0;
			ComponentJobQueueSettings componentJobQueueSettings = null;
			if (entity.Category == EntityCategory.Yard)
			{
				EntityData value = FilterValues.GetValue<EntityData>(entity, "animal");
				componentJobQueueSettings = value.GetSettings<ComponentJobQueueSettings>();
			}
			else
			{
				componentJobQueueSettings = entity.GetSettings<ComponentJobQueueSettings>();
			}
			hintText.text = "produce".Localize();
			hintText.enabled = true;
			if (componentJobQueueSettings.RecipeList != null && componentJobQueueSettings.RecipeList.Count > 0)
			{
				foreach (ItemCraftData recipe in componentJobQueueSettings.RecipeList)
				{
					HintItemPrefab hintItemPrefab = (HintItemPrefab)descriptionItems.getElement(num++);
					hintItemPrefab.Init(recipe.Item.Data.icon);
				}
			}
		}
		base.gameObject.SetActive(true);
	}

	public void Hide()
	{
		if (base.gameObject.activeSelf)
		{
			StopAllCoroutines();
			StartCoroutine(PlayAppearence());
		}
	}

	private IEnumerator PlayAppearence()
	{
		animator.CrossFade("Hide", 0f);
		yield return new WaitForSeconds(0.5f);
		base.gameObject.SetActive(false);
	}
}
