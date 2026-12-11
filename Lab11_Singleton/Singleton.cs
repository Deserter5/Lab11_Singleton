using System;
using System.Reflection;

public class Singleton<T> where T : class
{
    private static readonly Lazy<T> instance_ = new Lazy<T>(CreateInstance);

    protected Singleton() { }

    private static T CreateInstance()
    {
        ConstructorInfo cInfo = typeof(T).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            Type.EmptyTypes,
            null);
        return (T)cInfo.Invoke(null);
    }

    public static T Instance
    {
        get
        {
            return instance_.Value;
        }
    }
}