using System.Collections;
using System.Collections.Generic;
using Foranj.SDK;
using Foranj.SDK.Plugins;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Preloader : MonoBehaviour
{
	public string RoomName;

	public Text LoadingText;

	public UIOrderRewardProgress Progressbar;

	public RectTransform LoadingIcon;

	public RectTransform Background;

	public CanvasGroup AlphaCanvas;

	[Tooltip("Время обновления текста, сек.")]
	public float deltaTime = 8f;

	public StringLocale[] LoadingMessages;

	public StringLocale DefaultLoadMessage;

	public Object[] AssetsToUnLoad;

	private AsyncOperation loader;

	private float time;

	private Coroutine LoadCoroutine;

	private Coroutine SubLoadCoroutine;

	private bool finalizeLoad;

	private bool isFirstLoad = true;

	private void Awake()
	{
		Statistics.PreloaderPhase(10);
		Player.OnBeforeLoad += PlayerOnOnBeforeLoad;
		Player.OnAfterLoaded += PlayerOnOnAfterLoaded;
		Object.DontDestroyOnLoad(base.gameObject);
		LoadCoroutine = StartCoroutine(UpdateAnim());
		SubLoadCoroutine = StartCoroutine(CheckErrors());
	}

	private void PlayerOnOnAfterLoaded(Player _player, bool _b)
	{
		isFirstLoad = false;
		finalizeLoad = true;
		time = 0f;
	}

	private void PlayerOnOnBeforeLoad(Player _player, bool _b)
	{
		finalizeLoad = false;
		base.gameObject.SetActive(true);
		Progressbar.SetProgress(0f);
		if (!isFirstLoad)
		{
			if (LoadCoroutine != null)
			{
				StopCoroutine(LoadCoroutine);
			}
			if (SubLoadCoroutine != null)
			{
				StopCoroutine(SubLoadCoroutine);
			}
			LoadCoroutine = StartCoroutine(UpdateAnim());
			SubLoadCoroutine = StartCoroutine(CheckErrors());
		}
	}

	private void OnDestroy()
	{
		Player.OnBeforeLoad -= PlayerOnOnBeforeLoad;
		Player.OnAfterLoaded -= PlayerOnOnAfterLoaded;
		if (AssetsToUnLoad != null)
		{
			Object[] assetsToUnLoad = AssetsToUnLoad;
			foreach (Object assetToUnload in assetsToUnLoad)
			{
				Resources.UnloadAsset(assetToUnload);
			}
		}
		Statistics.PreloaderPhase(40);
	}

	private void Start()
	{
		loader = SceneManager.LoadSceneAsync(RoomName, LoadSceneMode.Single);
		loader.priority = 10;
		Statistics.PreloaderPhase(20);
	}

	private IEnumerator CheckErrors()
	{
		yield return LoadCoroutine;
		PlayerOnOnAfterLoaded(null, true);
		SubLoadCoroutine = null;
	}

	private IEnumerator UpdateAnim()
	{
		float updateTime = Time.realtimeSinceStartup - 1f;
		AlphaCanvas.alpha = 1f;
		List<StringLocale> messages = new List<StringLocale>(LoadingMessages);
		while (!finalizeLoad)
		{
			if (Time.realtimeSinceStartup >= updateTime)
			{
				string text = messages.GetRandom(DefaultLoadMessage);
				messages.Remove(text);
				LoadingText.text = text;
				updateTime = Time.realtimeSinceStartup + deltaTime;
			}
			time += Time.deltaTime;
			if (LoadingIcon != null)
			{
				LoadingIcon.localScale = Vector3.one * (1f + Mathf.Sin(time) * 0.04f);
			}
			if (loader != null)
			{
				Progressbar.SetProgress(loader.progress);
				Statistics.PreloaderPhase(30, (int)(loader.progress * 10f));
				if (loader.isDone)
				{
					loader = null;
				}
			}
			else
			{
				Progressbar.SetProgress(1f);
			}
			yield return null;
		}
		yield return null;
		while (AlphaCanvas.alpha > 0f)
		{
			yield return null;
			AlphaCanvas.alpha = Mathf.Max(0f, AlphaCanvas.alpha - Time.deltaTime);
		}
		Background.gameObject.SetActive(false);
		LoadCoroutine = null;
		SubLoadCoroutine = null;
		Object.Destroy(base.gameObject);
	}
}
