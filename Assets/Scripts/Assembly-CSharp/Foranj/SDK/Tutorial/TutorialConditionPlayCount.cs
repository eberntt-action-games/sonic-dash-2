namespace Foranj.SDK.Tutorial
{
	public class TutorialConditionPlayCount : TutorialCondition
	{
		public enum ConditionType
		{
			NotPlayed = 0,
			Played = 1,
			ExactValue = 2,
			MoreThan = 3,
			LessThan = 4
		}

		public new const string Name = "Conditions/TutorialPlayCount";

		public Tutorial Target;

		public ConditionType Type;

		public short Count;

		protected override void Begin()
		{
			if (!Tutorials.IsPlaying(Target) && CheckCondition(Tutorials.PlayCount(Target)))
			{
				Complete();
			}
			else
			{
				Tutorials.OnEnd += OnTutorial;
			}
		}

		protected override void End()
		{
			Tutorials.OnEnd -= OnTutorial;
		}

		private bool CheckCondition(int _playCount)
		{
			bool result = false;
			switch (Type)
			{
			case ConditionType.NotPlayed:
				result = _playCount == 0;
				break;
			case ConditionType.Played:
				result = _playCount > 0;
				break;
			case ConditionType.ExactValue:
				result = _playCount == Count;
				break;
			case ConditionType.MoreThan:
				result = _playCount > Count;
				break;
			case ConditionType.LessThan:
				result = _playCount < Count;
				break;
			}
			return result;
		}

		private void OnTutorial(Tutorial _tutorial, int _i)
		{
			if (_tutorial == Target && CheckCondition(_i))
			{
				Complete();
			}
		}
	}
}
