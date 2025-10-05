using LestaTestTask.Feature;
using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Enemy
{
    public class Slime : BaseModelEnemy
    {
        public Slime() : base("Слайм", 8, 1, 3, 1, 2, new Spear(), feature: new ImmuneToSlashing())
        {
        }
    }
}
