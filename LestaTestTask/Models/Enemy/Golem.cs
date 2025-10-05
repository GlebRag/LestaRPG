using LestaTestTask.Feature;
using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Enemy
{
    public class Golem : BaseModelEnemy
    {
        public Golem() : base("Голем", 10, 1, 3, 1, 3, new Axe(), feature: new StoneSkin())
        {
        }
    }
}
