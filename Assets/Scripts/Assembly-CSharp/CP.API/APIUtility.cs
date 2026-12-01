using System;
using System.Collections;
using System.Collections.Generic;
using Sekai;
using UnityEngine;

namespace CP.API
{
	public class APIUtility
	{
		public static RequestAPISyncResponse<T> RequestAPISync<T>(string url, string contentType, string method, byte[] requestBody = null, int timeoutSec = 120, global::CP.AESCrypt crypt = null)
		{
			global::UnityEngine.Debug.Log("[RequestAPISync]" + url);
			global::CP.UnityWebRequestClient unityWebRequestClient = new global::CP.UnityWebRequestClient();
			RequestAPISyncResponse<T> requestAPISyncResponse = new RequestAPISyncResponse<T>();
			requestAPISyncResponse.Client = unityWebRequestClient;
			global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
			dictionary.Add("Content-Type", contentType);
			dictionary.Add("Accept", contentType);
			dictionary.Add("X-Debug-SkipAuth", "true");
			dictionary.Add("X-Request-Id", "editor-request");
			switch (method)
			{
			case "GET":
				unityWebRequestClient.Get(url, dictionary);
				break;
			case "POST":
				unityWebRequestClient.Post(url, requestBody, dictionary);
				break;
			case "PUT":
				unityWebRequestClient.Put(url, requestBody, dictionary);
				break;
			case "DELETE":
				unityWebRequestClient.Delete(url, requestBody, dictionary);
				break;
			case "PATCH":
				unityWebRequestClient.Patch(url, requestBody, dictionary);
				break;
			}
			unityWebRequestClient.SendRequest();
			unityWebRequestClient.WaitForResponseSync(timeoutSec);
			if (unityWebRequestClient.ResultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
			{
				if (contentType == "application/json")
				{
					global::UnityEngine.Debug.Log(unityWebRequestClient.ResponseText);
					if (string.IsNullOrEmpty(unityWebRequestClient.ResponseText))
					{
						return requestAPISyncResponse;
					}
					T response = global::CP.JsonSerializer.FromJson<T>(unityWebRequestClient.ResponseText);
					requestAPISyncResponse.Response = response;
				}
				else
				{
					if (!(contentType == "application/octet-stream"))
					{
						return requestAPISyncResponse;
					}
					if (unityWebRequestClient.ResponseBytes == null)
					{
						return requestAPISyncResponse;
					}
					T response = global::CP.BinarySerializer.Deserialize<T>(crypt.DecryptBytes(unityWebRequestClient.ResponseBytes));
					requestAPISyncResponse.Response = response;
				}
			}
			return requestAPISyncResponse;
		}

		public static global::System.Collections.IEnumerator SimpleRequestAPIJson<T>(string url, string method, global::System.Action<global::CP.UnityWebRequestClient, T> callback, byte[] requestBody = null)
		{
			global::CP.UnityWebRequestClient client = new global::CP.UnityWebRequestClient();
			T response = default;
			if (global::UnityEngine.Application.internetReachability != global::UnityEngine.NetworkReachability.NotReachable)
			{
				global::System.Collections.Generic.Dictionary<string, string> dictionary = new global::System.Collections.Generic.Dictionary<string, string>();
				dictionary.Add("Content-Type", "application/json");
				dictionary.Add("Accept", "application/json");
				switch (method)
				{
				case "GET":
					client.Get(url, dictionary);
					break;
				case "POST":
					client.Post(url, requestBody, dictionary);
					break;
				case "PUT":
					client.Put(url, requestBody, dictionary);
					break;
				case "DELETE":
					client.Delete(url, requestBody, dictionary);
					break;
				case "PATCH":
					client.Patch(url, requestBody, dictionary);
					break;
				}
				client.SendRequest();
				yield return global::CP.SingletonMonoBehaviour<global::CP.SingletonManager>.Instance.StartCoroutine(client.WaitForResponse());
				if (client.ResultInfo.HttpStatus == global::CP.HttpResult.Status.Success)
				{
					response = global::CP.JsonSerializer.FromJson<T>(client.ResponseText);
				}
			}
			else
			{
				client.ResultInfo.SetResult(global::CP.HttpResult.Status.ConnectionError, 408, "ConnectionError", "ConnectionError");
			}
			callback?.Invoke(client, response);
		}

		public static global::CP.UnityWebRequestClient DownloadSync(string url, int timout = 5)
		{
			global::UnityEngine.Debug.Log("[DownloadSync]" + url);
			global::CP.UnityWebRequestClient unityWebRequestClient = new global::CP.UnityWebRequestClient();
			unityWebRequestClient.Get(url);
			unityWebRequestClient.SendRequest();
			unityWebRequestClient.WaitForResponseSync(timout);
			if (unityWebRequestClient.ResultInfo == null)
			{
				throw new global::System.NullReferenceException();
			}
			return unityWebRequestClient;
		}

		public static void SetErrorHandlingMessageChangeHandler(global::Sekai.APICoreParam param, global::Sekai.APICoreParam.ApiErrorHandlingMessageChangeHandler handler)
		{
			if (param != null)
			{
				param.ErrorHandlingMessageChange = handler;
			}
		}
	}
}
