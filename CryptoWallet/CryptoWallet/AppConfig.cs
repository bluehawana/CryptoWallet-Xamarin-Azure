using System;
namespace CryptoWallet
{
	public class AppConfig
	{

        public const string accountUrl = "https://coins.documents.azure.com:443/";
        public const string accountKey = "REDACTED_ROTATE_ME";
        public const string databaseId = "CoinPricesDB";
        public const string collectionId = "CoinPrices";

    }
}
