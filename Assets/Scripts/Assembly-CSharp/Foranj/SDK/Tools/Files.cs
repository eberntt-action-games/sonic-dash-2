using System.IO;
using UnityEngine;

namespace Foranj.SDK.Tools
{
	public static class Files
	{
		public static string LoadFromFile(string filePath)
		{
			string result;
			if (filePath.StartsWith("/Resources"))
			{
				filePath = filePath.Substring(11);
				TextAsset textAsset = (TextAsset)Resources.Load(filePath, typeof(TextAsset));
				result = textAsset.text;
			}
			else
			{
				StreamReader streamReader = new StreamReader(Application.dataPath + filePath);
				result = streamReader.ReadToEnd();
				streamReader.Close();
			}
			return result;
		}
	}
}
