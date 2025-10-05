using LestaTestTask.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace LestaTestTask.Models.Hero
{
    public abstract class BaseModelHero
    {
        protected static readonly Random _rnd = new Random();
        public string Name { get; set; }

        public int Health { get; set; }
        public int GainHealthPerLevel { get; set; }

        public int Damage { get; set; }
        public int Strength { get; set; }
        public int Agility { get; set; }

        public int Stamina { get; set; }

        public List<IFeature> Features { get; set; } = new();

        public IWeapon EquippedWeapon { get; set; }
        protected BaseModelHero(string name, int gainHealthPerLevel, int strength, int agility, int stamina, IWeapon weapon)
        {
            Name = name;
            Health = 1 * gainHealthPerLevel + stamina;
            GainHealthPerLevel = gainHealthPerLevel;
            Damage = weapon.Damage + strength;
            Strength = strength;
            Agility = agility;
            Stamina = stamina;
            EquippedWeapon = weapon;
        }

        protected static int RandomStat() => _rnd.Next(1, 4);

        


    }
}
