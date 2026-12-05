namespace AdventOfCode2026;

internal class Day5
{
    Button[] buttons;

    public Day5()
    {
        var input = new StreamReader("inputs/day5.txt").ReadToEnd();
        buttons = [..input.Split(' ').Select(b => {
            string t = b[1..^1];
            if (t == "bksp") return new BackspaceButton();
            if (t == "oct") return new OctalButton();
            if (t[0] == '*') return new MultiplyButton(t[1] - '0');
            if (t[0] == '/') return new DivideButton(t[1] - '0');
            if (t.Length == 1) return new AppendButton(t[0] - '0');
            return (Button)new ReplaceButton(t[0] - '0', t[3] - '0');
        })];
    }

    public int Part1()
    {
        HashSet<int> results = [];
        
        void dfs(int current, int depth)
        {
            if (depth == 3) return;
            foreach (var button in buttons)
            {
                int r = button.Push(current);
                results.Add(r);
                dfs(r, depth + 1);
            }
        }
        dfs(0, 0);

        return results.Sum();
    }

    public int Part2()
    {
        HashSet<int> results = [];

        void dfs(int current)
        {
            foreach (var button in buttons)
            {
                int r = button.Push(current);
                if (r > 9999) continue;
                if (results.Add(r))
                    dfs(r);
            }
        }
        dfs(0);

        return results.Sum();
    }
}

interface Button { int Push(int input); }
struct AppendButton(int digit) : Button { public int Push(int input) => input * 10 + digit; }
struct MultiplyButton(int digit) : Button { public int Push(int input) => input * digit; }
struct DivideButton(int digit) : Button { public int Push(int input) => input / digit; }
struct ReplaceButton(int a, int b) : Button { public int Push(int input) => int.Parse($"{input}".Replace($"{a}", $"{b}")); }
struct OctalButton : Button { public int Push(int input) => int.Parse(Convert.ToString(input, 8)); }
struct BackspaceButton : Button { public int Push(int input) => input / 10; }