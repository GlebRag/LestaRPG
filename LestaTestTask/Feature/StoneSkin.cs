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
    public class StoneSkin : IFeature
    {
        public string Name => "Каменная кожа";
        public string Description => "Снижает урон на значение выносливости";
        public void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role)
        {
            if (role != CombatRole.Defender) return;
            damage -= self.Stamina;
            Console.WriteLine($"{self.Name} использует {Name}: Снижает полученный урон на {self.Stamina}");
        }
    }

}
