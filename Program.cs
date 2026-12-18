using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;



var buffer = new byte[4096];
var options = new JsonSerializerOptions
{
    PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    NumberHandling = JsonNumberHandling.AllowReadingFromString
};

var waiterMs = 1000;


Candle? candle = null;


while (true)
{
    try
    {
        using var ws = new ClientWebSocket();
        await ws.ConnectAsync(new Uri("wss://ws-feed.exchange.coinbase.com"), CancellationToken.None);
        candle = null;

        Console.WriteLine("Yhdistetty");

        var subscribe = """
        { "type":"subscribe","product_ids":["BTC-USD"],"channels":["ticker","heartbeat"]}
        """;


    var bytes = Encoding.UTF8.GetBytes(subscribe);
        await ws.SendAsync(new ArraySegment<byte>(bytes), WebSocketMessageType.Text, true, CancellationToken.None);
        var sb = new StringBuilder();
        decimal? previousPrice = null;
        bool firstCandle = true;

        while (ws.State == WebSocketState.Open)
        {
            using var cts = new CancellationTokenSource();
            cts.CancelAfter(TimeSpan.FromSeconds(5));

            var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), cts.Token);
            var text = Encoding.UTF8.GetString(buffer, 0, result.Count);
            sb.Append(text);

            if (result.EndOfMessage)
            {
                var comp = sb.ToString();
                var ticker = JsonSerializer.Deserialize<Ticker>(comp, options);


                if (ticker?.Type == "ticker")
                {
                    var tradeMinute = new DateTimeOffset(
                    ticker.Time.Year,
                    ticker.Time.Month,
                    ticker.Time.Day,
                    ticker.Time.Hour,
                    ticker.Time.Minute,
                    0,
                    ticker.Time.Offset);


                    if (candle == null)
                    {
                        candle = new Candle(tradeMinute, ticker.Price, ticker.Price, ticker.Price, ticker.Price);
                        firstCandle = true;
                    }
                    else if (tradeMinute > candle.StartMinute)
                    {
                        if (firstCandle == false)
                        {
                            Console.WriteLine($"{candle}");
                        }
                        candle = new Candle(tradeMinute, ticker.Price, ticker.Price, ticker.Price, ticker.Price);
                        firstCandle = false;
                    }
                    else
                    {
                        if (ticker.Price > candle.High)
                        {
                            candle = candle with { High = ticker.Price };
                        };
                        if (ticker.Price < candle.Low)
                        {
                            candle = candle with { Low = ticker.Price };
                        };
                        candle = candle with { Close = ticker.Price };
                    }
                    // Console.WriteLine(ticker);


                    if (previousPrice != null)
                    {
                        var erotus = ticker.Price - previousPrice;
                        Console.WriteLine($"{ticker.ProductId} {ticker.Price}({erotus:+0.00;-0.00})");
                    }
                    previousPrice = ticker.Price;
                    waiterMs = 1000;
                }

                if (ticker?.Type == "error")
                {
                    Console.WriteLine($"{ticker.Message} {ticker.Reason}");
                };

                sb.Clear();



            }
            // Console.WriteLine(text);
            //Console.WriteLine($"--- tavuja: {result.Count}, viesti loppui: {result.EndOfMessage}");
        }
    }


    catch (WebSocketException ex)
    {
        Console.WriteLine(ex.Message);
    }
    catch (OperationCanceledException)
    {
        Console.WriteLine("Aikakatkaisu: ei viestejä 5 sekuntiin");
    }
    Console.WriteLine($"yritetään uudelleen {waiterMs} Jälkeen");
    await Task.Delay(waiterMs);
    waiterMs = Math.Min(waiterMs * 2, 30000);
}



record Ticker(string Type, string ProductId, decimal Price, long Sequence, string? Message, string? Reason, DateTimeOffset Time);
record Candle(DateTimeOffset StartMinute, decimal Open, decimal High, decimal Low, decimal Close);