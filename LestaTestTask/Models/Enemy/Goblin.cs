using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Enemy
{
    public class Goblin : BaseModelEnemy
    {
        public Goblin() : base("Гоблин", 5, 2, 1, 1, 1, new Dagger(), null)
        {
        }
    }
}
