using LestaTestTask.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Interfaces
{
    public interface IFeature
    {
        string Name { get; }
        string Description { get; }
        void ApplyEffect(ICombatant self, ICombatant target, ref int damage, int turn, CombatRole role);
    }

}
