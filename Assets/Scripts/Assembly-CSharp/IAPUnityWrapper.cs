using Foranj.SDK.Config;
using Foranj.SDK.IAP;
using Foranj.SDK.Items;
using UnityEngine;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Security;

public class IAPUnityWrapper : IAPWrapper, IStoreListener
{
	private static IStoreController m_Controller;

	private IAppleExtensions m_AppleExtensions;

	private CrossPlatformValidator validator;

	private string buyItem = string.Empty;

	public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
	{
		m_Controller = controller;
		m_AppleExtensions = extensions.GetExtension<IAppleExtensions>();
		m_AppleExtensions.RegisterPurchaseDeferredListener(OnDeferred);
		Product[] all = controller.products.all;
		foreach (Product product in all)
		{
			VirtualGood bySKU = BankBundles.getBySKU(product.definition.id);
			if (product.availableToPurchase && bySKU != null)
			{
				if (product.metadata.localizedPrice > 0.1m && !string.IsNullOrEmpty(product.metadata.localizedPriceString))
				{
					bySKU.price = product.metadata.localizedPriceString;
					bySKU.currency = product.metadata.isoCurrencyCode;
					continue;
				}
				Debug.LogError("Strange price for " + string.Join(" - ", new string[6]
				{
					product.receipt,
					product.metadata.localizedTitle,
					product.metadata.localizedDescription,
					product.metadata.isoCurrencyCode,
					product.metadata.localizedPrice.ToString(),
					product.metadata.localizedPriceString
				}));
			}
			else if (bySKU != null)
			{
				bySKU.canPurchase = false;
			}
			else
			{
				Debug.LogError("Unknown bundle [" + product.definition.id + "]");
			}
		}
		if (!string.IsNullOrEmpty(buyItem))
		{
			Buy(buyItem);
		}
	}

	public override void Buy(string pBundle)
	{
		if (m_Controller == null)
		{
			buyItem = pBundle;
			Start();
			return;
		}
		buyItem = string.Empty;
		Product[] all = m_Controller.products.all;
		foreach (Product product in all)
		{
			if (product.definition.id == pBundle)
			{
				m_Controller.InitiatePurchase(product);
				return;
			}
		}
		Debug.LogError("Unknown bundle " + pBundle);
	}

	public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs e)
	{
		if (Application.platform == RuntimePlatform.Android || Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.OSXPlayer)
		{
			try
			{
				IPurchaseReceipt[] array = validator.Validate(e.purchasedProduct.receipt);
				IPurchaseReceipt[] array2 = array;
				foreach (IPurchaseReceipt purchaseReceipt in array2)
				{
					GooglePlayReceipt googlePlayReceipt = purchaseReceipt as GooglePlayReceipt;
					AppleInAppPurchaseReceipt appleInAppPurchaseReceipt = purchaseReceipt as AppleInAppPurchaseReceipt;
				}
			}
			catch (IAPSecurityException)
			{
				return PurchaseProcessingResult.Complete;
			}
		}
		PlayerItems.Purchase(e.purchasedProduct.definition.id);
		return PurchaseProcessingResult.Complete;
	}

	public void OnPurchaseFailed(Product item, PurchaseFailureReason r)
	{
	}

	public void OnInitializeFailed(InitializationFailureReason error)
	{
		Debug.Log("Billing failed to initialize!");
		switch (error)
		{
		case InitializationFailureReason.AppNotKnown:
			Debug.LogError("Is your App correctly uploaded on the relevant publisher console?");
			break;
		case InitializationFailureReason.PurchasingUnavailable:
			Debug.Log("Billing disabled!");
			break;
		case InitializationFailureReason.NoProductsAvailable:
			Debug.Log("No products available for purchase!");
			break;
		}
	}

	private void Start()
	{
		IAPWrapper.Instance = this;
		StandardPurchasingModule first = StandardPurchasingModule.Instance();
		ConfigurationBuilder configurationBuilder = ConfigurationBuilder.Instance(first);
		configurationBuilder.Configure<IGooglePlayConfiguration>().SetPublicKey(BundleManager.publicMarketKey);
		string[] array = BankBundles.assets();
		string[] array2 = array;
		foreach (string id in array2)
		{
			switch (BundleManager.platform)
			{
			case PlatformTypes.IOS:
				configurationBuilder.AddProduct(id, ProductType.Consumable, new IDs { { id, "AppleAppStore" } });
				break;
			case PlatformTypes.AMAZON:
				configurationBuilder.AddProduct(id, ProductType.Consumable, new IDs { { id, "AmazonApps" } });
				break;
			case PlatformTypes.ANDROID:
				configurationBuilder.AddProduct(id, ProductType.Consumable, new IDs { { id, "GooglePlay" } });
				break;
			case PlatformTypes.XIAOMI:
				configurationBuilder.AddProduct(id, ProductType.Consumable, new IDs { { id, "XiaomiMiPay" } });
				break;
			default:
				configurationBuilder.AddProduct(id, ProductType.Consumable, new IDs { { id, "GooglePlay" } });
				break;
			}
		}
		validator = new CrossPlatformValidator(GooglePlayTangle.Data(), AppleTangle.Data(), Application.identifier);
		UnityPurchasing.Initialize(this, configurationBuilder);
	}

	private void OnTransactionsRestored(bool success)
	{
	}

	private void OnDeferred(Product item)
	{
	}
}
