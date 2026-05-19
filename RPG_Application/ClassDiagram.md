```mermaid
classDiagram
    direction LR

    class Character {
        +string Name
        +int MaxHealth
        +int Health
        +int BaseDamage
        -IAttackStrategy _attackStrategy
        -CharacterState _state
        +Character(name, maxHealth, baseDamage, attackStrategy)
        +SetState(CharacterState newState) void
        +Attack(Character target) void
        +TakeDamage(int damage) void
        +IsAlive() bool
        +GetStatus() string
    }

    class IAttackStrategy {
        <<interface>>
        +CalculateDamage(int baseDamage) double
        +GetAttackDescription() string
    }
    class MeleeAttackStrategy {
        +CalculateDamage(int baseDamage) double
        +GetAttackDescription() string
    }
    class RangedAttackStrategy {
        -Random _random$
        +CalculateDamage(int baseDamage) double
        +GetAttackDescription() string
    }
    class MagicAttackStrategy {
        +CalculateDamage(int baseDamage) double
        +GetAttackDescription() string
    }

    class CharacterState {
        <<abstract>>
        #Character _character
        +CharacterState(Character character)
        +TakeDamage(int damage)* void
        +GetAttackModifier()* double
        +CanAttack()* bool
        +GetStateDescription()* string
    }
    class HealthyState {
        +TakeDamage(int damage) void
        +GetAttackModifier() double
        +CanAttack() bool
        +GetStateDescription() string
    }
    class WoundedState {
        +TakeDamage(int damage) void
        +GetAttackModifier() double
        +CanAttack() bool
        +GetStateDescription() string
    }
    class CriticalState {
        +TakeDamage(int damage) void
        +GetAttackModifier() double
        +CanAttack() bool
        +GetStateDescription() string
    }
    class DeadState {
        +TakeDamage(int damage) void
        +GetAttackModifier() double
        +CanAttack() bool
        +GetStateDescription() string
    }

    class CharacterFactory {
        <<abstract>>
        +CreateCharacter(string name)* Character
    }
    class WarriorFactory {
        -int _maxHealth
        -int _baseDamage
        -IAttackStrategy _attackStrategy
        +CreateCharacter(string name) Character
    }
    class MageFactory {
        -int _maxHealth
        -int _baseDamage
        -IAttackStrategy _attackStrategy
        +CreateCharacter(string name) Character
    }
    class RogueFactory {
        -int _maxHealth
        -int _baseDamage
        -IAttackStrategy _attackStrategy
        +CreateCharacter(string name) Character
    }

    class Program {
        -Main(string[] args)$ void
    }

    IAttackStrategy <|.. MeleeAttackStrategy
    IAttackStrategy <|.. RangedAttackStrategy
    IAttackStrategy <|.. MagicAttackStrategy

    CharacterState <|-- HealthyState
    CharacterState <|-- WoundedState
    CharacterState <|-- CriticalState
    CharacterState <|-- DeadState

    CharacterFactory <|-- WarriorFactory
    CharacterFactory <|-- MageFactory
    CharacterFactory <|-- RogueFactory

    Character o--> IAttackStrategy : _attackStrategy
    Character *--> CharacterState : _state
    CharacterState --> Character : _character

    HealthyState ..> WoundedState : transitions to
    WoundedState ..> CriticalState : transitions to
    CriticalState ..> DeadState : transitions to

    CharacterFactory ..> Character : creates
    WarriorFactory ..> MeleeAttackStrategy : uses
    MageFactory ..> MagicAttackStrategy : uses
    RogueFactory ..> RangedAttackStrategy : uses

    Program ..> CharacterFactory : uses
    Program ..> Character : uses
```
