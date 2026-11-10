using Elasticsearch.Net;
using FluentFTP;
using FluentFTP.Helpers;
using System;

public class ConsoleLogger : IFtpLogger
{
    public void Log(FtpTraceLevel level, string message)
    {
        Console.WriteLine($"[{level}] {message}");
    }

    public void Log(FtpTraceLevel level, string message, object[] args)
    {
        Console.WriteLine($"[{level}] {string.Format(message, args)}");
    }

    public void Log(FtpLogEntry entry)
    {
        Console.WriteLine(entry.Message + "\n" + entry.Exception);
    }
}


