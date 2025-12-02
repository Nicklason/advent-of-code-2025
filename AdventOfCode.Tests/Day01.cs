namespace AdventOfCode.Tests;

public class Day01
{
    private readonly string _input =
        @"L68
L30
R48
L5
R60
L55
L1
L99
R14
L82";

    [Fact]
    public void Solve_1()
    {
        var result = AdventOfCode.Day01.Solve_1(_input);

        Assert.Equal(3, result);
    }
}
