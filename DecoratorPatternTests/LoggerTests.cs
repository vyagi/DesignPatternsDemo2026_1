using DecoratorPattern;
using FluentAssertions;

namespace DecoratorPatternTests;

public class LoggerTests
{
    [Fact]
    public void Test1()
    {
        var logger = new SimpleLogger();
        logger.Log("Hello world").Should().Be("Information: Hello world");
    }

    [Fact]
    public void Test2()
    {
        var logger = new TimestampingLogger(new SimpleLogger());
        logger.Log("Hello world").Should().StartWith("20260309");
        logger.Log("Hello world").Should().EndWith("Information: Hello world");
    }

    [Fact]
    public void Test3()
    {
        var logger = new EncryptingLogger(new SimpleLogger());
        logger.Log("Hello world").Should().NotContain("Information: Hello world");
    }

    [Fact]
    public void Test4()
    {
        var logger = new EncryptingLogger(new TimestampingLogger(new SimpleLogger()));
        //tests
    }

    [Fact]
    public void Test5()
    {
        var logger = new TimestampingLogger(new EncryptingLogger(new SimpleLogger()));
        //tests
    }

    [Fact]
    public void Test6()
    {
        var logger = new CompressingLogger(new TimestampingLogger(new EncryptingLogger(new SimpleLogger())));
        //tests
    }
}
