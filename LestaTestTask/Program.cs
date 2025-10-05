using LestaTestTask.Models.Enemy;
using LestaTestTask.Models.Hero;
using LestaTestTask.Player;
using LestaTestTask.Services;

class Program
{
    static void Main()
    {
        while (true)
        {
            ModelPlayer player = CreateNewPlayer();
            int winCount = 0;

            while (player.Health > 0 && winCount < 3)
            {
                BaseModelEnemy enemy = GenerateRandomEnemy();
                Console.Clear();

                player.ShowStats();
                enemy.ShowStats();

                Console.ReadLine();
                Console.Clear();

                var combat = new CombatService();
                combat.StartCombat(player, enemy);

                if (player.Health > 0)
                {
                    winCount++;
                    Console.WriteLine($"\nВы победили! Побед подряд: {winCount}");

                    player.RestoreHealth();
                    Console.WriteLine("Здоровье восстановлено.");

                    Console.WriteLine($"\nХотите заменить ваше оружие {player.EquippedWeapon.Name} на {enemy.WeaponDrop.Name}? (y/n)");
                    string weaponChoice = Console.ReadLine();
                    if (weaponChoice?.ToLower() == "y")
                    {
                        player.EquippedWeapon = enemy.WeaponDrop;
                        Console.WriteLine("Оружие заменено.");
                    }
                    Console.ReadLine() ;
                    Console.Clear();

                    Console.WriteLine("\nВыберите класс для повышения уровня:");
                    Console.WriteLine("1 - Варвар");
                    Console.WriteLine("2 - Воин");
                    Console.WriteLine("3 - Разбойник");

                    int levelChoice = int.Parse(Console.ReadLine());
                    string chosenClass = levelChoice switch
                    {
                        1 => "Barbarian",
                        2 => "Warrior",
                        3 => "Robber",
                        _ => throw new Exception("Неверный выбор")
                    };

                    player.LevelUp(chosenClass);
                    player.ShowStats();
                    Console.ReadLine();
                }
                else
                {
                    Console.WriteLine("\nВы проиграли. Создаём нового персонажа...");
                    Console.ReadLine();
                    break;
                }
            }

            if (winCount >= 3)
            {
                Console.WriteLine("\nПоздравляем! Вы победили 3 монстра подряд и прошли игру!");
                Console.ReadLine();
                break;
            }
        }
    }

    static ModelPlayer CreateNewPlayer()
    {
        Console.Clear();
        Console.WriteLine("Выберите класс:");
        Console.WriteLine("1 - Варвар");
        Console.WriteLine("2 - Воин");
        Console.WriteLine("3 - Разбойник\n");

        int choice = int.Parse(Console.ReadLine());
        string className = choice switch
        {
            1 => "Barbarian",
            2 => "Warrior",
            3 => "Robber",
            _ => throw new Exception("Неверный выбор")
        };

        var player = CreatePlayerFromClass(className);
        player.LevelUp(className); // начальный уровень
        return player;
    }

    static ModelPlayer CreatePlayerFromClass(string className)
    {
        switch (className)
        {
            case "Barbarian":
                var barbarian = new Barbarian();
                return new ModelPlayer(barbarian.Name, barbarian.Health, barbarian.GainHealthPerLevel,
                    barbarian.Strength, barbarian.Agility, barbarian.Stamina, barbarian.EquippedWeapon);

            case "Warrior":
                var warrior = new Warrior();
                return new ModelPlayer(warrior.Name, warrior.Health, warrior.GainHealthPerLevel,
                    warrior.Strength, warrior.Agility, warrior.Stamina, warrior.EquippedWeapon);

            case "Robber":
                var robber = new Robber();
                return new ModelPlayer(robber.Name, robber.Health, robber.GainHealthPerLevel,
                    robber.Strength, robber.Agility, robber.Stamina, robber.EquippedWeapon);

            default:
                throw new Exception("Неизвестный класс");
        }
    }

    static BaseModelEnemy GenerateRandomEnemy()
    {
        var rnd = new Random();
        int roll = rnd.Next(1, 7);

        return roll switch
        {
            1 => new Skeleton(),
            2 => new Slime(),
            3 => new Ghost(),
            4 => new Golem(),
            5 => new Dragon(),
            6 => new Goblin(),
            _ => new Skeleton()
        };
    }
}
