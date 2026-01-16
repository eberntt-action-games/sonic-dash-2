using System.Collections;
using UnityEngine;

public class BalloonController : MonoBehaviour, TentGenerator.ITentPart
{
	public LineRenderer Rnd;

	public Joint MainJoint;

	public void PlayDestroy(TentGenerator _owner)
	{
		Object.Destroy(MainJoint);
		StartCoroutine(DestroyRoutine(_owner));
	}

	private IEnumerator DestroyRoutine(TentGenerator _owner)
	{
		float time = 0f;
		ObjectParticle p = base.gameObject.AddComponent<ObjectParticle>();
		p.Life = Random.Range(3.5f, 6f);
		Rigidbody body = GetComponent<Rigidbody>();
		body.AddExplosionForce(1f, _owner.transform.position, _owner.Size.magnitude * 3f, 2f, ForceMode.Impulse);
		float defMultiplier = Rnd.widthMultiplier;
		while (time < 3f)
		{
			Rnd.widthMultiplier = defMultiplier * Mathf.Max(0f, 1f - time / 5f);
			time += Time.deltaTime;
			yield return null;
		}
		Rnd.widthMultiplier = 0f;
	}

	private void Reset()
	{
		Rnd = GetComponentInChildren<LineRenderer>();
		MainJoint = GetComponent<Joint>();
	}
}
