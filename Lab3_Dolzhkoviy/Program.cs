using System;
using System.Collections.Generic;

class Node
{
    public int Data;
    public Node Next;
    public Node(int data) { Data = data; Next = null; }
}

class Queue
{
    private Node front, rear;

    public Queue() { front = rear = null; }

    public void Enqueue(int value)
    {
        Node temp = new Node(value);
        if (rear == null) front = rear = temp;
        else { rear.Next = temp; rear = temp; }
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[ENQUEUE] Додано {value} у чергу");
        Console.ResetColor();
        Print();
    }

    public int? Dequeue()
    {
        if (front == null) return null;
        int value = front.Data;
        front = front.Next;
        if (front == null) rear = null;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[DEQUEUE] Видалено {value} з черги");
        Console.ResetColor();
        Print();
        return value;
    }

    public bool IsEmpty() => front == null;

    public void Print()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write(" Поточна черга: ");
        Node temp = front;
        if (temp == null) Console.Write("[порожня]");
        while (temp != null)
        {
            Console.Write($"[{temp.Data}] -> ");
            temp = temp.Next;
        }
        Console.WriteLine("null");
        Console.ResetColor();
    }

    public void Rearrange()
    {
        Queue negatives = new Queue();
        Queue positives = new Queue();

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=== Початок перебудови ===");
        Console.ResetColor();

        while (!IsEmpty())
        {
            int val = Dequeue().Value;
            if (val < 0)
            {
                Console.WriteLine($"   {val} → у чергу негативних");
                negatives.Enqueue(val);
            }
            else
            {
                Console.WriteLine($"   {val} → у чергу позитивних");
                positives.Enqueue(val);
            }
        }

        while (!negatives.IsEmpty()) Enqueue(negatives.Dequeue().Value);
        while (!positives.IsEmpty()) Enqueue(positives.Dequeue().Value);

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== Перебудова завершена ===\n");
        Console.ResetColor();
    }
}

class Stack
{
    private Node top;

    public Stack() { top = null; }

    public void Push(int value)
    {
        Node temp = new Node(value);
        temp.Next = top;
        top = temp;
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"[PUSH] Додаємо {value} у стек");
        Console.ResetColor();
        Print();
    }

    public int? Pop()
    {
        if (IsEmpty()) return null;
        int value = top.Data;
        top = top.Next;
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"[POP] Видаляємо {value} зі стеку");
        Console.ResetColor();
        Print();
        return value;
    }

    public bool IsEmpty() => top == null;

    public void Print()
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(" Поточний стан стеку:");
        Node temp = top;
        if (temp == null) Console.WriteLine("   [порожній]");
        while (temp != null)
        {
            Console.WriteLine("   ┌───────┐");
            Console.WriteLine($"   │ {temp.Data,5} │");
            Console.WriteLine("   └───────┘");
            temp = temp.Next;
            if (temp != null) Console.WriteLine("      ↑");
        }
        Console.ResetColor();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n=== МЕНЮ ===");
            Console.ResetColor();
            Console.WriteLine("1. Завдання з ЧЕРГОЮ (негативні → позитивні)");
            Console.WriteLine("2. Завдання зі СТЕКОМ (залишити унікальні)");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");
            string choice = Console.ReadLine();

            if (choice == "0") break;
            else if (choice == "1") RunQueueTask();
            else if (choice == "2") RunStackTask();
            else Console.WriteLine("Невірний вибір!");
        }
    }

    static void RunQueueTask()
    {
        Console.Write("Введіть кількість елементів: ");
        int n = int.Parse(Console.ReadLine());
        Queue q = new Queue();
        Console.WriteLine("Введіть елементи:");
        for (int i = 0; i < n; i++) q.Enqueue(int.Parse(Console.ReadLine()));

        Console.WriteLine("\nПочаткова черга:");
        q.Print();
        q.Rearrange();
        Console.WriteLine("Результат:");
        q.Print();
    }

    static void RunStackTask()
    {
        Console.Write("Введіть кількість елементів: ");
        int n = int.Parse(Console.ReadLine());
        int[] arr = new int[n];
        Console.WriteLine("Введіть елементи:");
        for (int i = 0; i < n; i++) arr[i] = int.Parse(Console.ReadLine());

        Dictionary<int, int> freq = new Dictionary<int, int>();
        foreach (int x in arr) { if (!freq.ContainsKey(x)) freq[x] = 0; freq[x]++; }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=== Підрахунок входжень ===");
        Console.ResetColor();
        foreach (var kv in freq) Console.WriteLine($"Число {kv.Key} зустрічається {kv.Value} раз(и)");

        Stack st = new Stack();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=== Формування стеку ===");
        Console.ResetColor();

        foreach (int x in arr)
        {
            Console.WriteLine($"Перевіряємо {x}: зустрічається {freq[x]} раз(и)");
            if (freq[x] == 1) st.Push(x);
            else Console.WriteLine($"   → {x} повторюється, пропускаємо\n");
        }

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n=== Результат: унікальні числа у стеці ===");
        Console.ResetColor();
        st.Print();
    }
}
