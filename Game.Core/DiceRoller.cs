using System.Collections.Immutable;

namespace Game.Core;

public interface IDiceRoller
{
    public int Roll(int sides);
    public List<int> Roll(DiceExpression expression);
}

public class FakeDiceRoller : IDiceRoller
{
    public int Roll(int result)
    {
        return result;
    }

    public List<int> Roll(DiceExpression expression)
    {
        List<int> result = new List<int>();
        for (int i = 0; i < expression.Times; i++)
        {
            result.Add(expression.Sides);
        }
        return result;
    }
}

public class DiceRoller : IDiceRoller
{
    private readonly int _seed;
    private readonly Random _random;
    public static ImmutableArray<int> ValidSides { get; } = [4, 6, 8, 10, 12, 20, 100];

    public DiceRoller()
    {
        _seed = new Random().Next();
        _random = new Random(_seed);
    }
    public DiceRoller(int seed)
    {
        _seed = seed;
        _random = new Random(_seed);
    }

    public int Roll(int sides)
    {
        if (!ValidSides.Contains(sides))
            throw new ArgumentException("Invalid dice");
        return _random.Next(1, ++sides);
    }
    public List<int> Roll(DiceExpression expression)
    {
        if (expression.Times <= 0)
            throw new ArgumentException("Can't roll zero or negative times.");
        List<int> result = [];
        for (int i = 0; i < expression.Times; i++)
        {
            result.Add(Roll(expression.Sides));
        }
        return result;
    }
}
