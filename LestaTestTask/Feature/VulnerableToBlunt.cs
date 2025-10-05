using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class VulnerableToBlunt : IFeature
    {
        public string Name => "Уязвимость к дробящему";

        public string Description => "получает двойной урон от дробящего оружия";
        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Defender) return;

            if (target.EquippedWeapon.DamageType == DamageType.Blunt)
            {
                damage *= 2;
                Console.WriteLine($"{self.Name} {Description}");
            }
        }
    }

}
