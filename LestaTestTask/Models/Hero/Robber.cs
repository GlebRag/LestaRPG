using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Hero
{
    public class Robber : BaseModelHero
    {
        public Robber() : base(
            name: "Разбойник",
            gainHealthPerLevel: 4,
            strength: RandomStat(),
            agility: RandomStat(),
            stamina: RandomStat(),
            weapon: new Dagger())
        {
        }
    }
}
