namespace RPGCombatSimulator.Strategies
{
    public class RangedAttackStrategy : IAttackStrategy
    {
        private static readonly Random _random = new();

        public double CalculateDamage(int baseDamage)
        {
            return baseDamage + _random.Next(5, 15);
        }

        public string GetAttackDescription()
        {
            return "shoots an arrow";
        }
    }
}