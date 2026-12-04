namespace Game.Core
{
    public class AttackResult
    {
        public bool IsHit { get; set; }
        public bool IsCrit { get; set; }
        public int Damage { get; set; }
        public int ToHitRoll { get; set; }
        public Combatant Target { get; set; }
        public Combatant Attacker { get; set; }
        public AttackResult() { }

        public AttackResult(bool isHit, bool isCrit, int damage, int toHitRoll, Combatant target, Combatant attacker)
        {
            IsHit = isHit;
            IsCrit = isCrit;
            Damage = damage;
            ToHitRoll = toHitRoll;
            Target = target;
            Attacker = attacker;
        }
    }
}
