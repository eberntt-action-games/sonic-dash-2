using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class UnitPathMono : MonoBehaviour
{
	public UnitPath Path = new UnitPath();

	public List<UnitPathPosition> DefaultPositions = new List<UnitPathPosition>();

	private void OnDrawGizmosSelected()
	{
		Path.DrawGizmos();
	}
}
