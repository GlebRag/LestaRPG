using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LestaTestTask.Enums;

namespace LestaTestTask.Models.Weapon
{
    public class Axe : BaseModelWeapon
    {
        public Axe() : base("Топор", 4, DamageType.Slashing)
        {
        }
    }
}
