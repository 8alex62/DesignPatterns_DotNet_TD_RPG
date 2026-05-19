using RPGCombatSimulator.Characters;
using RPGCombatSimulator.Factories;

namespace RPGCombatSimulator
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("=== RPG Combat Simulator ===\n");

            CharacterFactory warriorFactory = new WarriorFactory();
            CharacterFactory mageFactory = new MageFactory();
            CharacterFactory rogueFactory = new RogueFactory();

            Character sauron = mageFactory.CreateCharacter("Sauron");
            Character aragorn = warriorFactory.CreateCharacter("Aragorn");

            Console.WriteLine("=== Initial Character Status ===");
            Console.WriteLine(sauron.GetStatus());
            Console.WriteLine(aragorn.GetStatus());

            Console.WriteLine("\n=== Combat Start ===");

            int round = 1;
            while (sauron.IsAlive() && aragorn.IsAlive())
            {
                Console.WriteLine($"\n=== Round {round} ===");
                sauron.Attack(aragorn);
                Console.WriteLine(aragorn.GetStatus());
                if (!aragorn.IsAlive())
                {
                    Console.WriteLine("\nAragorn has been defeated!");
                    break;
                }
                aragorn.Attack(sauron);
                Console.WriteLine(sauron.GetStatus());
                if (!sauron.IsAlive())
                {
                    Console.WriteLine("\nSauron has been defeated!");
                    break;
                }
                round++;
            }

            Console.WriteLine("\n=== Combat Finished ===");
        }
    }
}