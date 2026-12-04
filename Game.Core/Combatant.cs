namespace Game.Core
{
    public class Combatant
    {
        public string Name { get; set; } = "";
        public bool IsAlive { get; set; } = true;
        public int MaxHp { get; private set; }
        public int Hp { get; private set; }
        public int DamageResist { get; set; }
        public int DamageBonus { get; set; }
        public int ToHitBonus { get; set; }
        public int Ac { get; set; }
        public Weapon Weapon { get; set; }
        private readonly IDiceRoller _diceRoller;

        public Combatant(CombatantArgs combatantArgs)
        {
            Name = combatantArgs.Name;
            MaxHp = combatantArgs.MaxHp;
            Hp = MaxHp;
            Name = combatantArgs.Name;
            DamageBonus = combatantArgs.DamageBonus;
            DamageResist = combatantArgs.DamageResist;
            ToHitBonus = combatantArgs.ToHitBonus;
            Ac = combatantArgs.Ac;
            Weapon = combatantArgs.Weapon;
            _diceRoller = combatantArgs.DiceRoller;
        }
        public Combatant(string name, int maxHp, int damageResist, int ac, int damageBonus, int toHitBonus, Weapon weapon, DiceRoller diceRoller)
        {
            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
            DamageResist = damageResist;
            DamageBonus = damageBonus;
            ToHitBonus = toHitBonus;
            Ac = ac;
            Weapon = weapon;
            _diceRoller = diceRoller;
        }

        public void TakeDamage(int damage)
        {
            if(damage < 0) damage = 0;
            Hp -= damage - DamageResist;
            if(Hp <= 0) IsAlive = false;
        }

        private bool ToHit(Combatant target, out bool isCrit, AttackResult attackResult)
        {
            int dieResult = _diceRoller.Roll(20);
            attackResult.ToHitRoll = dieResult;
            isCrit = dieResult == 20;
            if(isCrit) return true;
            if(dieResult == 1) return false;
            dieResult += ToHitBonus;
            attackResult.ToHitRoll = dieResult;
            if(dieResult <= target.Ac) return false;
            return true;

        }
        public AttackResult Attack(Combatant target)
        {
            AttackResult attackResult = new AttackResult();
            attackResult.Target = target;
            attackResult.Attacker = this;
            bool isTargetHit = ToHit(target, out bool isCrit, attackResult);
            attackResult.IsCrit = isCrit;
            attackResult.IsHit = isTargetHit;
            int damage = CalculateDamage(damage);
            attackResult.Damage = damage;
            return attackResult;
        }

        private int CalculateDamage(bool isCrit, bool isTargetHit)
        {
            int damage = 0;
            if (isCrit)
            {
                damage = Weapon.CalculateDamage() + _diceRoller.Roll(Weapon.Damage.Sides) + DamageBonus;
                target.TakeDamage(damage);
                return damage;
            }
            if (isTargetHit)
            {
                damage = Weapon.CalculateDamage() + DamageBonus;
                target.TakeDamage(damage);
                return damage;
            }
            return 0;
        }
    }
}
