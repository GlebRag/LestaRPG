using LestaTestTask.Enums;
using LestaTestTask.Interfaces;
using LestaTestTask.Models.Hero;
using LestaTestTask.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LestaTestTask.Models.Enemy
{
    public abstract class BaseModelEnemy : ICombatant
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int Damage { get; set; }
        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Stamina { get; set; }
        public IWeapon WeaponDrop { get; set; }
        public List<IFeature> Features { get; set; } = new();

        public IWeapon? EquippedWeapon { get; set; } = null;

        protected BaseModelEnemy(string name, int health, int damage, int strength, int agility, int stamina, IWeapon weaponDrop, IFeature feature)
        {
            Name = name;
            Health = health;
            Damage = damage;
            Strength = strength;
            Agility = agility;
            Stamina = stamina;
            WeaponDrop = weaponDrop;
            if (feature != null)
                Features.Add(feature);
        }

        public void ShowStats()
        {
            Console.WriteLine($"Враг: {Name}");
            Console.WriteLine($"Здоровье: {Health}");
            Console.WriteLine($"Урон: {Damage}");
            Console.WriteLine($"Сила: {Strength}");
            Console.WriteLine($"Ловкость: {Agility}");
            Console.WriteLine($"Выносливость: {Stamina}");
            Console.WriteLine($"Выпадает оружие: {WeaponDrop.Name}");
            Console.WriteLine("Особенности:");
            foreach (var feature in Features)
            {
                Console.WriteLine($"  - {feature.Name}");
            }
            Console.WriteLine();
        }

        public void TakeDamage(int amount)
        {
            Health -= amount;
            Console.WriteLine($"{Name} получил {amount} урона. Осталось здоровья: {Health}");
        }


        public void Attack(ICombatant target, int turn, bool hit)
        {
            int damage = Damage;

            foreach (var feature in target.Features)
                feature.ApplyEffect(target, this, ref damage, turn, CombatRole.Defender);

            foreach (var feature in Features)
                feature.ApplyEffect(this, target, ref damage, turn, CombatRole.Attacker);

            if (hit)
                target.TakeDamage(Math.Max(0, damage));
        }


    }
}
