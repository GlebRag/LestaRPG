using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class FirstStrike : IFeature
    {
        public string Name => "Порыв к действию";

        public string Description => "Двойной урон оружием";
        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Attacker) return;

            if (turn == 1)
            {
                Console.WriteLine($"{self.Name} использует {Name}: {Description}\n");
                damage += self.EquippedWeapon.Damage;
            }
        }
    }


}
