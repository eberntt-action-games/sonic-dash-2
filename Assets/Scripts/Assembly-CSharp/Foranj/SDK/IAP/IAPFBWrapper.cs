using Facebook.Unity;
using Foranj.SDK.Items;
using UnityEngine;

namespace Foranj.SDK.IAP
{
	public class IAPFBWrapper : IAPWrapper
	{
		private void Start()
		{
			IAPWrapper.Instance = this;
		}

		public override void Buy(string pBundle)
		{
			string text = AccessToken.CurrentAccessToken.UserId + ":" + pBundle + ":" + Time.time;
			FB.Canvas.PayWithProductId(pBundle, "purchaseiap", null, null, HandleResult);
		}

		private void HandleResult(IResult result)
		{
			if (result == null)
			{
				Debug.Log("Null Response");
				return;
			}
			if (!string.IsNullOrEmpty(result.Error))
			{
				Debug.LogError("FB result : " + result.Error);
				return;
			}
			string sku = result.ResultDictionary["product_id"].ToString();
			string arg = result.ResultDictionary["purchase_token"].ToString();
			PlayerItems.purchase(sku);
			string query = string.Format("/{0}/consume?access_token={1}", arg, AccessToken.CurrentAccessToken.TokenString);
			FB.API(query, HttpMethod.POST);
		}
	}
}
