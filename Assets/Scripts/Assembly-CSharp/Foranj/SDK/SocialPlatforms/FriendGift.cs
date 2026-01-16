using Foranj.SDK.Items;

namespace Foranj.SDK.SocialPlatforms
{
	public class FriendGift
	{
		public string Id { get; set; }

		public RequestState State { get; set; }

		public string Sender { get; set; }

		public long Date { get; set; }

		public Item[] Items { get; set; }
	}
}
