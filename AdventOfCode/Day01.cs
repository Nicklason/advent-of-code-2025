namespace AdventOfCode;

using Rotation = (bool Left, int Clicks);
using State = (int Position, int Count);

public class Day01 : BaseDay
{
    private readonly string _input;

    public Day01()
    {
        _input = File.ReadAllText(InputFilePath);
    }

    public static int Mod(int x, int m) => (x % m + m) % m;

    public static int Direction(bool left) => left ? -1 : 1;

    public static int Rotate(Rotation rotation, int current) =>
        Mod(Direction(rotation.Left) * rotation.Clicks + current, 100);

    public static List<Rotation> ParseInput(string input)
    {
        return input
            .Split('\n', StringSplitOptions.RemoveEmptyEntries)
            .Select(line => ('L' == line[0], int.Parse(line.Substring(1))))
            .ToList();
    }

    public static int Solve_1(string input)
    {
        var rotations = ParseInput(input);

        return rotations
            .Aggregate(
                new State(50, 0),
                (state, rotation) =>
                {
                    var position = Rotate(rotation, state.Position);
                    return new State(position, state.Count + (position == 0 ? 1 : 0));
                }
            )
            .Count;
    }

    public override ValueTask<string> Solve_1() => new(Solve_1(_input).ToString());

    public override ValueTask<string> Solve_2() =>
        new($"Solution to {ClassPrefix} {CalculateIndex()}, part 2");
}
