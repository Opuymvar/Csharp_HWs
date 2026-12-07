using System;

public class  MyList<T>
{
    public T[] _buffer;
    public int _size;
    public int _capacity;

    public MyList()
    {
        _capacity = 4;
        _buffer = new T[_capacity];
        _size = 0;
    }

    public MyList(int cap)
    {
        if (cap < 0)
        {
            Console.WriteLine("отрицательное");
            cap = 4;
        }

        _capacity = cap;
        _buffer = new T[_capacity];
        _size = 0;
    }


    public int Size
    {
        get { return _size; }
    }


    public int Capacity
    {
        get { return _capacity; }
        set
        {
            if (value < _size)
            {
                Console.WriteLine("Capacity cannot be less than the current size.");
                return;
            }
            if (value == _capacity)
            {
                return;
            }

            T[] newBuffer = new T[value];

            for (int i = 0; i < _size; i++)
            {
                newBuffer[i] = _buffer[i];
            }

            _buffer = newBuffer;
            _capacity = value;
        }
    }

    public void Add(T el)
    {
        if (_size == _capacity)
        {
            Capacity = (Capacity + 1 ) * 2;
        }
        _buffer[_size] = el;
        _size++;
    }

    public void Erase(int idx)
    {
        if (idx < 0 || idx >= _size)
        {
            Console.WriteLine("Index is out of range.");
            return;
        }
        for (int i = idx; i < _size - 1; i++)
        {
            _buffer[i] = _buffer[i + 1];
        }
        _buffer[_size - 1] = default;
        _size--;
    }


    public T this[int idx]
    {
        get
        {
            if (idx < 0 || idx >= _size)
            {
                Console.WriteLine("Неверный индекс");
                return default!;
            }

            return _buffer[idx];
        }

        set
        {
            if (idx < 0 || idx >= _size)
            {
                Console.WriteLine("Неверный индекс");
                return;
            }

            _buffer[idx] = value;
        }
    }

}
public class Program
{
    public static void Main(string[] args)
    {
        MyList<int> list = new MyList<int>();
        list.Add(10);
        list.Add(20);
        list.Add(30);
        list.Add(40);
        list.Add(50);
        Console.WriteLine("Size: " + list.Size); 
        Console.WriteLine("Capacity: " + list.Capacity); 
        list.Erase(2); 
        Console.WriteLine("Size after erase: " + list.Size);

        list[0] = 100;

        for (int i = 0; i < list.Size; i++)
        {
            Console.WriteLine(list[i]);
        }
    }
}
