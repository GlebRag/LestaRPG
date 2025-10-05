using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class Poison : IFeature
    {
        public string Name => "Яд";
        public string Description => "Наносит +1 урона на втором ходу, +2 на третьем и т.д.";
        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Attacker) return;
            if (turn >= 2)
            {
                int poisonDamage = turn - 1;
                Console.WriteLine($"{self.Name} использует {Name}: Наносит {poisonDamage} урона ядом");
                target.TakeDamage(poisonDamage);
                
            }
        }

    }

}
