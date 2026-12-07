namespace AdventOfCode2026;

internal class Day7
{
    Dictionary<string, List<Coord>> locations;

    public Day7()
    {
        var input = new StreamReader("inputs/day7.txt").ReadToEnd().Replace("\r", "").Split('\n');
        locations = [];
        foreach (var l in input)
        {
            var t = l.Split(' ');
            string id = t[0];
            Coord coord;
            switch (t[2])
            {
                case "at":
                    int[] c = [.. t[3].Split(',').Select(int.Parse)];
                    coord = new Absolute(c[0], c[1]);
                    break;
                case "between":
                    coord = new Between(t[3], t[5]);
                    break;
                default:
                    int[] d = [.. t[2].Split(',').Select(x => int.Parse(x.TrimStart('+')))];
                    coord = new Relative(d[0], d[1], t[4]);
                    break;
            }
            if (!locations.TryAdd(id, [coord]))
                locations[id].Add(coord);
        }
    }

    Dictionary<string, Absolute> memo = [];
    HashSet<string> undetermined = [];
    Absolute? GetAbsolute(string id)
    {
        if (undetermined.Contains(id)) return null; // cycle
        if (memo.TryGetValue(id, out Absolute v))
            return v;
        undetermined.Add(id);
        if (locations.TryGetValue(id, out var cl))
            foreach (var c in cl)
            {
                switch (c) {
                    case Absolute a:
                        memo.Add(id, a);
                        undetermined.Remove(id);
                        return a;
                    case Relative r:
                        var ra = GetAbsolute(r.a);
                        if (ra == null) continue;
                        return new Absolute(r.x + ra.Value.x, r.y + ra.Value.y);
                    case Between b:
                        var ba = GetAbsolute(b.a);
                        var bb = GetAbsolute(b.b);
                        if (ba == null || bb == null) continue;
                        return new Absolute((ba.Value.x + bb.Value.x) / 2, (ba.Value.y + bb.Value.y) / 2);
                }
            }
        return null;
    }

    public string Part1()
    {
        var a = GetAbsolute("SHOVEL")!.Value;
        return $"{a.x},{a.y}";
    }
    

    public string Part2()
    {
        return $"";
    }
}

record struct Between(string a, string b);
record struct Relative(int x, int y, string a);
record struct Absolute(int x, int y);

union Coord(Between, Relative, Absolute);