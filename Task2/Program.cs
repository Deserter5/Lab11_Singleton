using System;

public class DatabaseConnection : LimitedSingleton<DatabaseConnection>
{
    private static int counter_ = 0;
    public int ConnectionId { get; }

    private DatabaseConnection()
    {
        counter_++;
        ConnectionId = counter_;
    }
}

internal class Program
{
    private static void Main(string[] args)
    {
        for (int i = 1; i <= 6; i++)
        {
            DatabaseConnection conn = DatabaseConnection.GetInstance();
            Console.WriteLine($"Request {i} -> ConnectionId: {conn.ConnectionId}");
        }

        Console.ReadLine();
    }
}