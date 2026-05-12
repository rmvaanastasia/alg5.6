using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace GraphProject
{
    class Graph
    {
        // Список суміжності
        private Dictionary<int, List<int>> adjacencyList;

        public Graph()
        {
            // Створення порожнього словника
            adjacencyList = new Dictionary<int, List<int>>();
        }

        //  додавання вершини
        public void AddVertex(int vertex)
        {
            // Якщо вершини ще немає
            if (!adjacencyList.ContainsKey(vertex))
            {
                // Додаємо вершину
                adjacencyList[vertex] = new List<int>();
            }
        }

        //  додавання ребра
        public void AddEdge(int initial, int final)
        {
            AddVertex(initial); //початкова вершина
            AddVertex(final); //кінцева вершина

            // Якщо ребра ще немає
            if (!adjacencyList[initial].Contains(final))
            {
                // Додаємо ребро initial -> final
                adjacencyList[initial].Add(final);

                // Додаємо ребро final -> initial
                adjacencyList[final].Add(initial);
            }
        }

        // Метод BFS
        public void BFS(int start)
        {
            // Черга для BFS
            Queue<int> queue = new Queue<int>();
            // Множина відвіданих вершин
            HashSet<int> visited = new HashSet<int>();

            visited.Add(start);
            queue.Enqueue(start);

            // Поки черга не порожня
            while (queue.Count > 0)
            {
                int vertex = queue.Dequeue();
                // Перевіряємо сусідів
                foreach (int neighbor in adjacencyList[vertex])
                {
                    // Якщо вершина не відвідана
                    if (!visited.Contains(neighbor))
                    {
                        // Позначаємо вершину
                        visited.Add(neighbor);

                        // Додаємо в чергу
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        // Метод DFS
        public void DFS(int start)
        {
            // Множина відвіданих вершин
            HashSet<int> visited = new HashSet<int>();

            // Запуск рекурсії
            DFSRecursive(start, visited);
        }

        // Рекурсивний DFS
        private void DFSRecursive(int vertex, HashSet<int> visited)
        {
            // Позначаємо вершину
            visited.Add(vertex);

            // Перевіряємо сусідів
            foreach (int neighbor in adjacencyList[vertex])
            {
                // Якщо вершина не відвідана
                if (!visited.Contains(neighbor))
                {
                    // Рекурсивний виклик
                    DFSRecursive(neighbor, visited);
                }
            }
        }

        //  перевірка шляху
        public bool HasPath(int start, int end)
        {
            // Черга
            Queue<int> queue = new Queue<int>();
            HashSet<int> visited = new HashSet<int>();

            // Додаємо стартову вершину і позначаємо відвіданою
            queue.Enqueue(start);
            visited.Add(start);

            // Поки черга не порожня
            while (queue.Count > 0)
            {
                // Беремо поточну вершину
                int vertex = queue.Dequeue();

                // Якщо знайдено кінцеву/шукану вершину
                if (vertex == end)
                {
                    // Повертаємо true
                    return true;
                }

                // Перевіряємо сусідів
                foreach (int neighbor in adjacencyList[vertex])
                {
                    // Якщо не відвідано
                    if (!visited.Contains(neighbor))
                    {
                        // Позначаємо вершину відвіданою і додаємо в чергу
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            // Шлях не знайдено
            return false;
        }

        // Метод перевірки зв’язності графа
        public bool IsConnected()
        {
            // Якщо граф порожній
            if (adjacencyList.Count == 0)
            {
                return true;
            }

            HashSet<int> visited = new HashSet<int>();
            Queue<int> queue = new Queue<int>();

            // Беремо першу вершину
            int startVertex = -1;

            // Отримання першої вершини з усіх існуючих
            foreach (int vertex in adjacencyList.Keys)
            {
                // Записуємо вершину
                startVertex = vertex;
                break;
            }


            visited.Add(startVertex);
            queue.Enqueue(startVertex);

            // BFS для перевірки зв’язності
            while (queue.Count > 0)
            {
                // Беремо вершину
                int current = queue.Dequeue();

                // Перевірка сусідів
                foreach (int neighbor in adjacencyList[current])
                {
                    // Якщо вершина не відвідана
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                    }
                }
            }

            // Якщо всі вершини відвідані
            return visited.Count == adjacencyList.Count;
        }

        //  підрахунок ребер
        public int GetEdgesCount()
        {
            int count = 0;
            // Проходимо по всіх вершинах
            foreach (var vertex in adjacencyList)
            {
                // Додаємо кількість сусідів
                count += vertex.Value.Count;
            }
            // Ділимо на 2
            return count / 2;
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // Створення графа
            Graph graph = new Graph();

            // Додавання ребер
            graph.AddEdge(1, 2);
            graph.AddEdge(1, 3);
            graph.AddEdge(2, 4);
            graph.AddEdge(3, 5);
            graph.AddEdge(4, 5);

            graph.BFS(1);
            graph.DFS(1);

            // Перевірка шляху
            bool path = graph.HasPath(1, 5);
            Console.WriteLine("Шлях між 1 і 5: " + path);

            // Перевірка зв’язності
            bool connected = graph.IsConnected();
            Console.WriteLine("Граф зв’язний: " + connected);

            // Масив розмірів графів
            int[] sizes = { 10, 50, 100 };
            foreach (int size in sizes)
            {
                // Створення нового графа
                Graph testGraph = new Graph();
                Random random = new Random();
                // Додавання вершин
                for (int i = 0; i < size; i++)
                {
                    testGraph.AddVertex(i);
                }

                // Додавання випадкових ребер
                for (int i = 0; i < size * 2; i++)
                {
                    // Випадкова вершина
                    int a = random.Next(size);
                    int b = random.Next(size);

                    // Якщо вершини різні
                    if (a != b)
                    {
                        // Додаємо ребро
                        testGraph.AddEdge(a, b);
                    }
                }

                // Кількість ребер
                int edges = testGraph.GetEdgesCount();

                // Змінна для BFS та DFS часу
                double bfsTime = 0;
                double dfsTime = 0;

                // Стартова вершина
                int startVertex = 0;
                // 3 запуски
                for (int i = 0; i < 3; i++)
                {
                    // Таймер BFS
                    Stopwatch bfsWatch = new Stopwatch();
                    bfsWatch.Start();
                    testGraph.BFS(startVertex);
                    bfsWatch.Stop();
                    bfsTime += bfsWatch.Elapsed.TotalMilliseconds;

                    // Таймер DFS
                    Stopwatch dfsWatch = new Stopwatch();
                    dfsWatch.Start();
                    testGraph.DFS(startVertex);
                    dfsWatch.Stop();
                    dfsTime += dfsWatch.Elapsed.TotalMilliseconds;
                }

                // Середній час BFS та DFS
                double averageBFS = bfsTime / 3;
                double averageDFS = dfsTime / 3;
                Console.WriteLine();

                // Лінія
                Console.WriteLine("====================================================");

                // Дані BFS
                Console.WriteLine(
                    "BFS | Вершин: " + size +
                    " | Ребер: " + edges +
                    " | Час: " + averageBFS.ToString("F5") + " мс" +
                    " | Старт: " + startVertex +
                    " | Обхід у ширину"
                );

                // Дані DFS
                Console.WriteLine(
                    "DFS | Вершин: " + size +
                    " | Ребер: " + edges +
                    " | Час: " + averageDFS.ToString("F5") + " мс" +
                    " | Старт: " + startVertex +
                    " | Обхід у глибину"
                );

                // Лінія
                Console.WriteLine("====================================================");
            }

            // Пауза консолі
            Console.ReadKey();
        }
    }
}