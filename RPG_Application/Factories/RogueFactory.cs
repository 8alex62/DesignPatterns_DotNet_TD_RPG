using RPGCombatSimulator.Characters;
using RPGCombatSimulator.Strategies;

namespace RPGCombatSimulator.Factories
{
    public class RogueFactory : CharacterFactory
    {
        private readonly int _maxHealth = 100;
        private readonly int _baseDamage = 12;
        private readonly IAttackStrategy _attackStrategy = new RangedAttackStrategy();

        public override Character CreateCharacter(string name)
        {
            return new Character(name, _maxHealth, _baseDamage, _attackStrategy);
        }
    }
}