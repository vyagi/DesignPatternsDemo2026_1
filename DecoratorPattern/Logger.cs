using System.Text;

namespace DecoratorPattern;

public interface ILogger
{
    string Log(string message);
}

public class SimpleLogger : ILogger
{
    public string Log(string message) => $"Information: {message}";
}

public class TimestampingLogger : ILogger
{
    private readonly ILogger _logger;

    public TimestampingLogger(ILogger logger) => _logger = logger;

    public string Log(string message) => $"{DateTime.Now:yyyyMMddTHH:mm:ss} {_logger.Log(message)}";
}

public class EncryptingLogger : ILogger
{
    private readonly ILogger _logger;
    
    public EncryptingLogger(ILogger logger) => _logger = logger;
    
    public string Log(string message) => Convert.ToBase64String(Encoding.UTF8.GetBytes(_logger.Log(message)));
}


public class CompressingLogger : ILogger
{
    private readonly ILogger _logger;

    public CompressingLogger(ILogger logger) => _logger = logger;

    public string Log(string message) => message.Substring(0,5);
}

//public class Logger
//{
//    public virtual string Log(string message) => $"Information: {message}";
//}

//public class TimestampingLogger : Logger
//{
//    public override string Log(string message) => $"{DateTime.Now}: {base.Log(message)}";
//}

//public class EncryptingLogger : Logger
//{
//    public override string Log(string message) => Convert.ToBase64String(Encoding.UTF8.GetBytes(base.Log(message)));
//}

//public class EncryptingTimestampingLogger : Logger
//{
//    public override string Log(string message) => Convert.ToBase64String(Encoding.UTF8.GetBytes($"{DateTime.Now}: {base.Log(message)}"));
//}

//public class TimestampingEncryptingLogger : Logger
//{
//    public override string Log(string message) => Convert.ToBase64String(Encoding.UTF8.GetBytes($"{DateTime.Now}: {base.Log(message)}"));//TODO
//}
