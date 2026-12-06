namespace AdventOfCode2026;

internal class Day6
{
    Dictionary<int, List<int>> graph;

    int[,] grid;
    int s;

    public Day6()
    {
        var input = new StreamReader("inputs/day6.txt").ReadToEnd().Replace("\r", "").Split('\n');
        graph = [];
        foreach (var l in input)
        {
            var s = l.Split('-');
            int a = int.Parse(s[0]);
            var c = s[1].Split(',').Select(int.Parse);
            foreach (var b in c)
            {
                if (graph.TryGetValue(a, out List<int>? m))
                    m.Add(b);
                else graph.Add(a, [b]);
                if (graph.TryGetValue(b, out List<int>? n))
                    n.Add(a);
                else graph.Add(b, [a]);
            }
        }
        s = (int)Math.Sqrt(graph.Count);
        grid = new int[s,s];
    }

    public int Part1()
    {
        int ur = graph.First(e => e.Value.Count == 2).Key;
        Queue<int> q = new([ur]);
        Dictionary<int, int> d = [];
        d.Add(ur, -1);

        int f = -1;
        while (f < 0 && q.TryDequeue(out int i)) foreach (var j in graph[i]) if (d.TryAdd(j, i))
        {
            if (graph[j].Count == 2) f = j;
            else q.Enqueue(j);
        }

        for (int x = 0; x < s; f = d[f])
            grid[x++, 0] = f;
        for (int y = 1; y < s; y++)
            for (int x = 0; x < s; x++)
                grid[x, y] = graph[grid[x, y - 1]].First(e =>
                    (x == 0 || e != grid[x - 1, y - 1]) &&
                    (x == s - 1 || e != grid[x + 1, y - 1]) &&
                    (y == 1 || e != grid[x, y - 2])
                );
        return grid[s / 2, s / 2];
    }

    public string Part2()
    {
        Span<(int x, int y)> v = stackalloc (int, int)[3];
        (int x, int y) r = (-1, -1);
        for (int y = 0; y < s; y++)
            for (int x = 0; x < s; x++)
                if (grid[x, y] < 4) v[grid[x, y] - 1] = (x, y);
                else if (grid[x, y] == 2026) r = (x, y);
        int tx = 47 - v[0].x, ty = 30 - v[0].y;
        int x1 = v[1].x + tx, y1 = v[1].y + ty, x2 = v[2].x + tx, y2 = v[2].y + ty;
        int d = x1 * y2 - x2 * y1;
        return $"{
            ((29 * y2 - 56 * y1) * r.x + (56 * x1 - 29 * x2) * r.y)/d + tx
        },{
            ((59 * y2 - 35 * y1) * r.x + (35 * x1 - 59 * x2) * r.y)/d + ty
        }";
    }
}
