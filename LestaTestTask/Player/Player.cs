using LestaTestTask.Enums;
using LestaTestTask.Feature;
using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LestaTestTask.Player
{
    public class ModelPlayer : ICombatant
    {
        public string Name { get; set; }
        public int Strength { get; private set; }
        public int Agility { get; private set; }
        public int Stamina { get; private set; }
        public int Health { get; set; }
        public int GainHealthPerLevel { get; set; }
        public int Damage { get; set; }
        public int MaxHealth { get; set; }
        public IWeapon EquippedWeapon { get; set; }
        public int PlayerLevel { get; set; }
        public Dictionary<string, int> ClassLevels { get; } = new(); // "Barbarian" => 1, "Warrior" => 1 ...
        public List<IFeature> Features { get; } = new();

        public ModelPlayer(string name, int health, int gainHealthPerLevel, int strength, int agility, int stamina, IWeapon weapon)
        {
            Name = name;
            Strength = strength;
            Agility = agility;
            Stamina = stamina;
            EquippedWeapon = weapon;
            Health = health;
            GainHealthPerLevel = gainHealthPerLevel;
            MaxHealth = health;
            PlayerLevel = 0;
            Damage = weapon.Damage + strength;
        }

        public void LevelUp(string className)
        {
            if (!ClassLevels.ContainsKey(className))
                ClassLevels[className] = 0;

            ClassLevels[className]++;
            PlayerLevel++;
            Console.WriteLine($"{Name} получил уровень в классе {Name} ({ClassLevels[className]})");

            ApplyClassFeatures(className, ClassLevels[className]);
            MaxHealth = PlayerLevel * GainHealthPerLevel + Stamina;
            Damage = EquippedWeapon.Damage + Strength;
            RestoreHealth();
        }

        private void ApplyClassFeatures(string className, int level)
        {
            switch (className)
            {
                case "Barbarian":
                    if (level == 1) Features.Add(new Rage());
                    if (level == 2) Features.Add(new StoneSkin());
                    if (level == 3) { Stamina++; }
                    break;

                case "Warrior":
                    if (level == 1) Features.Add(new FirstStrike());
                    if (level == 2) Features.Add(new ShieldBlock());
                    if (level == 3) { Strength++; }
                    break;

                case "Robber":
                    if (level == 1) Features.Add(new SneakAttack());
                    if (level == 2) { Agility++; }
                    if (level == 3) Features.Add(new Poison());
                    break;
            }
        }

        public void Attack(ICombatant target, int turn, bool hit)
        {
            int damage = EquippedWeapon.Damage + Strength;

            foreach (var feature in target.Features)
                feature.ApplyEffect(target, this, ref damage, turn, CombatRole.Defender);

            foreach (var feature in Features)
                feature.ApplyEffect(this, target, ref damage, turn, CombatRole.Attacker);

            if (hit)
                target.TakeDamage(Math.Max(0, damage));
        }


        public List<IFeature> GetActiveFeatures()
        {
            return Features;
        }

        public void RestoreHealth() => Health = MaxHealth;
        public void TakeDamage(int amount)
        {
            Health -= amount;
            Console.WriteLine($"{Name} получил {amount} урона. Осталось здоровья: {Health}");
        }

        public virtual void ShowStats()
        {
            Console.WriteLine($"Герой: {Name}");
            Console.WriteLine($"Уровень: {PlayerLevel}");
            Console.WriteLine($"Выносливость: {Stamina}");
            Console.WriteLine($"Прирост здоровья за уровень: {GainHealthPerLevel}");
            Console.WriteLine($"Здоровье: {Health}");
            Console.WriteLine($"Максимальное здоровье: {MaxHealth}");
            Console.WriteLine($"Оружие: {EquippedWeapon.Name}, Урон: {EquippedWeapon.Damage}, Тип урона: {EquippedWeapon.DamageType.GetDescription()}");
            Console.WriteLine($"Сила: {Strength}");
            Console.WriteLine($"Урон персонажа: {Damage}");
            Console.WriteLine($"Ловкость: {Agility}");

            Console.WriteLine("Уровни классов:");
            foreach (var kvp in ClassLevels)
            {
                Console.WriteLine($"  {kvp.Key}: уровень {kvp.Value}");
            }

            Console.WriteLine("Особенности:");
            foreach (var feature in Features)
            {
                Console.WriteLine($"  - {feature.Name}");
            }

            Console.WriteLine();
        }

    }

}
