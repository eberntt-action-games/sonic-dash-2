using UnityEngine;

public class BallooonsController : MonoBehaviour, TentGenerator.ITentPart
{
	public BalloonController[] Balloons;

	public void PlayDestroy(TentGenerator _owner)
	{
		ObjectParticle objectParticle = base.gameObject.AddComponent<ObjectParticle>();
		objectParticle.Life = 3f;
		BalloonController[] balloons = Balloons;
		foreach (BalloonController balloonController in balloons)
		{
			balloonController.transform.SetParent(null, true);
			balloonController.PlayDestroy(_owner);
		}
	}
}
