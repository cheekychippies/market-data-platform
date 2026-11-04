using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

using var ws = new ClientWebSocket();
await ws.ConnectAsync(new Uri("wss://ws-feed.exchange.coinbase.com"), CancellationToken.None);
Console.WriteLine("Yhdistetty");

var subscribe = """
{"type":"subscribe","product_ids":["BTC-USD"],"channels":["ticker"]}
""";

var bytes = Encoding.UTF8.GetBytes(subscribe);
await ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);



var buffer = new byte[4096];
var sb = new StringBuilder();
decimal? previousPrice = null;

while (ws.State == WebSocketState.Open)
{
    var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), CancellationToken.None);
    var text = Encoding.UTF8.GetString(buffer, 0, result.Count);
    sb.Append(text);

    var options = new JsonSerializerOptions
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    if (result.EndOfMessage)
    {
        var comp = sb.ToString();
        var ticker = JsonSerializer.Deserialize<Ticker>(comp, options);


        if (ticker?.Type == "ticker")
        {

            if (previousPrice != null)
            {
                var erotus = ticker.Price - previousPrice;
                Console.WriteLine($"{ticker.ProductId} {ticker.Price}({erotus:+0.00;-0.00})");

            }
            // Console.WriteLine(ticker);
            previousPrice = ticker.Price;
        }

        sb.Clear();
    }
    //Console.WriteLine(text);
    //Console.WriteLine($"--- tavuja: {result.Count}, viesti loppui: {result.EndOfMessage}");
}

record Ticker(string Type, string ProductId, decimal Price, long Sequence);
