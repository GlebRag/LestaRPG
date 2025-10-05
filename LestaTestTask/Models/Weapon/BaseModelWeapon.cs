using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Weapon
{
    public class BaseModelWeapon : IWeapon
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public DamageType DamageType { get; set; }

        protected BaseModelWeapon(string name, int damage, DamageType damageType)
        {
            Name = name;
            Damage = damage;
            DamageType = damageType;
        }

        public virtual void ShowStats()
        {
            Console.WriteLine($"Оружие: {Name}");
            Console.WriteLine($"Урон: {Damage}");
            Console.WriteLine($"Тип урона: {DamageType.GetDescription()}");
            Console.WriteLine();

        }
    }

}
