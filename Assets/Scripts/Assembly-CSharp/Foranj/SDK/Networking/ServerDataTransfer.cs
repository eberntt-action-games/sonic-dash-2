using System;
using System.Collections;
using System.Collections.Generic;
using Foranj.SDK.SocialPlatforms;
using Foranj.SDK.Tools;
using UnityEngine;

namespace Foranj.SDK.Networking
{
	public class ServerDataTransfer
	{
		public static Dictionary<string, string> lastLoadedData;

		public static string lastUID = string.Empty;

		public static string profileURI = string.Empty;

		private static MonoBehaviour _coroutiner;

		private static MonoBehaviour Coroutiner
		{
			get
			{
				if (_coroutiner == null)
				{
					GameObject gameObject = new GameObject();
					_coroutiner = gameObject.AddComponent<MonoBase>();
					_coroutiner.name = "ServerDataTransfers";
				}
				return _coroutiner;
			}
		}

		public static bool isOnline
		{
			get
			{
				ConnectionTesterStatus connectionTesterStatus = Network.TestConnection(true);
				return connectionTesterStatus != ConnectionTesterStatus.Error;
			}
		}

		public static string UIDatServer
		{
			get
			{
				if (SocialManager.player != null && !string.IsNullOrEmpty(SocialManager.player.id))
				{
					return SocialManager.player.id;
				}
				return string.Empty;
			}
		}

		public static void SaveAsJames(string pProfileID)
		{
			Coroutiner.StartCoroutine(JamesSaver(pProfileID));
		}

		private static IEnumerator JamesSaver(string pFBID)
		{
			yield return Coroutiner.StartCoroutine(getDataFromServer(pFBID));
			if (lastUID == pFBID && lastLoadedData != null && lastLoadedData.Count > 0)
			{
				yield return Coroutiner.StartCoroutine(SaveDataOnServer("James", lastLoadedData, new MessageArgs { 
				{
					StoreParamName.userID,
					"James"
				} }));
				Debug.Log("James Updated!");
			}
			else
			{
				Debug.LogError("Error loading pofile " + pFBID);
			}
		}

		public static WWWForm makeRequest(ServerModeName pMode, MessageArgs pParams)
		{
			string text = pMode.ToString();
			if (!pParams.ContainsKey(StoreParamName.Level))
			{
				pParams.Add(StoreParamName.Level, Player.Current.level.ToString());
			}
			foreach (StoreParamName value in Enum.GetValues(typeof(StoreParamName)))
			{
				if (pParams.ContainsKey(value))
				{
					text += pParams[value];
				}
			}
			text = StringUtils.Md5Sum(text, Coroutiner.name + ServerConfig.Sole);
			WWWForm wWWForm = new WWWForm();
			foreach (KeyValuePair<StoreParamName, string> pParam in pParams)
			{
				wWWForm.AddField(pParam.Key.ToString(), pParam.Value);
			}
			wWWForm.AddField("mode", pMode.ToString());
			wWWForm.AddField("code", text);
			return wWWForm;
		}

		public static string getCachedString(string pUserID, string pKey)
		{
			if (pUserID != lastUID)
			{
				return string.Empty;
			}
			if (lastLoadedData == null || !lastLoadedData.ContainsKey(pKey))
			{
				return string.Empty;
			}
			return lastLoadedData[pKey];
		}

		public static Dictionary<string, string> GetCachedString(string pUserID)
		{
			if (pUserID != lastUID)
			{
				return null;
			}
			return lastLoadedData;
		}

		public static IEnumerator getDataFromServer(string userId)
		{
			zipLoader z = new zipLoader();
			yield return Coroutiner.StartCoroutine(z.Load(ServerConfig.uServer + ServerConfig.uProfile, userId));
			if (z.doneNorm && z.loaded.Count > 0)
			{
				lastLoadedData = z.loaded;
				lastUID = userId;
				yield break;
			}
			lastUID = string.Empty;
			if (lastLoadedData != null)
			{
				lastLoadedData.Clear();
			}
		}

		public static bool getDataFromPref(string userId, string _key = "data")
		{
			zipLoader zipLoader2 = new zipLoader();
			try
			{
				zipLoader2.loadFromPref(userId, _key);
			}
			catch (Exception ex)
			{
				Debug.LogError("not loaded " + ex.Message);
				return false;
			}
			if (zipLoader2.doneNorm)
			{
				lastLoadedData = zipLoader2.loaded;
				lastUID = userId;
				return true;
			}
			lastUID = string.Empty;
			if (lastLoadedData != null)
			{
				lastLoadedData.Clear();
			}
			return false;
		}

		public static IEnumerator SaveDataOnServer(string userId, Dictionary<string, string> profileData, MessageArgs pParams)
		{
			zipLoader z = new zipLoader();
			yield return Coroutiner.StartCoroutine(z.save(ServerConfig.uServer + ServerConfig.uProfile, userId, profileData, pParams));
		}

		public static void SaveDataOnPref(string userID, Dictionary<string, string> profileData, string _key = "data")
		{
			zipLoader zipLoader2 = new zipLoader();
			zipLoader2.saveToPref(userID, profileData, _key);
		}

		public static IEnumerator Drop(string pUserId)
		{
			PlayerPrefs.DeleteAll();
			yield return new WWW(ServerConfig.uServer + ServerConfig.uProfile, makeRequest(ServerModeName.DROP, new MessageArgs { 
			{
				StoreParamName.userID,
				pUserId
			} }));
			Application.Quit();
		}

		public static IEnumerator askProfileURI(string pUserId)
		{
			WWW www = new WWW(form: makeRequest(ServerModeName.PROFILE, new MessageArgs { 
			{
				StoreParamName.userID,
				pUserId
			} }), url: ServerConfig.uServer + ServerConfig.uProfile);
			yield return www;
			if (string.IsNullOrEmpty(www.error) && !string.IsNullOrEmpty(www.text))
			{
				profileURI = www.text;
			}
			else
			{
				profileURI = string.Empty;
			}
		}
	}
}
