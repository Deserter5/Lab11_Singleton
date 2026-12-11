using System;
using System.Collections.Generic;
using System.IO;

public enum TextEventType
{
    CharAdded,
    CharRemoved
}

public class LogEntry
{
    public DateTime Timestamp { get; }
    public int Line { get; }
    public int Column { get; }
    public TextEventType EventType { get; }
    public char Character { get; }

    public LogEntry(DateTime timestamp, int line, int column, TextEventType eventType, char character)
    {
        Timestamp = timestamp;
        Line = line;
        Column = column;
        EventType = eventType;
        Character = character;
    }

    public override string ToString()
    {
        return $"[{Timestamp:yyyy-MM-dd HH:mm:ss.fff}] Line: {Line}, Col: {Column} | {EventType}: '{Character}'";
    }
}

public class EventLogger : Singleton<EventLogger>
{
    private readonly List<LogEntry> entries_ = new List<LogEntry>();
    private readonly string logFilePath_ = "editor_events.log";

    private EventLogger() { }

    public void Log(int line, int column, TextEventType eventType, char character)
    {
        LogEntry entry = new LogEntry(DateTime.Now, line, column, eventType, character);
        entries_.Add(entry);
        File.AppendAllText(logFilePath_, entry.ToString() + Environment.NewLine);
    }

    public string GetLastEntry()
    {
        if (entries_.Count == 0)
            return string.Empty;
        return entries_[entries_.Count - 1].ToString();
    }
}