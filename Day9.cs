namespace AdventOfCode2026;

internal class Day9
{
    char[,] grid;
    int w, h;
    static Dictionary<char, long> costs = new()
    {
        {'|', 2},
        {'-', 3},
        {'F', 5},
        {'7', 7},
        {'L', 11},
        {'J', 13}
    };

    public Day9()
    {
        var input = new StreamReader("inputs/day9.txt").ReadToEnd().Replace("\r", "").Split('\n');

        w = input[0].Length;
        h = input.Length;
        grid = new char[w, h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                grid[x, y] = input[y][x];
    }

    static long Cost(char type, int x, int y) => costs.TryGetValue(type, out var cost) ? cost * (1 + 1000 * x + y) : 0;

    void FillPass()
    {
        Queue<(int x, int y)> q = [];
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                if (grid[x, y] == '.')
                    q.Enqueue((x, y));
        while (q.TryDequeue(out var p))
        {
            bool l = p.x > 0 && ((char[])['F', '-', 'L']).Contains(grid[p.x - 1, p.y]);
            bool r = p.x < w - 1 && ((char[])['7', '-', 'J']).Contains(grid[p.x + 1, p.y]);
            bool u = p.y > 0 && ((char[])['F', '|', '7']).Contains(grid[p.x, p.y - 1]);
            bool d = p.y < h - 1 && ((char[])['L', '|', 'J']).Contains(grid[p.x, p.y + 1]);
            if (l && r && !u && !d) grid[p.x, p.y] = '-';
            if (r && u && !l && !d) grid[p.x, p.y] = 'L';
            if (r && d && !l && !u) grid[p.x, p.y] = 'F';
            if (l && u && !r && !d) grid[p.x, p.y] = 'J';
            if (l && d && !r && !u) grid[p.x, p.y] = '7';
            if (u && d && !l && !r) grid[p.x, p.y] = '|';
            if (grid[p.x, p.y] != '.') goto addNeighbors;

            bool nl = p.x == 0 || ((char[])['#', '7', 'J', '|']).Contains(grid[p.x - 1, p.y]);
            bool nr = p.x == w - 1 || ((char[])['#', 'L', 'F', '|']).Contains(grid[p.x + 1, p.y]);
            bool nu = p.y == 0 || ((char[])['#', 'J', 'L', '-']).Contains(grid[p.x, p.y - 1]);
            bool nd = p.y == h - 1 || ((char[])['#', 'F', '7', '-']).Contains(grid[p.x, p.y + 1]);
            if (nl && nr && !nu && !nd) grid[p.x, p.y] = '|';
            if (nu && nd && !nl && !nr) grid[p.x, p.y] = '-';
            if (nl && nu && !nr && !nd) grid[p.x, p.y] = 'F';
            if (nr && nu && !nl && !nd) grid[p.x, p.y] = '7';
            if (nl && nd && !nr && !nu) grid[p.x, p.y] = 'L';
            if (nr && nd && !nl && !nu) grid[p.x, p.y] = 'J';
            if (grid[p.x, p.y] == '.') continue;

            addNeighbors:
            if (p.x > 0 && grid[p.x - 1, p.y] == '.') q.Enqueue((p.x - 1, p.y));
            if (p.x < w - 1 && grid[p.x + 1, p.y] == '.') q.Enqueue((p.x + 1, p.y));
            if (p.y > 0 && grid[p.x, p.y - 1] == '.') q.Enqueue((p.x, p.y - 1));
            if (p.y < h - 1 && grid[p.x, p.y + 1] == '.') q.Enqueue((p.x, p.y + 1));
        }
    }

    public long Part1()
    {
        FillPass();
        long total = 0;
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                total += Cost(grid[x, y], x, y);
        return total;
    }

    void PrintState()
    {
        Console.Clear();
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
                Console.Write(grid[x, y] switch
                {
                    'L' => '└',
                    'J' => '┘',
                    'F' => '┌',
                    '7' => '┐',
                    '-' => '─',
                    '|' => '│',
                    '#' => '▓',
                    '.' => '░',
                    _ => ' '
                });
            Console.WriteLine();
        }
        Thread.Sleep(500);
    }

    public long Part2()
    {
        (int x, int y) p = (0, 0);
        char d = 'r';
        do
        {
            switch (grid[p.x, p.y])
            {
                case '.':
                    if (d == 'r' || d == 'l') grid[p.x, p.y] = '-';
                    if (d == 'u' || d == 'd') grid[p.x, p.y] = '|';
                    PrintState();
                    FillPass();
                    break;
                case '7':
                    d = d == 'r' ? 'd' : 'l';
                    break;
                case 'J':
                    d = d == 'r' ? 'u' : 'l';
                    break;
                case 'L':
                    d = d == 'l' ? 'u' : 'r';
                    break;
                case 'F':
                    d = d == 'l' ? 'd' : 'r';
                    break;
            }
            switch (d)
            {
                case 'r': p.x++; break;
                case 'l': p.x--; break;
                case 'u': p.y--; break;
                case 'd': p.y++; break;
            }
        }
        while (p != (0, 0));

        long total = 0;
        for (int x = 0; x < w; x++)
            for (int y = 0; y < h; y++)
                total += Cost(grid[x, y], x, y);
        return total;
    }
}