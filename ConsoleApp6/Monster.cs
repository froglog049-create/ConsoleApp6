using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class Monster
    {
        public string Name { get; set; }
        public int Health { get; set; }
        public int MinDamage { get; set; }
        public int MaxDamage { get; set; }
        public int ExperienceReward { get; set; }
        public int GoldReward { get; set; }
        public bool IsBoss { get; set; }

        public bool IsAlive => Health > 0;

        public int CalculateDamage(Random random)
        {
            return random.Next(MinDamage, MaxDamage + 1);
        }

        public static Monster CreateRandom(Random random, bool isBoss = false)
        {
            Monster monster = new Monster();

            if (isBoss)
            {
                monster.Name = "Аномалия";
                monster.IsBoss = true;
                monster.Health = random.Next(80, 150);
                monster.MinDamage = 15;
                monster.MaxDamage = 30;
                monster.ExperienceReward = random.Next(100, 300) * 3;
                monster.GoldReward = random.Next(50, 150) * 3;
            }
            else
            {
                string[] names = { "Скелет", "Жук", "Зомби" };
                monster.Name = names[random.Next(names.Length)];
                monster.IsBoss = false;
                monster.Health = random.Next(20, 60);
                monster.MinDamage = 5;
                monster.MaxDamage = random.Next(8, 18);
                monster.ExperienceReward = random.Next(20, 60);
                monster.GoldReward = random.Next(10, 40);
            }

            return monster;
        }

        public void TakeDamage(int damage)
        {
            Health = Math.Max(0, Health - damage);
        }
    }
}
