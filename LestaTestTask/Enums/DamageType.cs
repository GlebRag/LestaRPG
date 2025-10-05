using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Enums
{
    public enum DamageType
    {
        [Description("Рубящий")]
        Slashing,

        [Description("Дробящий")]
        Blunt,

        [Description("Колющий")]
        Piercing
    }
}
