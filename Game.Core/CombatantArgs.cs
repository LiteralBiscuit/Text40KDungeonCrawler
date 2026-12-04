namespace Game.Core
{
    public class CombatantArgs
    {
        public string Name { get; set; } = "";
        public int MaxHp { get; set; }
        public int DamageResist { get; set; }
        public int DamageBonus { get; set; }
        public int ToHitBonus { get; set; }
        public int Ac { get; set; }
        public required Weapon Weapon { get; set; }
        public required IDiceRoller DiceRoller { get; set; }
    }
}
