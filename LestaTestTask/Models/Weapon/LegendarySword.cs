using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LestaTestTask.Enums;

namespace LestaTestTask.Models.Weapon
{
    public class LegendarySword : BaseModelWeapon
    {
        public LegendarySword() : base("Легендарный Меч", 5, DamageType.Slashing)
        {
        }
    }
}
