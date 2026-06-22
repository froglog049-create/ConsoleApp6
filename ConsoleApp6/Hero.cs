using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Hero
    {
        public string Name { get; set; }
        public int Level { get; set; }
        public int Experience { get; set; }
        public int Health { get; set; }
        public int MaxHealth { get; set; }
        public int Strength { get; set; }
        public int Agility { get; set; }
        public int Intelligence { get; set; }
        public int Gold { get; set; }
        public List<string> Inventory { get; set; }
        public int AvailablePoints { get; set; }

        public Hero(string name = "Ким")
        {
            Name = name;
            Level = 1;
            Experience = 0;
            Health = 100;
            MaxHealth = 100;
            Strength = 5;
            Agility = 5;
            Intelligence = 5;
            Gold = 50;
            Inventory = new List<string> { "Зелье здоровья" };
            AvailablePoints = 0;
        }

        [JsonConstructor]
        public Hero(string name, int level, int experience, int health, int maxHealth,
                    int strength, int agility, int intelligence, int gold,
                    List<string> inventory, int availablePoints)
        {
            Name = name;
            Level = level;
            Experience = experience;
            Health = health;
            MaxHealth = maxHealth;
            Strength = strength;
            Agility = agility;
            Intelligence = intelligence;
            Gold = gold;
            Inventory = inventory ?? new List<string>();
            AvailablePoints = availablePoints;
        }
        public bool IsAlive => Health > 0;

        public void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
        }

        public int CalculateDamage()
        {
            Random random = new Random();
            return random.Next(1, Strength + 6);
        }

        public bool Dodge()
        {
            Random random = new Random();
            return random.Next(101) < Agility * 2;
        }

        public void GainExperience(int amount)
        {
            Experience += amount;
            int needed = Level * 100;
            while (Experience >= needed)
            {
                Experience -= needed;
                Level++;
                MaxHealth = 100 + (Level - 1) * 20;
                Health = MaxHealth;
                AvailablePoints += 3;
                Console.WriteLine($"\nПовышение уровня! Теперь {Level} уровень!");
                needed = Level * 100;
            }
        }

        public void UsePotion()
        {
            if (!Inventory.Contains("Зелье здоровья"))
            {
                Console.WriteLine("❌ Нет зелья!");
                return;
            }
            int healAmount = 30 + Intelligence;
            Health = Math.Min(MaxHealth, Health + healAmount);
            Inventory.Remove("Зелье здоровья");
            Console.WriteLine($"Восстановлено {healAmount} HP");
        }

        public void DistributePoints(int strength, int agility, int intelligence)
        {
            int total = strength + agility + intelligence;
            if (total > AvailablePoints)
            {
                Console.WriteLine($"У вас только {AvailablePoints} очков!");
                return;
            }
            Strength += strength;
            Agility += agility;
            Intelligence += intelligence;
            AvailablePoints -= total;
            Console.WriteLine("Атрибуты распределены!");
        }
    }
}
