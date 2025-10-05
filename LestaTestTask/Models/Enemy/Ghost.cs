using LestaTestTask.Feature;
using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Enemy
{
    public class Ghost : BaseModelEnemy
    {
        public Ghost() : base("Призрак", 6, 3, 1, 3, 1, new Sword(), feature: new SneakAttack())
        {
        }
    }
}
