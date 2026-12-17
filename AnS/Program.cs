using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var list = new DoublyLinkedList();
bool running = true;

while (running)
{
    Console.WriteLine("""

        === Doubly Linked List Menu ===
        1. Create new random list
        2. Print forward
        3. Print backward
        4. Search for first occurrence
        5. Insert after a value
        6. Delete at position (0-based index)
        0. Exit
        """);
    Console.Write("Select an option: ");

    switch (Console.ReadLine()?.Trim())
    {
        case "1":
            CreateList(list);
            break;

        case "2":
            Console.WriteLine("Forward:");
            list.Print(reverse: false);
            break;

        case "3":
            Console.WriteLine("Backward:");
            list.Print(reverse: true);
            break;

        case "4":
            Console.Write("Enter value to search: ");
            if (int.TryParse(Console.ReadLine(), out int searchVal))
            {
                var (foundNode, foundIndex) = list.FindFirst(searchVal);
                Console.WriteLine(foundNode is not null
                    ? $"Found {searchVal} at index {foundIndex}."
                    : $"Element {searchVal} not found (or list is empty).");
            }
            else
            {
                Console.WriteLine("Invalid integer.");
            }
            break;

        case "5":
            Console.Write("Enter target value and new value (separated by space): ");
            var insertParts = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (insertParts is [var targetStr, var newStr] &&
                int.TryParse(targetStr, out int targetVal) &&
                int.TryParse(newStr, out int newVal))
            {
                bool inserted = list.InsertAfter(targetVal, newVal);
                Console.WriteLine(inserted
                    ? $"Inserted {newVal} after {targetVal}."
                    : $"Target {targetVal} not found (or list is empty).");
            }
            else
            {
                Console.WriteLine("Invalid input. Expected two integers separated by a space.");
            }
            break;

        case "6":
            if (list.IsEmpty)
            {
                Console.WriteLine("List is empty.");
                break;
            }

            Console.Write($"Enter index to delete (0 to {list.Count - 1}): ");
            if (int.TryParse(Console.ReadLine(), out int deleteIndex))
            {
                bool removed = list.RemoveAt(deleteIndex);
                Console.WriteLine(removed
                    ? $"Removed element at index {deleteIndex}."
                    : "Index out of range.");
            }
            else
            {
                Console.WriteLine("Invalid index.");
            }
            break;

        case "0":
            running = false;
            Console.WriteLine("Goodbye!");
            break;

        default:
            Console.WriteLine("Unknown option. Try again.");
            break;
    }
}

static void CreateList(DoublyLinkedList list)
{
    Console.Write("Enter number of elements: ");
    if (!int.TryParse(Console.ReadLine(), out int count) || count < 0)
    {
        Console.WriteLine("Invalid count.");
        return;
    }

    Console.Write("Enter min and max range separated by space (e.g., -10 50): ");
    var rangeParts = Console.ReadLine()?.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (rangeParts is not [var minStr, var maxStr] ||
        !int.TryParse(minStr, out int min) ||
        !int.TryParse(maxStr, out int max))
    {
        Console.WriteLine("Invalid range format.");
        return;
    }

    if (min > max) (min, max) = (max, min);

    list.Clear();
    for (int i = 0; i < count; i++)
    {
        list.AddLast(Random.Shared.Next(min, max + 1));
    }

    Console.WriteLine($"Created list with {count} elements.");
}

public sealed class Node(int value)
{
    public int Value { get; set; } = value;
    public Node? Prev { get; set; }
    public Node? Next { get; set; }
}

public sealed class DoublyLinkedList
{
    public Node? Head { get; private set; }
    public Node? Tail { get; private set; }
    public int Count { get; private set; }

    public bool IsEmpty => Head is null;

    public void AddLast(int value)
    {
        var newNode = new Node(value);

        if (IsEmpty)
        {
            Head = Tail = newNode;
        }
        else
        {
            Tail!.Next = newNode;
            newNode.Prev = Tail;
            Tail = newNode;
        }

        Count++;
    }

    public void Print(bool reverse = false)
    {
        if (IsEmpty)
        {
            Console.WriteLine("[List is empty]");
            return;
        }

        var current = reverse ? Tail : Head;
        var separator = reverse ? " <- " : " -> ";

        while (current is not null)
        {
            Console.Write(current.Value);
            current = reverse ? current.Prev : current.Next;
            if (current is not null) Console.Write(separator);
        }

        Console.WriteLine();
    }

    public (Node? Node, int Index) FindFirst(int value)
    {
        var current = Head;
        int index = 0;

        while (current is not null)
        {
            if (current.Value == value)
                return (current, index);

            current = current.Next;
            index++;
        }

        return (null, -1);
    }

    public bool InsertAfter(int targetValue, int newValue)
    {
        if (IsEmpty) return false;

        var (targetNode, _) = FindFirst(targetValue);
        if (targetNode is null) return false;

        var newNode = new Node(newValue)
        {
            Prev = targetNode,
            Next = targetNode.Next
        };

        if (targetNode.Next is not null)
            targetNode.Next.Prev = newNode;
        else
            Tail = newNode;

        targetNode.Next = newNode;
        Count++;
        return true;
    }

    public bool RemoveAt(int index)
    {
        if (IsEmpty || index < 0 || index >= Count)
            return false;

        Node? target;

        if (index < Count / 2)
        {
            target = Head;
            for (int i = 0; i < index; i++)
                target = target!.Next;
        }
        else
        {
            target = Tail;
            for (int i = Count - 1; i > index; i--)
                target = target!.Prev;
        }

        if (target!.Prev is not null)
            target.Prev.Next = target.Next;
        else
            Head = target.Next;

        if (target.Next is not null)
            target.Next.Prev = target.Prev;
        else
            Tail = target.Prev;

        Count--;
        return true;
    }
    public void Clear()
    {
        Head = Tail = null;
        Count = 0;
    }
}
