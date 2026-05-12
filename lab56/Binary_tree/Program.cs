using System;
using System.Collections.Generic;
using System.Diagnostics;

// клас вузла 
class Node
{
    public int val;        // значення вузла
    public Node left;      // лівий 
    public Node right;     // правий 

    // конструктор
    public Node(int v)
    {
        val = v;
        left = null;
        right = null;
    }
}

class Program
{
    //  ДОДАВАННЯ В ДЕРЕВО
    static Node Insert(Node root, int val)
    {
        // якщо дерево пусте — створюємо новий вузол
        if (root == null) return new Node(val);

        // якщо  менше — йдемо вліво
        if (val < root.val)
            root.left = Insert(root.left, val);

        // якщо більше або рівне — вправо
        else
            root.right = Insert(root.right, val);

        return root; // повертаємо корінь
    }

    // ПОШУК 
    static bool Search(Node root, int val)
    {
        //  не знайшли
        if (root == null) return false;

        // якщо знайшли значення
        if (root.val == val) return true;

        // шукаємо в лівому 
        if (val < root.val)
            return Search(root.left, val);

        //інакше в правому піддереві
        else
            return Search(root.right, val);
    }

    //  КІЛЬКІСТЬ ВУЗЛІВ 
    static int Count(Node root)
    {
        if (root == null) return 0;

        // 1 (цей вузол) + ліво + право
        return 1 + Count(root.left) + Count(root.right);
    }

    //  ВИСОТА ДЕРЕВА 
    static int Height(Node root)
    {
        if (root == null) return 0;

        // беремо максимум з  гілок
        return 1 + Math.Max(Height(root.left), Height(root.right));
    }

    //  СУМА ЗНАЧЕНЬ ВСІХ ВУЗЛІВ 
    static int Sum(Node root)
    {
        if (root == null) return 0;

        // значення + ліва частина + права частина
        return root.val + Sum(root.left) + Sum(root.right);
    }

    //  ОБХОДИ 
    // симетричний 
    static void InOrder(Node r)
    {
        if (r == null) return;
        InOrder(r.left);
        Console.Write(r.val + " ");
        InOrder(r.right);
    }
    // прямий
    static void PreOrder(Node r)
    {
        if (r == null) return;
        Console.Write(r.val + " ");
        PreOrder(r.left);
        PreOrder(r.right);
    }
    // зворотний
    static void PostOrder(Node r)
    {
        if (r == null) return;
        PostOrder(r.left);
        PostOrder(r.right);
        Console.Write(r.val + " ");
    }

    //  ОБХІД В ШИРИНУ 
    static void BFS(Node root)
    {
        if (root == null) return;
        // черга (FIFO)
        Queue<Node> q = new Queue<Node>();
        q.Enqueue(root); // додаємо корінь

        while (q.Count > 0)
        {
            Node cur = q.Dequeue(); // беремо перший
            Console.Write(cur.val + " ");

            // додаємо дітей у чергу
            if (cur.left != null) q.Enqueue(cur.left);
            if (cur.right != null) q.Enqueue(cur.right);
        }
    }

    //  ВИВІД ДЕРЕВА 
    static void Print(Node root, int space = 0)
    {
        if (root == null) return;
        space += 3;

        //  праве піддерево 
        Print(root.right, space);

        // відступи
        Console.WriteLine();
        for (int i = 3; i < space; i++) Console.Write(" ");

        // вивід значення
        Console.WriteLine(root.val);

        // потім ліве піддерево
        Print(root.left, space);
    }

    static void Main()
    {
        Random r = new Random();
        int[] sizes = { 100, 1000, 5000 };

        foreach (int n in sizes)
        {
            double bi = 0, bs = 0, si = 0, ss = 0;

            Console.WriteLine("\nРозмір: " + n);

            for (int k = 0; k < 3; k++)
            {
                Node root = null;
                SortedSet<int> set = new SortedSet<int>();
                int[] a = new int[n];

                // заповнення масиву
                for (int i = 0; i < n; i++)
                    a[i] = r.Next(10000);

                Stopwatch sw = new Stopwatch();

                // BST вставка
                sw.Start();
                foreach (int x in a) root = Insert(root, x);
                sw.Stop();
                bi += sw.Elapsed.TotalMilliseconds;

                // BST пошук
                sw.Restart();
                foreach (int x in a) Search(root, x);
                sw.Stop();
                bs += sw.Elapsed.TotalMilliseconds;

                // SortedSet вставка
                sw.Restart();
                foreach (int x in a) set.Add(x);
                sw.Stop();
                si += sw.Elapsed.TotalMilliseconds;

                // SortedSet пошук
                sw.Restart();
                foreach (int x in a) set.Contains(x);
                sw.Stop();
                ss += sw.Elapsed.TotalMilliseconds;
            }

            // вивід одразу для таблиці
            Console.WriteLine("BST вставка: " + (bi / 3));
            Console.WriteLine("BST пошук: " + (bs / 3));
            Console.WriteLine("Set вставка: " + (si / 3));
            Console.WriteLine("Set пошук: " + (ss / 3));
        }
        //  ДЕМОНСТРАЦІЯ 
        Node demo = null;
        // приклад даних
        int[] d = { 50, 30, 70, 20, 40, 60, 80 };

        // будуємо дерево
        foreach (int x in d)
            demo = Insert(demo, x);

        Console.WriteLine("\nДерево:");
        Print(demo);

        Console.WriteLine("\nInOrder:");
        InOrder(demo);

        Console.WriteLine("\nPreOrder:");
        PreOrder(demo);

        Console.WriteLine("\nPostOrder:");
        PostOrder(demo);

        Console.WriteLine("\nBFS:");
        BFS(demo);

        // додаткові результати
        Console.WriteLine("\nСума: " + Sum(demo));
        Console.WriteLine("К-сть: " + Count(demo));
        Console.WriteLine("Висота: " + Height(demo));
    }
}