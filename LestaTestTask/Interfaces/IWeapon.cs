using LestaTestTask.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Interfaces
{
    public interface IWeapon
    {
        string Name { get; }
        int Damage { get; }
        DamageType DamageType { get; }
    }
}
