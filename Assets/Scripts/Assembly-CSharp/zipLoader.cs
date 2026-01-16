using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Exyll;
using Foranj.SDK.Networking;
using Pathfinding.Ionic.Zip;
using Pathfinding.Ionic.Zlib;
using UnityEngine;

public class zipLoader
{
	public Dictionary<string, string> loaded = new Dictionary<string, string>();

	private static readonly string bp = "\\dev\\test\\";

	public bool working;

	public string errorText = string.Empty;

	public bool doneNorm;

	private const float LOADING_TIMEOUT = 10f;

	public bool LoadZip(byte[] pData, string FBID)
	{
		Stream stream = new MemoryStream();
		BinaryWriter binaryWriter = new BinaryWriter(stream);
		binaryWriter.Write(pData);
		binaryWriter.Flush();
		stream.Position = 0L;
		stream.Seek(0L, SeekOrigin.Begin);
		ZipInputStream zipInputStream = new ZipInputStream(stream);
		zipInputStream.Password = bp + FBID + ";";
		ZipEntry nextEntry = zipInputStream.GetNextEntry();
		byte[] buffer = new byte[4096];
		while (nextEntry != null)
		{
			string fileName = nextEntry.FileName;
			Stream stream2 = new MemoryStream();
			StreamUtils.Copy(zipInputStream, stream2, buffer);
			stream2.Position = 0L;
			stream2.Seek(0L, SeekOrigin.Begin);
			byte[] array = new byte[stream2.Length];
			stream2.Read(array, 0, (int)stream2.Length);
			string value = Encoding.UTF8.GetString(array);
			loaded[fileName.Replace(".txt", string.Empty)] = value;
			stream2.Dispose();
			nextEntry = zipInputStream.GetNextEntry();
		}
		stream.Dispose();
		return true;
	}

	public IEnumerator save(string baseURL, string pUserID, Dictionary<string, string> pData, MessageArgs pParams)
	{
		doneNorm = false;
		byte[] bytes = getZip(pUserID, pData);
		WWWForm form = ServerDataTransfer.makeRequest(ServerModeName.SAVE, pParams);
		form.AddBinaryData("file", bytes);
		WWW www = new WWW(baseURL, form);
		yield return www;
		if (!string.IsNullOrEmpty(www.error))
		{
			errorText = www.error;
		}
		else
		{
			doneNorm = true;
		}
	}

	public IEnumerator Load(string pUrl, string FBID)
	{
		float loadingTime = 0f;
		working = true;
		loaded.Clear();
		WWW www = new WWW(pUrl + "?rid=" + UnityEngine.Random.value, ServerDataTransfer.makeRequest(ServerModeName.FILE, new MessageArgs { 
		{
			StoreParamName.userID,
			FBID
		} }));
		yield return www;
		while (!www.isDone && loadingTime < 10f)
		{
			loadingTime += Time.deltaTime;
			yield return new WaitForEndOfFrame();
		}
		doneNorm = false;
		if (!string.IsNullOrEmpty(www.error))
		{
			errorText = www.error;
			loaded.Clear();
			working = false;
		}
		else if (www.text == "-")
		{
			errorText = www.error;
			doneNorm = true;
			loaded.Clear();
			working = false;
		}
		else if (!(www.text == "+"))
		{
			doneNorm = LoadZip(www.bytes, FBID);
			working = false;
		}
	}

	public byte[] getZip(string fbID, Dictionary<string, string> pData)
	{
		MemoryStream memoryStream = new MemoryStream();
		ZipOutputStream zipOutputStream = new ZipOutputStream(memoryStream);
		zipOutputStream.CompressionLevel = CompressionLevel.Level3;
		zipOutputStream.EnableZip64 = Zip64Option.Default;
		zipOutputStream.Password = bp + fbID + ";";
		foreach (KeyValuePair<string, string> pDatum in pData)
		{
			zipOutputStream.PutNextEntry(pDatum.Key);
			MemoryStream memoryStream2 = new MemoryStream();
			byte[] bytes = Encoding.UTF8.GetBytes(pDatum.Value ?? string.Empty);
			memoryStream2.Write(bytes, 0, bytes.Length);
			memoryStream2.Position = 0L;
			StreamUtils.Copy(memoryStream2, zipOutputStream, new byte[4096]);
			memoryStream2.Close();
		}
		zipOutputStream.PutNextEntry("_fix");
		MemoryStream memoryStream3 = new MemoryStream();
		byte[] bytes2 = Encoding.UTF8.GetBytes("fix");
		memoryStream3.Write(bytes2, 0, bytes2.Length);
		memoryStream3.Position = 0L;
		StreamUtils.Copy(memoryStream3, zipOutputStream, new byte[4096]);
		memoryStream3.Close();
		memoryStream.Position = 0L;
		BinaryReader binaryReader = new BinaryReader(memoryStream);
		byte[] result = binaryReader.ReadBytes((int)memoryStream.Length);
		zipOutputStream.Close();
		memoryStream.Close();
		return result;
	}

	public void saveToPref(string fbID, Dictionary<string, string> pData, string _key = "data")
	{
		byte[] zip = getZip(fbID, pData);
		PlayerPrefs.SetString(_key, Convert.ToBase64String(zip));
	}

	public Dictionary<string, string> loadFromPref(string fbID, string _key = "data")
	{
		if (PlayerPrefs.HasKey(_key))
		{
			string text = PlayerPrefs.GetString(_key);
			byte[] pData;
			try
			{
				pData = Convert.FromBase64String(text);
			}
			catch
			{
				pData = Base64Encoder.FromBase64String(text);
			}
			doneNorm = LoadZip(pData, fbID);
			working = false;
		}
		else
		{
			loaded.Clear();
			doneNorm = false;
			working = false;
		}
		return loaded;
	}
}
