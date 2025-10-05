using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Services
{
    public class CombatService
    {
        private Random _rnd = new();

        public void StartCombat(ICombatant hero, ICombatant enemy)
        {
            int turn = 1;
            bool heroFirst = hero.Agility >= enemy.Agility;

            while (hero.Health > 0 && enemy.Health > 0)
            {
                if (heroFirst)
                {
                    Console.WriteLine($"\nХод {turn}: {hero.Name}\n");
                    ExecuteTurn(hero, enemy, turn);
                    if (enemy.Health <= 0) break;
                    Console.WriteLine($"\nХод {turn}: {enemy.Name}\n");
                    ExecuteTurn(enemy, hero, turn);
                }
                else
                {
                    Console.WriteLine($"\nХод  {turn} : {enemy.Name}\n");
                    ExecuteTurn(enemy, hero, turn);
                    if (hero.Health <= 0) break;
                    Console.WriteLine($"\nХод  {turn} : {hero.Name}\n");
                    ExecuteTurn(hero, enemy, turn);
                }

                turn++;
            }

            Console.WriteLine(hero.Health > 0 ? "Вы победили!" : "Вы проиграли.");
        }

        private void ExecuteTurn(ICombatant attacker, ICombatant defender, int turn)
        {
            int roll = _rnd.Next(1, attacker.Agility + defender.Agility + 1);
            if (roll <= defender.Agility)
            {
                attacker.Attack(defender, turn, false);
                Console.WriteLine($"{attacker.Name} промахнулся!");
                return;
            }

            attacker.Attack(defender, turn, true);
        }
    }

}
