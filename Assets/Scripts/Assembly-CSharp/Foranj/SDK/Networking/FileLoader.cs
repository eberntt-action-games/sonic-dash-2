using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Foranj.SDK.Networking
{
	public class FileLoader : ISerializable<string>
	{
		private readonly string baseFolder = "/Loaded/";

		private string folder = string.Empty;

		public List<LoadedFile> files = new List<LoadedFile>();

		private string serverURL = string.Empty;

		private MonoBehaviour owner;

		private List<LoadedFile> needUpdate;

		private Action<bool> _isDone;

		private bool changed = true;

		private string serialized = string.Empty;

		public string basePath
		{
			get
			{
				return Application.persistentDataPath + baseFolder + folder;
			}
		}

		public FileLoader(string pFolder, MonoBehaviour pOwner, string pServerURL)
		{
			owner = pOwner;
			if (!string.IsNullOrEmpty(pFolder))
			{
				folder = pFolder;
			}
			serverURL = pServerURL;
		}

		public LoadedFile getFile(string pName, FileType pType = FileType.PICTURE)
		{
			foreach (LoadedFile file in files)
			{
				if (file.type == pType && file.name == pName)
				{
					return file;
				}
			}
			LoadedFile loadedFile = LoadedFile.Create(string.Empty, basePath, pType);
			files.Add(loadedFile);
			changed = true;
			return loadedFile;
		}

		private void addFile(JsonObject data)
		{
			LoadedFile loadedFile = LoadedFile.Create(string.Empty, basePath, FileType.NONE);
			loadedFile.Deserialize(data);
			files.Add(loadedFile);
			changed = true;
		}

		public void DownloadFile(LoadedFile pFile, Action<bool> loaded = null)
		{
			owner.StartCoroutine(loader(pFile, loaded));
		}

		public void UpdateFiles(Action<bool> pIsDone = null)
		{
			if (pIsDone != null)
			{
				_isDone = pIsDone;
			}
			foreach (LoadedFile file in files)
			{
				if (!file.loaded)
				{
					if (needUpdate == null)
					{
						needUpdate = new List<LoadedFile>();
					}
					needUpdate.Add(file);
				}
			}
			if (needUpdate != null && needUpdate.Count > 0)
			{
				WhenLoaded(true);
			}
			if (_isDone != null)
			{
				_isDone(needUpdate == null || needUpdate.Count < 1);
			}
		}

		private void WhenLoaded(bool isLoaded)
		{
			if (needUpdate.Count > 0)
			{
				LoadedFile loadedFile = needUpdate[0];
				needUpdate.Remove(loadedFile);
				if (isLoaded)
				{
					owner.StartCoroutine(loader(loadedFile, WhenLoaded, 1f));
				}
				else
				{
					owner.StartCoroutine(loader(loadedFile, WhenLoaded, ServerConfig.REPEAT_TIMEOUT));
				}
			}
			else
			{
				UpdateFiles();
			}
		}

		private IEnumerator loader(LoadedFile pFile, Action<bool> loaded = null, float waitTime = 0f)
		{
			float loadingTime = 0f;
			string pURL = pFile.url;
			if (string.IsNullOrEmpty(pURL))
			{
				pURL = serverURL + pFile.fileName;
			}
			else if (!pURL.Contains("http"))
			{
				pURL = serverURL + pURL;
			}
			pURL = ((!pURL.Contains("?")) ? (pURL + "?rand=" + DateTime.Now.Ticks) : (pURL + "&rand=" + DateTime.Now.Ticks));
			WWW www = new WWW(pURL);
			yield return www;
			while (!www.isDone && loadingTime < ServerConfig.LOADING_TIMEOUT && string.IsNullOrEmpty(www.error))
			{
				loadingTime += 0.5f;
				yield return new WaitForSeconds(0.5f);
			}
			if (!string.IsNullOrEmpty(www.error))
			{
				Debug.LogError(www.error);
				yield return new WaitForSeconds(5f);
				if (loaded != null)
				{
					loaded(false);
				}
				yield break;
			}
			if (pFile.type == FileType.PICTURE)
			{
				pFile.asTexture = www.texture;
			}
			else
			{
				pFile.asString = www.text;
			}
			if (loaded != null)
			{
				loaded(true);
			}
		}

		public void Actualize(bool pActual)
		{
			foreach (LoadedFile file in files)
			{
				file.fileActual = pActual;
			}
		}

		public int DelNonActual()
		{
			List<LoadedFile> list = new List<LoadedFile>();
			int num = 0;
			foreach (LoadedFile file in files)
			{
				if (!file.fileActual)
				{
					file.Clear();
					list.Add(file);
					if (!string.IsNullOrEmpty(file.name))
					{
						Debug.Log("del file " + file.fileName);
						num++;
					}
				}
			}
			foreach (LoadedFile item in list)
			{
				files.Remove(item);
				UnityEngine.Object.Destroy(item);
			}
			return (num > 0) ? num : 0;
		}

		public string Serialize()
		{
			if (changed || string.IsNullOrEmpty(serialized))
			{
				JsonArray jsonArray = new JsonArray();
				foreach (LoadedFile file in files)
				{
					jsonArray.Add(file.Serialize());
				}
				serialized = jsonArray.ToJson();
				changed = false;
			}
			return serialized;
		}

		public void Deserialize(string _data)
		{
			if (string.IsNullOrEmpty(_data))
			{
				return;
			}
			JsonArray jsonArray = JsonArray.FromJson(_data);
			foreach (JsonObject item in jsonArray)
			{
				if (item != null)
				{
					addFile(item);
				}
			}
		}
	}
}
