using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class SneakAttack : IFeature
    {
        public string Name => "Скрытая атака";
        public string Description => "+1 к урону, если ловкость выше, чем у цели";
        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Attacker) return;
            if (self.Agility > target.Agility)
            {
                damage += 1;
                Console.WriteLine($"{self.Name} использует {Name}: +1 урона");
            }
        }
    }

}
