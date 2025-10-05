using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LestaTestTask.Enums;

namespace LestaTestTask.Models.Weapon
{
    // Дубина(Baton)
    public class Club : BaseModelWeapon
    {
        public Club() : base("Дубина", 3, DamageType.Blunt)
        {
        }
    }
}
