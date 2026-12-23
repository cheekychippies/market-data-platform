using Npgsql;

var dbUser = Environment.GetEnvironmentVariable("POSTGRES_USER");
var dbPassword = Environment.GetEnvironmentVariable("POSTGRES_PASSWORD");

if (string.IsNullOrEmpty(dbUser) || string.IsNullOrEmpty(dbPassword))
{
    Console.WriteLine("Käyttäjänimi tai salasana puuttuu");
    return;
}

var connectionString = $"Host=localhost;Port=5432;Database=crypto;Username={dbUser};password={dbPassword}";
await using var dataSource = NpgsqlDataSource.Create(connectionString);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173");
    });
});

var app = builder.Build();

app.UseCors();

var productIds = new List<string> { "BTC-USD" };

app.MapGet("/", () => "Hello World!");
app.MapGet("/candles", async (string productId, DateTimeOffset startTime, DateTimeOffset endTime) =>
{

    if (!productIds.Contains(productId))
    {
        return Results.NotFound($"Tuotetta {productId} ei ole");
    }
    await using var cmd = dataSource.CreateCommand("""


         SELECT product_id, start_minute, open, high, low, close


         FROM candles


         WHERE product_id = $1 AND start_minute >= $2 AND start_minute < $3


         ORDER BY start_minute DESC


         """);


    cmd.Parameters.AddWithValue(productId);
    cmd.Parameters.AddWithValue(startTime);
    cmd.Parameters.AddWithValue(endTime);

    var candles = new List<Candle>();
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        candles.Add(new Candle(reader.GetString(0), reader.GetFieldValue<DateTimeOffset>(1), reader.GetDecimal(2), reader.GetDecimal(3), reader.GetDecimal(4), reader.GetDecimal(5)));
    }
    return Results.Ok(candles);
});



app.Run();
record Candle(string ProductId, DateTimeOffset StartMinute, decimal Open, decimal High, decimal Low, decimal Close);
