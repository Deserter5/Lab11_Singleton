using System;

public class AppConfig : Singleton<AppConfig>
{
    private AppConfig() { }

    public string AppName { get; set; } = "TextEditor";
}

internal class Program
{
    private static void Main(string[] args)
    {
        AppConfig cfg1 = AppConfig.Instance;
        AppConfig cfg2 = AppConfig.Instance;

        Console.WriteLine($"App: {cfg1.AppName}");
        Console.WriteLine($"Same instance: {ReferenceEquals(cfg1, cfg2)}");
        Console.ReadLine();
    }
}