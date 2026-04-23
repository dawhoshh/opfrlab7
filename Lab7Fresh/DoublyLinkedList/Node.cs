namespace LinkedListLib;

/// <summary>
/// Вузол двоспрямованого списку, що зберігає значення типу <see cref="double"/>.
/// </summary>
public class Node
{
    /// <summary>Значення вузла.</summary>
    public double Value { get; set; }

    /// <summary>Посилання на наступний вузол.</summary>
    public Node? Next { get; set; }

    /// <summary>Посилання на попередній вузол.</summary>
    public Node? Prev { get; set; }

    /// <summary>
    /// Ініціалізує новий вузол із заданим значенням.
    /// </summary>
    /// <param name="value">Значення вузла.</param>
    public Node(double value)
    {
        Value = value;
        Next = null;
        Prev = null;
    }
}
