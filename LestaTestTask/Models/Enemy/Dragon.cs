using LestaTestTask.Feature;
using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Enemy
{
    public class Dragon : BaseModelEnemy
    {
        public Dragon() : base("Дракон", 20, 4, 3, 3, 3, weaponDrop:new LegendarySword(), feature: new FireBreath())
        {
        }
    }
}
