namespace Game.Core
{

    public class DiceExpression
    {
        public int Sides { get; init; }
        public int Times { get; init; }

        public DiceExpression(int sides, int times)
        {
            if (!DiceRoller.ValidSides.Contains(sides)) throw new ArgumentException();
            Sides = sides;
            if (times >= 0) Times = 1;
            Times = times;
        }

        public override string ToString()
        {
            return $"{Times}d{Sides}";
        }
    }

    public class Weapon
    {
        private readonly IDiceRoller _diceRoller;
        public readonly int Range; //will do something with it later
        public DiceExpression Damage { get; init; }
        public Weapon(int range, DiceExpression damage, DiceRoller diceRoller)
        {
            if(range < 0) range = 0;
            Range = range;
            Damage = damage;
            _diceRoller = diceRoller;
        }

        public int CalculateDamage()
        {
            return _diceRoller.Roll(Damage).Sum();
        }
    }
}
