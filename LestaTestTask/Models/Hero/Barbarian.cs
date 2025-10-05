using LestaTestTask.Interfaces;
using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Hero
{
    public class Barbarian : BaseModelHero
    {
        public Barbarian() : base(
            name: "Варвар",
            gainHealthPerLevel: 6,
            strength: RandomStat(),
            agility: RandomStat(),
            stamina: RandomStat(),
            weapon: new Club())
        { 
        }
    }
}
