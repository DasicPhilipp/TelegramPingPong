using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace TelegramPingPong;

public class ClassicBot
{
    private readonly TelegramBotClient _client;

    public ClassicBot(TelegramBotClient client)
    {
        _client = client;
        _client.OnMessage += OnMessage;
        _client.OnError += OnError;
    }

    private async Task OnMessage(Message msg, UpdateType type)
    {
        if (msg.Text is null) return;
        if (msg.Text.StartsWith("/start"))
        {
            await _client.SendMessage(msg.Chat, """
                                                This bot represents issue https://github.com/telegramdesktop/tdesktop/issues/30964
                                                
                                                It is a CLASSICAL version, no monoforums enabled
                                                
                                                Usage: send "/ping" and it will send "pong". Send "/ping 10" to receive "pong" after 10 seconds (0-120 seconds supported)
                                                
                                                How to reproduce the issue: send "/ping 10" (or any value enough to hide Telegram window) and wait for push notification.
                                                This is the classical version, so you WILL receive the push notification. Try the same behaviour in monoforums version.
                                                """);
            return;
        }

        if (!msg.Text.StartsWith("/ping")) return;

        int delaySeconds = Ping.ParsePingArgument(msg.Text);

        Console.WriteLine($"Classic: /ping from {msg.From} in {msg.Chat.Id}, delay {delaySeconds} sec.");

        if (delaySeconds > 0) await Task.Delay(TimeSpan.FromSeconds(delaySeconds));

        await _client.SendMessage(msg.Chat, "pong");
    }

    private Task OnError(Exception ex, HandleErrorSource source)
    {
        Console.WriteLine($"Classic Error: {ex}");
        return Task.CompletedTask;
    }
}