using Newtonsoft.Json;

namespace CryptoApp.Models;

public class Coin
{
    [JsonProperty("id")]
    public string Id { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("symbol")]
    public string Symbol { get; set; }

    [JsonProperty("current_price")]
    public double CurrentPrice { get; set; }

    [JsonProperty("market_cap")]
    public double MarketCap { get; set; }
}