using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LestaTestTask.Enums;

namespace LestaTestTask.Models.Weapon
{
    public class Spear : BaseModelWeapon
    {
        public Spear() : base("Копье", 3, DamageType.Piercing)
        {
        }
    }
}
