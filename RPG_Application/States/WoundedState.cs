using RPGCombatSimulator.Characters;

namespace RPGCombatSimulator.States
{
    public class WoundedState : CharacterState
    {
        public WoundedState(Character character)
            : base(character) { }

        public override void TakeDamage(int damage)
        {
            _character.Health -= damage;
            if (_character.Health < _character.MaxHealth * 0.3)
            {
                _character.SetState(new CriticalState(_character));
            }
        }

        public override double GetAttackModifier()
        {
            return 0.8;
        }

        public override bool CanAttack()
        {
            return _character.Health > 0;
        }

        public override string GetStateDescription()
        {
            return "Wounded";
        }
    }
}