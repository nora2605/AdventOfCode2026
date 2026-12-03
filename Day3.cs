using System;
using System.Collections.Generic;
using System.Text;

namespace AdventOfCode2026;

internal class Day3
{
    bool[,] trees;
    int w, h;

    public Day3()
    {
        var input = new StreamReader("inputs/day3.txt")!.ReadToEnd();
        var lines = input.Replace("\r", "").Split('\n');
        w = lines[0].Length;
        h = lines.Length;
        trees = new bool[w, h];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
                trees[x, y] = lines[y][x] == '#';
    }

    public int Part1()
    {
        int c = 0;
        for (int x = 0; x < w; x++)
        {
            for (int y = 0; y < h; y++)
            {
                if (!trees[x, y]) continue;
                int msl = Math.Min(w - x, h - y);
                for (int s = 1; s < msl; s++)
                {
                    if (!trees[x + s, y]) continue;
                    if (!trees[x, y + s]) continue;
                    if (!trees[x + s, y + s]) continue;
                    c++;
                }
            }
        }

        return c;
    }

    public int Part2()
    {
        int c = 0;
        Parallel.For(0, w, x =>
        {
            for (int y = 0; y < h; y++)
            {
                if (!trees[x, y]) continue;
                for (int s = 1; s < h - y; s++)
                {
                    int maxr = Math.Min(s, x + 1);
                    int minr = Math.Max(0, x + 1 + s - w);
                    for (int sy = minr; sy < maxr; sy++)
                    {
                        if (!trees[x + s - sy, y + sy]) continue;
                        if (!trees[x - sy, y + s - sy]) continue;
                        if (!trees[x + s - 2 * sy, y + s]) continue;
                        Interlocked.Increment(ref c);
                    }
                }
            }
        });

        return c;
    }
}
