using System.Collections;

namespace LinkedListLib;

/// <summary>
/// Двоспрямований список елементів типу <see cref="double"/>.
/// Підтримує додавання до початку, обхід foreach, індексування та видалення за номером.
/// </summary>
public class DoublyLinkedList : IEnumerable<double>
{
    /// <summary>Голова списку (перший елемент).</summary>
    private Node? _head;

    /// <summary>Хвіст списку (останній елемент).</summary>
    private Node? _tail;

    /// <summary>Кількість елементів у списку.</summary>
    public int Count { get; private set; }

    /// <summary>
    /// Ініціалізує порожній список.
    /// </summary>
    public DoublyLinkedList()
    {
        _head = null;
        _tail = null;
        Count = 0;
    }

    /// <summary>
    /// Додає новий елемент до початку списку.
    /// </summary>
    /// <param name="value">Значення, що додається.</param>
    public void AddToFront(double value)
    {
        Node newNode = new Node(value);

        if (_head == null)
        {
            _head = newNode;
            _tail = newNode;
        }
        else
        {
            newNode.Next = _head;
            _head.Prev = newNode;
            _head = newNode;
        }

        Count++;
    }

    /// <summary>
    /// Повертає значення елемента за його індексом (починаючи з 0).
    /// </summary>
    /// <param name="index">Індекс елемента.</param>
    /// <returns>Значення елемента.</returns>
    /// <exception cref="IndexOutOfRangeException">Якщо індекс виходить за межі списку.</exception>
    public double this[int index]
    {
        get
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException($"Індекс {index} виходить за межі списку (розмір: {Count}).");

            Node current = _head!;
            for (int i = 0; i < index; i++)
                current = current.Next!;

            return current.Value;
        }
    }

    /// <summary>
    /// Видаляє елемент за його номером (починаючи з 0).
    /// </summary>
    /// <param name="index">Номер елемента для видалення.</param>
    /// <exception cref="IndexOutOfRangeException">Якщо номер виходить за межі списку.</exception>
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= Count)
            throw new IndexOutOfRangeException($"Номер {index} виходить за межі списку (розмір: {Count}).");

        Node current = _head!;
        for (int i = 0; i < index; i++)
            current = current.Next!;

        if (current.Prev != null)
            current.Prev.Next = current.Next;
        else
            _head = current.Next;

        if (current.Next != null)
            current.Next.Prev = current.Prev;
        else
            _tail = current.Prev;

        Count--;
    }

    /// <summary>
    /// Реалізація <see cref="IEnumerable{T}"/> для підтримки foreach.
    /// </summary>
    public IEnumerator<double> GetEnumerator()
    {
        Node? current = _head;
        while (current != null)
        {
            yield return current.Value;
            current = current.Next;
        }
    }

    /// <summary>Нетипізований варіант GetEnumerator.</summary>
    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    /// <summary>
    /// Обчислює середнє значення елементів списку.
    /// </summary>
    /// <returns>Середнє арифметичне всіх елементів.</returns>
    /// <exception cref="InvalidOperationException">Якщо список порожній.</exception>
    public double Average()
    {
        if (Count == 0)
            throw new InvalidOperationException("Список порожній.");

        double sum = 0;
        foreach (double value in this)
            sum += value;

        return sum / Count;
    }

    /// <summary>
    /// Операція 1: Знаходить індекс першого елемента, меншого за середнє значення списку.
    /// </summary>
    /// <returns>Індекс першого елемента меншого за середнє, або -1 якщо не знайдено.</returns>
    public int FindFirstLessThanAverage()
    {
        if (Count == 0) return -1;

        double average = Average();
        int index = 0;

        foreach (double value in this)
        {
            if (value < average)
                return index;
            index++;
        }

        return -1;
    }

    /// <summary>
    /// Операція 2: Знаходить суму елементів, що розташовані після максимального елемента.
    /// </summary>
    /// <returns>Сума елементів після максимального.</returns>
    public double SumAfterMax()
    {
        if (Count == 0) return 0;

        int maxIndex = 0;
        double maxValue = this[0];

        for (int i = 1; i < Count; i++)
        {
            if (this[i] > maxValue)
            {
                maxValue = this[i];
                maxIndex = i;
            }
        }

        double sum = 0;
        for (int i = maxIndex + 1; i < Count; i++)
            sum += this[i];

        return sum;
    }

    /// <summary>
    /// Операція 3: Повертає новий список із елементів, що більші за задане значення.
    /// </summary>
    /// <param name="threshold">Порогове значення.</param>
    /// <returns>Новий список із відфільтрованих елементів.</returns>
    public DoublyLinkedList GetListGreaterThan(double threshold)
    {
        List<double> filtered = new List<double>();
        foreach (double value in this)
        {
            if (value > threshold)
                filtered.Add(value);
        }

        DoublyLinkedList result = new DoublyLinkedList();
        for (int i = filtered.Count - 1; i >= 0; i--)
            result.AddToFront(filtered[i]);

        return result;
    }

    /// <summary>
    /// Операція 4: Видаляє всі елементи, що розташовані до максимального елемента.
    /// </summary>
    public void RemoveBeforeMax()
    {
        if (Count == 0) return;

        int maxIndex = 0;
        double maxValue = this[0];

        for (int i = 1; i < Count; i++)
        {
            if (this[i] > maxValue)
            {
                maxValue = this[i];
                maxIndex = i;
            }
        }

        for (int i = 0; i < maxIndex; i++)
            RemoveAt(0);
    }

    /// <summary>
    /// Повертає рядкове представлення списку.
    /// </summary>
    public override string ToString()
    {
        if (Count == 0) return "[ ]";
        return "[ " + string.Join(" <-> ", this) + " ]";
    }
}
