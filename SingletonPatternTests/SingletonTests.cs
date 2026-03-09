using FluentAssertions;
using SingletonPattern;

namespace SingletonPatternTests;

public class SingletonTests
{
    [Fact]
    public void Test1()
    {
        var singleton1 = Singleton.GetInstance();
        var singleton2 = Singleton.GetInstance();

        singleton1.CreatedAt.Should().Be(singleton2.CreatedAt);
    }

    [Fact]
    public void Test2()
    {
        Singleton s1 = null;
        Singleton s2 = null;

        Task task1 = Task.Factory.StartNew(() => s1 = Singleton.GetInstance());
        Task task2 = Task.Factory.StartNew(() => s2 = Singleton.GetInstance());

        Task.WaitAll(task1, task2);

        s1.CreatedAt.Should().Be(s2.CreatedAt);
    }

    [Fact]
    public void Test3()
    {
        var date = Singleton.SomeValue;
        Thread.Sleep(500);
        var s = Singleton.GetInstance();

        s.CreatedAt.Should().BeCloseTo(date, TimeSpan.FromMilliseconds(100));
    }
}