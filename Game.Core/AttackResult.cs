namespace Game.Core
{
    public class AttackResult
    {
        public bool IsHit { get; set; }
        public bool IsCrit { get; set; }
        public int Damage { get; set; }
        public int ToHitRoll { get; set; }
        public AttackResult() { }

        public AttackResult(bool isHit, bool isCrit, int damage, int toHitRoll)
        {
            IsHit = isHit;
            IsCrit = isCrit;
            Damage = damage;
            ToHitRoll = toHitRoll;
        }
    }
}
