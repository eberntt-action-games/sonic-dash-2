using Foranj.SDK.Entities;
using Foranj.SDK.GUI;
using UnityEngine;

public class DropPanel : MonoBehaviour
{
	public GUIList DropItemsList;

	public void Init(ComponentJobQueueData jobData)
	{
		DropItemsList.Clear();
		if (!jobData.GotDrop())
		{
			return;
		}
		EntityDrop[] drop = jobData.GetDrop();
		int num = 0;
		EntityDrop[] array = drop;
		foreach (EntityDrop entityDrop in array)
		{
			((DropPanelItem)DropItemsList.getElement(num)).Init(entityDrop.ID, entityDrop.Count, delegate
			{
				if (jobData.Entity is EntityProducer)
				{
					(jobData.Entity as EntityProducer).TryCollect();
				}
				else
				{
					jobData.ClaimDropAll();
				}
				Init(jobData);
				GUIManager.Instance.GetWindow<UIFactory>().Close();
			});
			num++;
		}
	}
}
