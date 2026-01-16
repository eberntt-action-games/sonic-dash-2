using UnityEngine;

public class WaterConfig : MonoBehaviour
{
	public GameObject waterObj;

	public GameObject riversObj;

	public GameObject stoneObj;

	public GameObject lightObj;

	private void Start()
	{
		waterObj = GameObject.Find("Water");
		riversObj = GameObject.Find("Rivers");
		stoneObj = GameObject.Find("map_newRock4_1_kuskami3_2_export");
		lightObj = GameObject.Find("Directional light");
	}

	private void Update()
	{
	}

	public void CheckWater()
	{
		if (waterObj.activeSelf)
		{
			waterObj.SetActive(false);
		}
		else
		{
			waterObj.SetActive(true);
		}
	}

	public void CheckRivers()
	{
		if (riversObj.activeSelf)
		{
			riversObj.SetActive(false);
		}
		else
		{
			riversObj.SetActive(true);
		}
	}

	public void CheckStone()
	{
		if (stoneObj.activeSelf)
		{
			stoneObj.SetActive(false);
		}
		else
		{
			stoneObj.SetActive(true);
		}
	}

	public void CheckLight()
	{
		if (lightObj.activeSelf)
		{
			lightObj.SetActive(false);
		}
		else
		{
			lightObj.SetActive(true);
		}
	}
}
