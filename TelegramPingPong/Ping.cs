namespace TelegramPingPong;

public static class Ping
{
    public static int ParsePingArgument(string text)
    {
        string[] parts = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length > 1 && int.TryParse(parts[1], out int seconds) && seconds is >= 0 and <= 120)
            return seconds;

        return 0;
    }
}