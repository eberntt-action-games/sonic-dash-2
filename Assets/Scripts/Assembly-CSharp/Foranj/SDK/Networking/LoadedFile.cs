using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Foranj.SDK.Networking
{
	[Serializable]
	public class LoadedFile : ScriptableObject, ISerializable<JsonObject>
	{
		private Dictionary<FileParam, string> _params = new Dictionary<FileParam, string>();

		public new string name;

		private string _string;

		private Texture2D _texture;

		private string basePath;

		public bool fileActual = true;

		private string _fname;

		public FileType type
		{
			get
			{
				return (FileType)GetIntValue(FileParam.FILETYPE);
			}
			set
			{
				SetValue(FileParam.FILETYPE, (int)value);
			}
		}

		public string check
		{
			get
			{
				return GetValue(FileParam.CHECK);
			}
			set
			{
				SetValue(FileParam.CHECK, value);
			}
		}

		public string link
		{
			get
			{
				return GetValue(FileParam.LINK);
			}
			set
			{
				SetValue(FileParam.LINK, value);
			}
		}

		public string url
		{
			get
			{
				return GetValue(FileParam.URL);
			}
			set
			{
				SetValue(FileParam.URL, value);
			}
		}

		public int width
		{
			get
			{
				return GetIntValue(FileParam.WIDTH);
			}
			set
			{
				SetValue(FileParam.WIDTH, value);
			}
		}

		public int height
		{
			get
			{
				return GetIntValue(FileParam.HEIGHT);
			}
			set
			{
				SetValue(FileParam.HEIGHT, value);
			}
		}

		public string resourcePath
		{
			get
			{
				return basePath + "/" + check;
			}
		}

		public string fullPath
		{
			get
			{
				return resourcePath + ((type != FileType.PICTURE) ? ".txt" : ".png");
			}
		}

		public string fileName
		{
			get
			{
				if (string.IsNullOrEmpty(_fname))
				{
					return name + ((type != FileType.PICTURE) ? ".txt" : ".png");
				}
				return _fname;
			}
			set
			{
				_fname = value;
			}
		}

		public Texture2D asTexture
		{
			get
			{
				if (_texture == null && File.Exists(fullPath))
				{
					_texture = new Texture2D(2, 2, TextureFormat.ARGB32, false);
					_texture.LoadImage(File.ReadAllBytes(fullPath));
				}
				return _texture;
			}
			set
			{
				_texture = value;
				if (_texture != null)
				{
					width = _texture.width;
					height = _texture.height;
				}
				else
				{
					width = 0;
					height = 0;
				}
				try
				{
					if (!Directory.Exists(basePath))
					{
						Directory.CreateDirectory(basePath);
					}
					if (_texture != null)
					{
						_texture.Apply();
						File.WriteAllBytes(fullPath, _texture.EncodeToPNG());
					}
				}
				catch (IOException ex)
				{
					Debug.LogError("Error writing data! " + ex);
				}
				catch (Exception ex2)
				{
					Debug.LogError("Error: " + ex2);
				}
			}
		}

		public string asString
		{
			get
			{
				if (string.IsNullOrEmpty(_string) && File.Exists(fullPath))
				{
					if (!Directory.Exists(basePath))
					{
						Directory.CreateDirectory(basePath);
					}
					_string = File.ReadAllText(fullPath);
				}
				return _string;
			}
			set
			{
				_string = value;
				if (!Directory.Exists(basePath))
				{
					Directory.CreateDirectory(basePath);
				}
				if (!string.IsNullOrEmpty(_string))
				{
					File.WriteAllText(fullPath, _string);
				}
			}
		}

		public bool loaded
		{
			get
			{
				return !string.IsNullOrEmpty(asString) || asTexture != null;
			}
		}

		public string GetValue(FileParam pParamType)
		{
			if (_params.ContainsKey(pParamType))
			{
				return _params[pParamType];
			}
			return string.Empty;
		}

		public int GetIntValue(FileParam pParamType)
		{
			if (_params.ContainsKey(pParamType))
			{
				int result = 0;
				int.TryParse(_params[pParamType], out result);
				return result;
			}
			return 0;
		}

		public void SetValue(FileParam pParamType, string pValue)
		{
			if (string.IsNullOrEmpty(pValue) && _params.ContainsKey(pParamType))
			{
				_params.Remove(pParamType);
			}
			else
			{
				_params[pParamType] = pValue;
			}
		}

		public void SetValue(FileParam pParamType, int pValue)
		{
			SetValue(pParamType, pValue.ToString());
		}

		public static LoadedFile Create(string pName, string pFolder, FileType pType)
		{
			LoadedFile loadedFile = ScriptableObject.CreateInstance<LoadedFile>();
			loadedFile.name = pName;
			loadedFile.basePath = pFolder;
			loadedFile.type = pType;
			return loadedFile;
		}

		public void Deserialize(JsonObject _data)
		{
			if (_data.ContainsKey("n"))
			{
				name = _data["n"].ToString();
			}
			int result = 0;
			if (_data.ContainsKey("t"))
			{
				int.TryParse(_data["t"].ToString(), out result);
				type = (FileType)result;
			}
			if (_data.ContainsKey("w"))
			{
				SetValue(FileParam.WIDTH, _data["w"].ToString());
			}
			else
			{
				width = 0;
			}
			if (_data.ContainsKey("h"))
			{
				SetValue(FileParam.HEIGHT, _data["h"].ToString());
			}
			else
			{
				height = 0;
			}
			if (_data.ContainsKey("l"))
			{
				link = _data["l"].ToString();
			}
			if (_data.ContainsKey("u"))
			{
				url = _data["u"].ToString();
			}
			if (_data.ContainsKey("c"))
			{
				check = _data["c"].ToString();
			}
			foreach (FileParam value in Enum.GetValues(typeof(FileParam)))
			{
				byte b = (byte)value;
				string key = "p" + b;
				if (_data.ContainsKey(key))
				{
					SetValue(value, _data[key].ToString());
				}
			}
		}

		public JsonObject Serialize()
		{
			JsonObject jsonObject = new JsonObject();
			if (!string.IsNullOrEmpty(name))
			{
				jsonObject.Add("n", name);
			}
			foreach (KeyValuePair<FileParam, string> item in _params)
			{
				string key = "p" + (byte)item.Key/*cast due to .constrained prefix*/;
				jsonObject.Add(key, item.Value);
			}
			return jsonObject;
		}

		public void Clear()
		{
			if (File.Exists(fullPath))
			{
				File.Delete(fullPath);
			}
			asString = string.Empty;
			asTexture = null;
		}
	}
}
