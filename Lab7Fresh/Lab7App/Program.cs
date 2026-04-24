using LinkedListLib;

/// <summary>
/// Консольний застосунок для демонстрації роботи двоспрямованого списку (варіант 9).
/// Тип елементів: double. Спосіб додавання: до початку.
/// </summary>
class Program
{
    /// <summary>Точка входу в програму.</summary>
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // ── Створення та наповнення списку ──
        DoublyLinkedList list1 = new DoublyLinkedList();

        double[] values = { 3.5, 7.2, 1.8, 9.4, 4.6, 2.1, 8.3, 5.0 };
        Console.WriteLine("Додаємо елементи до початку (list1):");
        foreach (double v in values)
            list1.AddToFront(v);

        Console.WriteLine($"list1: {list1}");
        Console.WriteLine($"Кількість елементів: {list1.Count}\n");

        // ── Індексування ──
        Console.WriteLine("── Доступ за індексом ──");
        Console.WriteLine($"  list1[0] = {list1[0]}");
        Console.WriteLine($"  list1[3] = {list1[3]}");
        Console.WriteLine($"  list1[{list1.Count - 1}] = {list1[list1.Count - 1]}\n");

        // ── foreach ──
        Console.WriteLine("── Обхід foreach ──");
        Console.Write("  Елементи: ");
        foreach (double val in list1)
            Console.Write($"{val}  ");
        Console.WriteLine("\n");

        // ── Операція 1 ──
        Console.WriteLine("── Операція 1: перший елемент < середнього ──");
        double avg = list1.Average();
        Console.WriteLine($"  Середнє значення: {avg:F4}");
        int firstLessIdx = list1.FindFirstLessThanAverage();
        if (firstLessIdx >= 0)
            Console.WriteLine($"  Перше входження: індекс {firstLessIdx}, значення {list1[firstLessIdx]}");
        else
            Console.WriteLine("  Не знайдено.");
        Console.WriteLine();

        // ── Операція 2 ──
        Console.WriteLine("── Операція 2: сума елементів після максимального ──");
        double sumAfterMax = list1.SumAfterMax();
        Console.WriteLine($"  Сума: {sumAfterMax:F4}\n");

        // ── Операція 3 ──
        Console.WriteLine("── Операція 3: новий список із елементів > порогового ──");
        Console.Write("  Введіть порогове значення: ");
        double threshold = double.Parse(Console.ReadLine()!.Replace(',', '.'),
            System.Globalization.CultureInfo.InvariantCulture);
        DoublyLinkedList list2 = list1.GetListGreaterThan(threshold);
        Console.WriteLine($"  Новий список: {list2}");
        Console.WriteLine($"  Кількість: {list2.Count}\n");

        // ── Операція 4 ──
        Console.WriteLine("── Операція 4: видалення елементів до максимального ──");
        DoublyLinkedList list3 = new DoublyLinkedList();
        foreach (double v in values)
            list3.AddToFront(v);
        Console.WriteLine($"  До операції:    {list3}");
        list3.RemoveBeforeMax();
        Console.WriteLine($"  Після операції: {list3}\n");

        // ── Видалення за номером ──
        Console.WriteLine("── Видалення елемента за номером ──");
        Console.WriteLine($"  list1 до:    {list1}");
        list1.RemoveAt(2);
        Console.WriteLine($"  list1 після RemoveAt(2): {list1}\n");
    }
}