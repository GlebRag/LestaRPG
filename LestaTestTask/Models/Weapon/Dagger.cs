using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LestaTestTask.Enums;

namespace LestaTestTask.Models.Weapon
{
    public class Dagger : BaseModelWeapon
    {
        public Dagger() : base("Кинжал", 2, DamageType.Piercing)
        {
        }
    }
}
