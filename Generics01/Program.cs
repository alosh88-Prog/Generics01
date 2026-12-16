//q1 a generic class is a class that works with different data types using a type parameter < t >
//    1.code reusability.
//2.type safety.
//3.reduce code duplication





//q2 using System;

//class Container<T>
//{
//    T item;

//    public void Add(T value)
//    {
//        item = value;
//    }

//    public T Get()
//    {
//        return item;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Container<int> c = new Container<int>();

//        c.Add(10);

//        Console.WriteLine(c.Get());
//    }
//}




//q3 
//    using System;

//class Pair<TKey, TValue>
//{
//    public TKey Key;
//    public TValue Value;

//    public Pair(TKey key, TValue value)
//    {
//        Key = key;
//        Value = value;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Pair<int, string> p = new Pair<int, string>(1, "Ahmed");

//        Console.WriteLine(p.Key);
//        Console.WriteLine(p.Value);
//    }
//}



//q4
//using System;

//class Program
//{
//    static void Swap<T>(ref T a, ref T b)
//    {
//        T temp = a;
//        a = b;
//        b = temp;
//    }

//    static void Main()
//    {
//        int x = 10;
//        int y = 20;

//        Swap(ref x, ref y);

//        Console.WriteLine(x);
//        Console.WriteLine(y);
//    }
//}




//q5
//using System;

//class Program
//{
//    static T FindMax<T>(T a, T b) where T : IComparable<T>
//    {
//        if (a.CompareTo(b) > 0)
//            return a;
//        else
//            return b;
//    }

//    static void Main()
//    {
//        Console.WriteLine(FindMax(10, 20));
//        Console.WriteLine(FindMax(5.5, 2.5));
//    }
//}



//q6
//using System;

//interface IRepository<T>
//{
//    void Add(T item);
//    T Get(int id);
//}

//class Repository : IRepository<string>
//{
//    public void Add(string item)
//    {
//        Console.WriteLine("Added: " + item);
//    }

//    public string Get(int id)
//    {
//        return "Ahmed";
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Repository repo = new Repository();

//        repo.Add("Ali");

//        Console.WriteLine(repo.Get(1));
//    }
//}





//q7 
//    using System;

//class Test<T> where T : struct
//{
//    public T Value;
//}

//class Program
//{
//    static void Main()
//    {
//        Test<int> t = new Test<int>();

//        t.Value = 100;

//        Console.WriteLine(t.Value);
//    }
//}




//q8
//    using System;

//class Test<T> where T : class
//{
//    public T Value;
//}

//class Program
//{
//    static void Main()
//    {
//        Test<string> t = new Test<string>();

//        t.Value = "Hello";

//        Console.WriteLine(t.Value);
//    }
//}




//q9
//    using System;

//class Test<T> where T : new()
//{
//    public T Create()
//    {
//        return new T();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Test<string> t = new Test<string>();

//        string s = t.Create();

//        Console.WriteLine(s == null ? "Null" : s);
//    }
//}




//q10
//    using System;

//interface IPrintable
//{
//    void Print();
//}

//class MyClass : IPrintable
//{
//    public void Print()
//    {
//        Console.WriteLine("Hello");
//    }
//}

//class Test<T> where T : IPrintable
//{
//    public void Show(T obj)
//    {
//        obj.Print();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Test<MyClass> t = new Test<MyClass>();

//        MyClass obj = new MyClass();

//        t.Show(obj);
//    }
//}




//q11
//    using System;

//class Animal
//{
//    public void Eat()
//    {
//        Console.WriteLine("Eating");
//    }
//}

//class Dog : Animal
//{
//}

//class Test<T> where T : Animal
//{
//    public void Show(T obj)
//    {
//        obj.Eat();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Test<Dog> t = new Test<Dog>();

//        Dog d = new Dog();

//        t.Show(d);
//    }
//}



//q12
//    using System;

//interface IPrintable
//{
//    void Print();
//}

