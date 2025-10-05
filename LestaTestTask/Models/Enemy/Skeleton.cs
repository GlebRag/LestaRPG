using LestaTestTask.Feature;
using LestaTestTask.Models.Weapon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Enemy
{
    public class Skeleton : BaseModelEnemy
    {
        public Skeleton() : base("Скелет",10, 2, 2, 2, 1, new Club(), feature: new VulnerableToBlunt())
        {
        }
    }
}
