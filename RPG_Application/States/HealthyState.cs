using RPGCombatSimulator.Characters;

namespace RPGCombatSimulator.States
{
    public class HealthyState : CharacterState
    {
        public HealthyState(Character character)
            : base(character) { }

        public override void TakeDamage(int damage)
        {
            _character.Health -= damage;
            if (_character.Health < _character.MaxHealth * 0.5)
            {
                _character.SetState(new WoundedState(_character));
            }
        }

        public override double GetAttackModifier()
        {
            return 1.0;
        }

        public override bool CanAttack()
        {
            return _character.Health > 0;
        }

        public override string GetStateDescription()
        {
            return "Healthy";
        }
    }
}