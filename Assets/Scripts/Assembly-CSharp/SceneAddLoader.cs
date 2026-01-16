using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneAddLoader : MonoBehaviour
{
	public string SceneName = "main_additive";

	public float WaitTime = 1f;

	private IEnumerator Start()
	{
		yield return new WaitForSeconds(WaitTime);
		AsyncOperation loading = SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Additive);
		loading.priority = 0;
		loading.allowSceneActivation = true;
	}
}
