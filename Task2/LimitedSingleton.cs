using System;
using System.Collections.Generic;
using System.Reflection;

public class LimitedSingleton<T> where T : class
{
    private static readonly List<T> instances_ = new List<T>();
    private static readonly int maxCount_ = 3;
    private static int currentIndex_ = 0;
    private static readonly object lockObj_ = new object();

    protected LimitedSingleton() { }

    private static T CreateInstance()
    {
        ConstructorInfo cInfo = typeof(T).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic,
            null,
            Type.EmptyTypes,
            null);
        return (T)cInfo.Invoke(null);
    }

    public static T GetInstance()
    {
        lock (lockObj_)
        {
            if (instances_.Count < maxCount_)
            {
                T newInstance = CreateInstance();
                instances_.Add(newInstance);
                return newInstance;
            }

            T existingInstance = instances_[currentIndex_];
            currentIndex_ = (currentIndex_ + 1) % maxCount_;
            return existingInstance;
        }
    }
}