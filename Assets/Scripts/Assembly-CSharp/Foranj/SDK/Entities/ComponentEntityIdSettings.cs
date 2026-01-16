namespace Foranj.SDK.Entities
{
	public class ComponentEntityIdSettings : ComponentSettingsBase
	{
		public short START_ID = 10;

		public int maxId;

		public int GetNextId()
		{
			if (maxId < START_ID)
			{
				maxId = START_ID;
			}
			else
			{
				maxId++;
			}
			return maxId;
		}
	}
}
