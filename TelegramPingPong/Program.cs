using Telegram.Bot;using TelegramPingPong;

string classicToken = Environment.GetEnvironmentVariable("CLASSIC_BOT_TOKEN")
               ?? throw new Exception("CLASSIC_BOT_TOKEN is not set");

string monoforumToken = Environment.GetEnvironmentVariable("MONOFORUM_BOT_TOKEN")
                      ?? throw new Exception("MONOFORUM_BOT_TOKEN is not set");

using var cts = new CancellationTokenSource();

var classicBot = new ClassicBot(new TelegramBotClient(classicToken, cancellationToken: cts.Token));
var monoforumBot = new MonoforumBot(new TelegramBotClient(monoforumToken, cancellationToken: cts.Token));

Console.WriteLine("Running");

await Task.Delay(-1, cts.Token);

Console.WriteLine("Stopped");