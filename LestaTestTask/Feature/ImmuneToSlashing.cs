using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Feature
{
    public class ImmuneToSlashing : IFeature
    {
        public string Name => "Иммунитет к рубящему";

        public string Description => "игнорирует рубящий урон";
        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Defender) return;

            if (target.EquippedWeapon.DamageType == DamageType.Slashing)
            {
                damage = 0;
                Console.WriteLine($"{self.Name} использует {Name}: {Description}");
            }
        }
    }

}
