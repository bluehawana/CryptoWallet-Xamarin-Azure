# Crypto Wallet (Xamarin and Azure)

A Xamarin.Forms mobile app for iOS and Android that lists the top 100 cryptocurrencies by market cap with their current prices. Coin data comes from CoinGecko and is stored in Azure Cosmos DB. Built as my diploma project in .NET cloud development (2023).

## How it works

- A .NET Azure Function app (not included in this repository) fetches data for 100 coins from the CoinGecko API every 2 minutes and stores it in Azure Cosmos DB. The original design also used Azure SignalR to signal data updates.
- The Xamarin app queries Cosmos DB directly, ordered by market-cap rank, and shows each coin's symbol, image, current price and 24-hour price change in a list. Tapping a coin shows its price.

## Tech stack

- Xamarin.Forms 5 and Xamarin.Essentials (shared project plus Android and iOS heads)
- Azure Cosmos DB (`Microsoft.Azure.DocumentDB.Core` client)
- Azure Functions, CoinGecko API (backend, separate)

## Repository layout

```
CryptoWallet/CryptoWallet/          Shared Xamarin.Forms code (MainPage, Crypto model)
CryptoWallet/CryptoWallet.Android/  Android project
CryptoWallet/CryptoWallet.iOS/      iOS project
```

## How to run

1. Create an Azure Cosmos DB account with a database and collection filled with CoinGecko coin data.
2. Add `CryptoWallet/CryptoWallet/AppConfig.cs` (git-ignored) with a static `AppConfig` class that defines `accountUrl`, `accountKey`, `databaseId` and `collectionId`.
3. Open `CryptoWallet.sln` in Visual Studio (2022 for Mac was used) and run the Android or iOS project on an emulator or device.

## Licence

The project is licensed under the MIT License.

## Acknowledgements

- CoinGecko API for cryptocurrency market data
- Azure documentation for the Cosmos DB, Functions and SignalR guides
