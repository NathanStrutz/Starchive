namespace Starchive.Logging;

public class Logger
{
    public string LogFile { get; private set; } = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + DateTime.Now.ToString("yyyy-MM-dd") + ".log";
    public bool logToFile { get; set; } = true;
    public LogLevel logLevel { get; set; } = LogLevel.Trace;

    public Logger()
    {
        Console.WriteLine($"LogFile: {LogFile}");
    }

    public void Trace(string message) => Add(LogLevel.Trace, message);
    public void Debug(string message) => Add(LogLevel.Debug, message);
    public void Info(string message) => Add(LogLevel.Info, message);
    public void Warn(string message) => Add(LogLevel.Warn, message);
    public void Error(string message) => Add(LogLevel.Error, message);
    public void Fatal(string message) => Add(LogLevel.Fatal, message);

    private void Add(LogLevel messageLevel, string message)
    {
        if (String.IsNullOrWhiteSpace(message))
        {
            return;
        }
        if (logToFile)
        {
            try
            {
                using (StreamWriter writer = File.AppendText(LogFile))
                {
                    // "o": 2008-10-31T17:04:32.0000000
                    writer.WriteLine($"{DateTime.Now.ToString("o").PadRight(27)}\t{messageLevel.ToString().PadRight(6)}\t{message}");
                    // writer.WriteLine($"{messageLevel.ToString().PadLeft(40)}{DateTime.Now.ToString("o").PadLeft(40)}");
                }
            }
            catch (Exception)
            {
            }
        }

        if (!(messageLevel >= logLevel)) { return; }
        Console.WriteLine($"{message}");
    }

}
