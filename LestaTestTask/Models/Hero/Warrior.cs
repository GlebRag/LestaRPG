using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Hero
{
    public class Warrior : BaseModelHero
    {
        public Warrior() : base(
            name: "Воин",
            gainHealthPerLevel: 5,
            strength: RandomStat(),
            agility: RandomStat(),
            stamina: RandomStat(),
            weapon: new Sword())
        {
        }
    }
}
