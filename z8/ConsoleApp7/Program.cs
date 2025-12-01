using System;

public class MyArrayList<T>
{
    private T[] data;  // Массив элементов
    private int count; // Количество элементов

    // 1. Пустой массив
    public MyArrayList()
    {
        data = new T[10];
        count = 0;
    }

    // 2. Из массива
    public MyArrayList(T[] items)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));

        data = new T[items.Length];
        Array.Copy(items, data, items.Length);
        count = items.Length;
    }

    // 3. С указанной ёмкостью
    public MyArrayList(int capacity)
    {
        if (capacity < 0) throw new ArgumentException("Ёмкость не может быть отрицательной");

        data = new T[capacity];
        count = 0;
    }

    // 4. Добавить в конец
    public void Add(T item)
    {
        if (count >= data.Length)
        {
            int newSize = data.Length * 3 / 2 + 1;
            T[] newData = new T[newSize];
            Array.Copy(data, newData, count);
            data = newData;
        }

        data[count] = item;
        count++;
    }

    // 5. Добавить массив
    public void AddAll(T[] items)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));

        foreach (T item in items)
        {
            Add(item);
        }
    }

    // 6. Очистить
    public void Clear()
    {
        Array.Clear(data, 0, count);
        count = 0;
    }

    // 7. Содержит элемент
    public bool Contains(object obj)
    {
        for (int i = 0; i < count; i++)
        {
            if (Equals(data[i], obj)) return true;
        }
        return false;
    }

    // 8. Содержит все элементы
    public bool ContainsAll(T[] items)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));

        foreach (T item in items)
        {
            if (!Contains(item)) return false;
        }
        return true;
    }

    // 9. Пустой?
    public bool IsEmpty()
    {
        return count == 0;
    }

    // 10. Удалить элемент
    public bool Remove(object obj)
    {
        for (int i = 0; i < count; i++)
        {
            if (Equals(data[i], obj))
            {
                RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    // 11. Удалить все указанные
    public bool RemoveAll(T[] items)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));

        bool removed = false;
        foreach (T item in items)
        {
            while (Remove(item)) removed = true;
        }
        return removed;
    }

    // 12. Оставить только указанные
    public bool RetainAll(T[] items)
    {
        if (items == null) throw new ArgumentNullException(nameof(items));

        bool changed = false;
        for (int i = count - 1; i >= 0; i--)
        {
            if (Array.IndexOf(items, data[i]) == -1)
            {
                RemoveAt(i);
                changed = true;
            }
        }
        return changed;
    }

    // 13. Количество элементов
    public int Size()
    {
        return count;
    }

    // 14. В массив
    public T[] ToArray()
    {
        T[] result = new T[count];
        Array.Copy(data, result, count);
        return result;
    }

    // 15. В массив с указанным типом
    public T[] ToArray(T[] array)
    {
        if (array == null) return ToArray();

        if (array.Length < count) return ToArray();

        Array.Copy(data, array, count);
        if (array.Length > count) array[count] = default(T);

        return array;
    }

    // 16. Добавить по индексу
    public void Add(int index, T item)
    {
        if (index < 0 || index > count) throw new ArgumentOutOfRangeException(nameof(index));

        if (count >= data.Length)
        {
            int newSize = data.Length * 3 / 2 + 1;
            T[] newData = new T[newSize];
            Array.Copy(data, newData, count);
            data = newData;
        }

        // Сдвигаем элементы вправо
        for (int i = count; i > index; i--)
        {
            data[i] = data[i - 1];
        }

        data[index] = item;
        count++;
    }

    // 17. Добавить массив по индексу
    public void AddAll(int index, T[] items)
    {
        if (index < 0 || index > count) throw new ArgumentOutOfRangeException(nameof(index));
        if (items == null) throw new ArgumentNullException(nameof(items));

        foreach (T item in items)
        {
            Add(index, item);
            index++;
        }
    }

    // 18. Получить элемент
    public T Get(int index)
    {
        if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));
        return data[index];
    }

    // 19. Найти первый индекс
    public int IndexOf(object obj)
    {
        for (int i = 0; i < count; i++)
        {
            if (Equals(data[i], obj)) return i;
        }
        return -1;
    }

    // 20. Найти последний индекс
    public int LastIndexOf(object obj)
    {
        for (int i = count - 1; i >= 0; i--)
        {
            if (Equals(data[i], obj)) return i;
        }
        return -1;
    }

    // 21. Удалить по индексу
    public T Remove(int index)
    {
        if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));

        T removedItem = data[index];

        // Сдвигаем элементы влево
        for (int i = index; i < count - 1; i++)
        {
            data[i] = data[i + 1];
        }

        data[count - 1] = default(T);
        count--;

        return removedItem;
    }

    // 22. Заменить элемент
    public T Set(int index, T item)
    {
        if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));

        T oldItem = data[index];
        data[index] = item;
        return oldItem;
    }

    // 23. Получить часть списка
    public MyArrayList<T> SubList(int start, int end)
    {
        if (start < 0 || end > count || start > end)
            throw new ArgumentOutOfRangeException("Некорректный диапазон");

        MyArrayList<T> result = new MyArrayList<T>(end - start);
        for (int i = start; i < end; i++)
        {
            result.Add(data[i]);
        }
        return result;
    }

    // Вспомогательный метод для удаления по индексу
    private void RemoveAt(int index)
    {
        if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));

        for (int i = index; i < count - 1; i++)
        {
            data[i] = data[i + 1];
        }

        data[count - 1] = default(T);
        count--;
    }
}

// Пример использования
class Program
{
    static void Main()
    {
        // Создаем список
        var list = new MyArrayList<int>();

       
        list.Add(1);
        list.Add(2);
        list.Add(3);

        // Добавляем в середину
        list.Add(1, 10); 

        // Получаем элемент
        Console.WriteLine(list.Get(1)); // 10

        // Удаляем элемент
        list.Remove(2);

        // Проверяем размер
        Console.WriteLine("Количество: " + list.Size()); 
        Console.WriteLine("Пустой: " + list.IsEmpty());

        // Получаем массив
        int[] array = list.ToArray();
        foreach (int num in array)
        {
            Console.Write(num + " "); 
        }
    }
}