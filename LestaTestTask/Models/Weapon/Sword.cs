using LestaTestTask.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Weapon
{
    public class Sword : BaseModelWeapon
    {
        public Sword() : base("Меч", 3, DamageType.Slashing)
        {
        }
    }
}
