namespace SingletonPattern;

public class Singleton
{
    public DateTime CreatedAt { get; }

    private Singleton() => CreatedAt = DateTime.Now;

    private static readonly Lazy<Singleton> Lazy = new(() => new Singleton());

    public static Singleton GetInstance() => Lazy.Value;
}

//public class Singleton
//{
//    public static DateTime SomeValue => DateTime.Now;

//    private static volatile Singleton _instance = new();

//    public DateTime CreatedAt { get; }

//    private Singleton() => CreatedAt = DateTime.Now;

//    public static Singleton GetInstance() => _instance;
//}


//public class Singleton
//{
//    private static volatile Singleton _instance;

//    private static object padLock = new object();

//    public DateTime CreatedAt { get; }

//    private Singleton() => CreatedAt = DateTime.Now;

//    public static Singleton GetInstance()
//    {
//        if(_instance != null) 
//            return _instance;

//        lock (padLock)
//        {
//            if (_instance == null)
//            {
//                Thread.Sleep(100);
//                _instance = new Singleton();
//            }
//        }

//        return _instance;
//    }
//}

//public class Singleton
//{
//    private static Singleton _instance;

//    private static object padLock = new object();

//    public DateTime CreatedAt { get; }

//    private Singleton() => CreatedAt = DateTime.Now;

//    public static Singleton GetInstance()
//    {
//        lock (padLock)
//        {
//            if (_instance == null)
//            {
//                Thread.Sleep(100);
//                _instance = new Singleton();
//            }
//        }

//        return _instance;
//    }
//}

// public class Singleton
// {
//     private static Singleton _instance;
//
//     public DateTime CreatedAt { get; }
//
//     private Singleton() => CreatedAt = DateTime.Now;
//
//     public static Singleton GetInstance()
//     {
//         if (_instance == null) 
//             _instance = new Singleton();
//
//         return _instance;
//     }
// }