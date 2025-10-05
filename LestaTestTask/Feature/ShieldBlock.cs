using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class ShieldBlock : IFeature
    {
        public string Name => "Щит";

        public string Description => "Блокирует щитом 3 урона";
        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Defender) return;
            if (self.Strength > target.Strength)
            {
                damage -= 3;
                Console.WriteLine($"{self.Name} использует {Name}: {Description}");
            }
        }
    }
}
