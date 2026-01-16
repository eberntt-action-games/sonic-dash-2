namespace Foranj.SDK.SocialPlatforms
{
	public interface IFriendHelpTarget
	{
		string GetID();

		void UpdateState();

		void StateChanged(FriendGift PathState);
	}
}
