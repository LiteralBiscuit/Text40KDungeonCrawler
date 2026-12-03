namespace Game.Core;
public class DiceRoller
{
    private readonly int _seed;
    private readonly Random _random;
    public static List<int> ValidSides { get; private set; } = [4, 6, 8, 10, 12, 20, 100];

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
    public List<int> Roll(int[] array)
    {
        int times = array[0];
        int sides = array[1];
        if (times <= 0)
            throw new ArgumentException("Can't roll zero or negative times.");
        List<int> result = [];
        for (int i = 0; i < times; i++)
        {
            result.Add(Roll(sides));
        }
        return result;
    }
}
