using RPGCombatSimulator.Characters;
using RPGCombatSimulator.Strategies;

namespace RPGCombatSimulator.Factories
{
    public class MageFactory : CharacterFactory
    {
        private readonly int _maxHealth = 80;
        private readonly int _baseDamage = 15;
        private readonly IAttackStrategy _attackStrategy = new MagicAttackStrategy();

        public override Character CreateCharacter(string name)
        {
            return new Character(name, _maxHealth, _baseDamage, _attackStrategy);
        }
    }
}