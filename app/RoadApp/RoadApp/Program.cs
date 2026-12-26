using RoadApp;
using System.Globalization;

///* Реализация алгоритма Дейкстры для поиска кратчайших путей во взвешенном графе.
//* Входные данные:      а - матрица инцидентности взвешенного графа
//*                      v0 - номер вершины, для которой вычисляются кратчайшие расстояния
//*                           до остальных вершин
//* Выходные данные:     одномерный массив кратчайших расстояний от вершины а 
//*                      до каждой из вершин графа (включая саму вершину а)
//* "Внешние" данные:    n - количество узлов графа
//*/
//private static double[] Dijkstra(double[,] a, int v0)
//{
//    double[] dist = new double[n];
//    bool[] vis = new bool[n];
//    int unvis = n;
//    int v;

//    for (int i = 0; i < n; i++)
//        dist[i] = Double.MaxValue;
//    dist[v0] = 0.0;

//    while (unvis > 0)
//    {
//        v = -1;
//        for (int i = 0; i < n; i++)
//        {
//            if (vis[i])
//                continue;
//            if ((v == -1) || (dist[v] > dist[i]))
//                v = i;
//        }
//        vis[v] = true;
//        unvis--;
//        for (int i = 0; i < n; i++)
//        {
//            if (dist[i] > dist[v] + a[v, i])
//                dist[i] = dist[v] + a[v, i];
//        }
//    }
//    return dist;
//}

int max = 0;
int count = 0;
List<Road> routes = new List<Road>();
while (true)
{
    Console.Write("Введите количество точек: ");
    count = Console.Read();
    if (!int.TryParse(Console.ReadLine(), out count) || count < 0)
    {
        Console.WriteLine("Некорретное число");
        continue;
    }
}
for (int i = 0; i <= count; i++)
{
    Console.Write("Введите начальную точку: ");
    int start = 0;
    start = Console.Read();
    if (!int.TryParse(Console.ReadLine(), out start) || start < 0 || start > max)
    {
        Console.WriteLine("Некорретное число");
        continue;
    }
    int end = 0;
    end = Console.Read();
    if (!int.TryParse(Console.ReadLine(), out end) || end < 0 || end > max)
    {
        Console.WriteLine("Некорретное число");
        continue;
    }
    double lenght = 0;
    if (!double.TryParse(Console.ReadLine(), CultureInfo.InvariantCulture, out lenght) || end < 0 || end > max)
    {
        Console.WriteLine("Некорретное число");
        continue;
    }
    routes.Add(new Road
    {
        Start = start,
        End = end,
        Lenght = lenght
    });
    break;
}

foreach (var item in routes)
{
    Console.WriteLine($"{item.Start} - {item.End}: {item.Lenght}");
    max = Math.Max(max, Math.Max(item.Start, item.End));
}
while (true)
{
    Console.Write("Выберите начальную точку: ");
    int start_point = 0;
    if (start_point == 0) break;
    if (!int.TryParse(Console.ReadLine(), out start_point))
        continue;
    Console.Write("Выберите конечную точку: ");
    int end_point = 0;
    if (end_point == 0) break;
    if (!int.TryParse(Console.ReadLine(), out end_point))
        continue;
}
var matrix = routes[max + 1, max + 1];
for (int i = 0; i < routes.Count; i++)
    for (int j = 0; j < routes.Count; j++)
        matrix = routes[i, j];

