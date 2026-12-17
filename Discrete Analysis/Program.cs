using System.Text;

Console.OutputEncoding = Encoding.UTF8;

int[,] adjacencyMatrix =
{
    { 0, 0, 0, 1, 0, 0, 0, 0 }, // v1
    { 1, 0, 1, 0, 0, 0, 1, 0 }, // v2
    { 0, 0, 0, 0, 1, 0, 0, 0 }, // v3
    { 0, 1, 0, 0, 0, 1, 0, 0 }, // v4
    { 0, 0, 0, 1, 0, 0, 0, 0 }, // v5
    { 1, 0, 0, 0, 0, 0, 0, 1 }, // v6
    { 0, 0, 1, 0, 1, 1, 0, 0 }, // v7
    { 0, 0, 1, 0, 0, 0, 0, 0 }  // v8
};

int startVertex = 3; // v3
int targetVertex = 8; // v8

var path = FindShortestPathWave(adjacencyMatrix, startVertex - 1, targetVertex - 1);

if (path is null)
{
    Console.WriteLine($"No path found from v{startVertex} to v{targetVertex}.");
}
else
{
    Console.WriteLine($"Shortest path from v{startVertex} to v{targetVertex}:");
    Console.WriteLine(string.Join(" -> ", path.Select(v => $"v{v + 1}")));
    Console.WriteLine($"Path length: {path.Count - 1}");
}

static List<int>? FindShortestPathWave(int[,] matrix, int start, int target)
{
    int n = matrix.GetLength(0);
    int[] distance = new int[n];
    int[] parent = new int[n];

    Array.Fill(distance, -1); // -1 means unvisited
    Array.Fill(parent, -1);

    var queue = new Queue<int>();
    distance[start] = 0;
    queue.Enqueue(start);

    while (queue.Count > 0)
    {
        int current = queue.Dequeue();

        if (current == target)
            break;

        for (int next = 0; next < n; next++)
        {
            if (matrix[current, next] == 1 && distance[next] == -1)
            {
                distance[next] = distance[current] + 1;
                parent[next] = current;
                queue.Enqueue(next);
            }
        }
    }

    if (distance[target] == -1)
        return null; // Target is unreachable

    var path = new List<int>();
    for (int v = target; v != -1; v = parent[v])
    {
        path.Add(v);
    }

    path.Reverse();
    return path;
}