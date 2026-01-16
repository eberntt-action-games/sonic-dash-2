using UnityEngine;

public class BillboardRealtime : MonoBehaviour
{
	public bool NullifyZ = true;

	private void Update()
	{
		Transform objectTransform = base.transform;
		Camera main = Camera.main;
		bool nullifyZ = NullifyZ;
		Billboard.ApplyBillboardRotation(objectTransform, main, false, false, nullifyZ);
	}
}