//class Animal
//{
//}

//class Dog : Animal, IPrintable
//{
//    public void Print()
//    {
//        Console.WriteLine("Dog");
//    }
//}

//class Test<T> where T : Animal, IPrintable, new()
//{
//    public void Show()
//    {
//        T obj = new T();
//        obj.Print();
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Test<Dog> t = new Test<Dog>();

//        t.Show();
//    }
//}




//q13
//    using System;

//class Program
//{
//    static void Main()
//    {
//        int x = default(int);

//        bool b = default(bool);

//        string s = default(string);

//        Console.WriteLine(x);
//        Console.WriteLine(b);
//        Console.WriteLine(s == null);
//    }
//}




//q14
//    using System;
//using System.Collections.Generic;

//class SafeList<T>
//{
//    List<T> items = new List<T>();

//    public void Add(T item)
//    {
//        items.Add(item);
//    }

//    public T Get(int index)
//    {
//        if (index < 0 || index >= items.Count)
//            return default(T);

//        return items[index];
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        SafeList<int> list = new SafeList<int>();

//        list.Add(10);
//        list.Add(20);
//        list.Add(30);

//        Console.WriteLine(list.Get(0));
//        Console.WriteLine(list.Get(5));
//    }
//}




//q15
//    using System;
//using System.Collections.Generic;

//class Program
//{
//    static void Main()
//    {
//        IEnumerable<string> names = new List<string>();

//        IEnumerable<object> objects = names;

//        Console.WriteLine("Covariance Example");
//    }
//}



//q16
//    using System;

//class Program
//{
//    static void Main()
//    {
//        Action<object> action = x =>
//        {
//            Console.WriteLine(x);
//        };

//        Action<string> strAction = action;

//        strAction("Hello");
//    }
//}
   


//q17

//Covariance       Contravariance
//Uses out	       Uses in
//Derived to Base	   Base to Derived
//IEnumerable	       Action




//q18
//    using System;

//class Counter<T>
//{
//    public static int Count = 0;
//}

//class Program
//{
//    static void Main()
//    {
//        Counter<int>.Count = 5;

//        Counter<string>.Count = 10;

//        Console.WriteLine(Counter<int>.Count);

//        Console.WriteLine(Counter<string>.Count);
//    }
//}





//q19
//    using System;

//class Base<T>
//{
//    public T Value;
//}

//class Child : Base<int>
//{
//}

//class Program
//{
//    static void Main()
//    {
//        Child c = new Child();

//        c.Value = 100;

//        Console.WriteLine(c.Value);
//    }
//}





//q20
//    using System;
//using System.Collections.Generic;

//class Cache<TKey, TValue> where TKey : notnull
//{
//    Dictionary<TKey, (TValue Value, DateTime Expiration)> items
//        = new Dictionary<TKey, (TValue, DateTime)>();

//    public void Add(TKey key, TValue value, TimeSpan duration)
//    {
//        items[key] = (value, DateTime.Now + duration);
//    }

//    public TValue Get(TKey key)
//    {
//        if (!items.ContainsKey(key))
//            return default(TValue);

//        var item = items[key];

//        if (DateTime.Now > item.Expiration)
//        {
//            items.Remove(key);
//            return default(TValue);
//        }

//        return item.Value;
//    }

//    public void Remove(TKey key)
//    {
//        items.Remove(key);
//    }

//    public bool Contains(TKey key)
//    {
//        if (!items.ContainsKey(key))
//            return false;

//        if (DateTime.Now > items[key].Expiration)
//        {
//            items.Remove(key);
//            return false;
//        }

//        return true;
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        Cache<int, string> cache = new Cache<int, string>();

//        cache.Add(1, "Ahmed", TimeSpan.FromMinutes(5));

//        Console.WriteLine(cache.Get(1));

//        Console.WriteLine(cache.Contains(1));

//        cache.Remove(1);

//        Console.WriteLine(cache.Contains(1));
//    }
//}