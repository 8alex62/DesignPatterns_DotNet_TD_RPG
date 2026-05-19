using RPGCombatSimulator.Characters;
using RPGCombatSimulator.Strategies;

namespace RPGCombatSimulator.Factories
{
    public class WarriorFactory : CharacterFactory
    {
        private readonly int _maxHealth = 150;
        private readonly int _baseDamage = 20;
        private readonly IAttackStrategy _attackStrategy = new MeleeAttackStrategy();

        public override Character CreateCharacter(string name)
        {
            return new Character(name, _maxHealth, _baseDamage, _attackStrategy);
        }
    }
}