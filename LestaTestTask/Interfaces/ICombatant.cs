using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LestaTestTask.Interfaces
{
    public interface ICombatant
    {
        string Name { get; }
        int Health { get; }
        int Damage { get; }
        int Strength { get; }
        int Agility { get; }
        public IWeapon? EquippedWeapon { get; }
        int Stamina { get; }
        List<IFeature> Features { get; }
        void Attack(ICombatant target, int turn, bool hit);
        void TakeDamage(int amount);

    }
}
