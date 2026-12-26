using RoadApp;
using System.Globalization;

internal class Program
{
    private static int n;

    private static void Main(string[] args)
    {
        int count = 0;
        List<Road> routes = new List<Road>();

        while (true)
        {
            Console.Write("Введите количество маршрутов: ");
            if (int.TryParse(Console.ReadLine(), out count) && count > 0) break;
            Console.WriteLine("Некорректное число");
        }

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"№{i + 1}");
            int start;
            while (true)
            {
                Console.Write("Введите начальную точку: ");
                if (int.TryParse(Console.ReadLine(), out start) && start >= 0) break;
                Console.WriteLine("Некорректное число");
            }

            int end;
            while (true)
            {
                Console.Write("Введите конечную точку: ");
                if (int.TryParse(Console.ReadLine(), out end) && end >= 0) break;
                Console.WriteLine("Некорректное число");
            }

            double length;
            while (true)
            {
                Console.Write("Введите длину маршрута (км): ");
                string? input = Console.ReadLine()?.Replace(',', '.');
                if (double.TryParse(input, CultureInfo.InvariantCulture, out length) && length >= 0) break;
                Console.WriteLine("Некорректное число");
            }

            routes.Add(new Road { Start = start, End = end, Lenght = length });
        }

        int max = 0;
        Console.WriteLine("\nМаршруты:");
        foreach (var item in routes)
        {
            Console.WriteLine($"{item.Start} - {item.End}: {item.Lenght}");
            max = Math.Max(max, Math.Max(item.Start, item.End));
        }
        n = max + 1;
        var graph = new double[n, n];
        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                graph[i, j] = (i == j) ? 0 : Double.MaxValue;

        foreach (var item in routes)
        {
            double minLength = Math.Min(graph[item.Start, item.End], item.Lenght);
            graph[item.Start, item.End] = graph[item.End, item.Start] = minLength;
        }

        while (true)
        {
            Console.Write("Выберите начальную точку (0 - выход): ");
            if (!int.TryParse(Console.ReadLine(), out int start_point) || start_point < 0 || start_point > max)
            {
                Console.WriteLine("Такой точки нет");
                continue;
            }
            if (start_point == 0) break;

            Console.Write("Выберите конечную точку (0 - выход): ");
            if (!int.TryParse(Console.ReadLine(), out int end_point) || end_point < 0 || end_point > max)
            {
                Console.WriteLine("Такой точки нет");
                continue;
            }
            if (end_point == 0) break;

            double[] distances = Dijkstra(graph, start_point);
            double result = distances[end_point];
            if (result == Double.MaxValue)
                Console.WriteLine("Маршрута нет");
            else
                Console.WriteLine($"от {start_point} до {end_point}: {result:F0}");
        }
    }

    private static double[] Dijkstra(double[,] a, int v0)
    {
        double[] dist = new double[n];
        bool[] vis = new bool[n];
        int unvis = n;
        int v;

        for (int i = 0; i < n; i++)
            dist[i] = Double.MaxValue;
        dist[v0] = 0.0;

        while (unvis > 0)
        {
            v = -1;
            for (int i = 0; i < n; i++)
            {
                if (vis[i]) continue;
                if ((v == -1) || (dist[v] > dist[i]))
                    v = i;
            }
            vis[v] = true;
            unvis--;

            for (int i = 0; i < n; i++)
            {
                if (dist[i] > dist[v] + a[v, i])
                    dist[i] = dist[v] + a[v, i];
            }
        }
        return dist;
    }
}
