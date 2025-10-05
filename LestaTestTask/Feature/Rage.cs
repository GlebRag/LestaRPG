using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class Rage : IFeature
    {
        public string Name => "Ярость";

        public string Description => "+2 к урону в первые 3 хода, потом -1 к урону";

        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Attacker) return;
            if (turn <= 3)
            {
                damage += 2;
                Console.WriteLine($"{self.Name} в ярости: +2 урона. Текущий урон: {damage}");
            }
            else
            {
                damage -= 1;
                Console.WriteLine($"{self.Name} устал: -1 урона. Текущий урон: {damage}");
            }
        }

    }

}
