using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class FireBreath : IFeature
    {
        public string Name => "Огненное дыхание";

        public string Description => "3 урона всем врагам";

        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Attacker) return;

            if (turn % 3 == 0)
            {
                Console.WriteLine($"{self.Name} использует {Name}: {Description}\n");
                target.TakeDamage(3);

            }
        }
    }

}
