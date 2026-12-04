namespace Game.Console
{
    using Game.Core;
    internal class Program
    {
        private static void Main(string[] args)
        {
            //initialize objects
            IDiceRoller diceRoller = new DiceRoller();
            Weapon chainsword = new Weapon(range: 0, new DiceExpression(1, 8), diceRoller);
            Weapon bigKnife = new Weapon(range: 0, new DiceExpression(1, 8), diceRoller);
            CombatantArgs SpaceMarineArgs = new CombatantArgs
            {
                DiceRoller = diceRoller,
                Name = "Space Marine",
                MaxHp = 30,
                Ac = 15,
                DamageBonus = 0,
                DamageResist = 1,
                ToHitBonus = 2,
                Weapon = chainsword
            };
            CombatantArgs OrkArgs = new CombatantArgs
            {
                DiceRoller = diceRoller,
                Name = "Ork Boy",
                MaxHp = 25,
                Ac = 12,
                DamageBonus = 1,
                DamageResist = 0,
                ToHitBonus = 2,
                Weapon = bigKnife
            };
            Combatant SpaceMarine = new Combatant(SpaceMarineArgs);
            Combatant Ork = new Combatant(OrkArgs);

            while (true)
            {
                AttackResult result1 = SpaceMarine.Attack(Ork);
                WriteAttackResult(result1);
                if (!Ork.IsAlive) break;
                AttackResult result2 = Ork.Attack(SpaceMarine);
                WriteAttackResult(result2);
                if (!SpaceMarine.IsAlive) break;
            }
        }
        private static void WriteAttackResult(AttackResult result)
        {
            System.Console.WriteLine($"{result.Attacker.Name} attacks {result.Target.Name}");
            System.Console.WriteLine($"To hit: {result.ToHitRoll}. {(result.IsHit ? "Hit!" : "Miss")} {(result.IsCrit ? "Crit!" : "")}");
            System.Console.WriteLine($"{result.Target.Name} took {result.Damage} damage");
            if (!result.Target.IsAlive) System.Console.WriteLine($"{result.Target.Name} dies");
            System.Console.WriteLine();
        }
    }
}