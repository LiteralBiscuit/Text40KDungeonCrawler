namespace Game.Core
{
    public class Weapon
    {
        private readonly DiceRoller _diceRoller;
        public int Range {  get; private set; } //will do something with it later
        public int[] Damage { get; private set; }
        public Weapon(int range, int[] damage, DiceRoller diceRoller)
        {
            if(range < 0) range = 0;
            if (damage.Count() != 2) throw new ArgumentException("Damage can only be [times, sides]");
            if (damage[0] <= 0) throw new ArgumentException("Damage rolls be negative or zero");
            if (!DiceRoller.ValidSides.Contains(damage[1])) throw new ArgumentException("Invalid damage die");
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
