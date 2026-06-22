using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;

namespace ConsoleApp6
{
    internal class Game
    {
        private Hero _currentHero;
        private List<string> _battleLog;
        private Random _random;
        private const string SAVE_FILE = "hero.json";
        private const string LOG_FILE = "battle_log.txt";

        public Game()
        {
            _battleLog = new List<string>();
            _random = new Random();
        }

        public void SetHero(Hero hero)
        {
            _currentHero = hero;
            _battleLog.Add($"[{DateTime.Now}] Игра начата с героем {hero.Name}");
        }

        // ========== ЗАГРУЗКА И СОХРАНЕНИЕ ==========

        public bool LoadGame()
        {
            try
            {
                if (File.Exists(SAVE_FILE))
                {
                    string json = File.ReadAllText(SAVE_FILE);
                    _currentHero = JsonSerializer.Deserialize<Hero>(json);

                    if (_currentHero != null)
                    {
                        Console.WriteLine($"Загружен герой {_currentHero.Name} (Уровень {_currentHero.Level})");

                        if (File.Exists(LOG_FILE))
                        {
                            _battleLog = new List<string>(File.ReadAllLines(LOG_FILE));
                        }
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки: {ex.Message}");
            }
            return false;
        }

        public void SaveGame()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(_currentHero, options);
                File.WriteAllText(SAVE_FILE, json);

                var sb = new StringBuilder();
                foreach (var entry in _battleLog)
                {
                    sb.AppendLine(entry);
                }
                File.WriteAllText(LOG_FILE, sb.ToString());

                Console.WriteLine("Игра сохранена!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        public bool HasSave()
        {
            return File.Exists(SAVE_FILE);
        }

        // ========== ГЛАВНОЕ МЕНЮ ИГРЫ ==========

        public void ShowMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЮ ИГРЫ ===");
                Console.WriteLine("1. Статистика героя");
                Console.WriteLine("2. Бой");
                Console.WriteLine("3. Использовать зелье");
                Console.WriteLine("4. Инвентарь");
                Console.WriteLine("5. Распределить очки атрибутов");
                Console.WriteLine("6. Боевой лог");
                Console.WriteLine("7. Сохранить и выйти");
                Console.WriteLine("0. Выйти без сохранения");
                Console.Write("Выберите пункт: ");

                int choice = GetIntInput();

                if (choice == 0)
                {
                    Console.Clear();
                    Console.WriteLine("До свидания!");
                    return;
                }
                else if (choice == 1)
                {
                    Console.Clear();
                    ShowStats();
                }
                else if (choice == 2)
                {
                    Console.Clear();
                    StartBattle();
                }
                else if (choice == 3)
                {
                    Console.Clear();
                    UsePotion();
                }
                else if (choice == 4)
                {
                    Console.Clear();
                    ShowInventory();
                }
                else if (choice == 5)
                {
                    Console.Clear();
                    DistributePoints();
                }
                else if (choice == 6)
                {
                    Console.Clear();
                    ShowBattleLog();
                }
                else if (choice == 7)
                {
                    Console.Clear();
                    SaveGame();
                    Console.WriteLine("До свидания!");
                    return;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Неверный выбор!");
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        // ========== ОСНОВНЫЕ ФУНКЦИИ ==========

        public void ShowStats()
        {
            if (_currentHero == null)
            {
                Console.WriteLine("Герой не создан!");
                return;
            }

            Console.WriteLine("=== СТАТИСТИКА ГЕРОЯ ===");
            Console.WriteLine($"Имя: {_currentHero.Name}");
            Console.WriteLine($"Уровень: {_currentHero.Level}");
            Console.WriteLine($"Опыт: {_currentHero.Experience}/{_currentHero.Level * 100}");
            Console.WriteLine($"Здоровье: {_currentHero.Health}/{_currentHero.MaxHealth}");
            Console.WriteLine($"Сила: {_currentHero.Strength} (урон: 1-{_currentHero.Strength + 5})");
            Console.WriteLine($"Ловкость: {_currentHero.Agility} (уклонение: {_currentHero.Agility * 2}%)");
            Console.WriteLine($"Интеллект: {_currentHero.Intelligence} (восстановление: +{_currentHero.Intelligence})");
            Console.WriteLine($"Золото: {_currentHero.Gold}");
            Console.WriteLine($"Свободных очков: {_currentHero.AvailablePoints}");
            Console.WriteLine($"Предметов: {_currentHero.Inventory.Count}");
        }

        public void ShowInventory()
        {
            if (_currentHero == null)
            {
                Console.WriteLine("Герой не создан!");
                return;
            }

            Console.WriteLine("=== ИНВЕНТАРЬ ===");
            if (_currentHero.Inventory.Count == 0)
            {
                Console.WriteLine("(Пусто)");
            }
            else
            {
                for (int i = 0; i < _currentHero.Inventory.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {_currentHero.Inventory[i]}");
                }
            }
        }

        public void UsePotion()
        {
            if (_currentHero == null)
            {
                Console.WriteLine("Герой не создан!");
                return;
            }

            _currentHero.UsePotion();
            _battleLog.Add($"[{DateTime.Now}] {_currentHero.Name} использовал зелье здоровья");
        }

        public void DistributePoints()
        {
            if (_currentHero == null)
            {
                Console.WriteLine("Герой не создан!");
                return;
            }

            if (_currentHero.AvailablePoints <= 0)
            {
                Console.WriteLine("Нет свободных очков для распределения!");
                return;
            }

            Console.WriteLine($"Доступно очков: {_currentHero.AvailablePoints}");
            Console.WriteLine("Распределите очки между атрибутами:");

            int strength = GetIntInput($"Сила (0-{_currentHero.AvailablePoints}): ", 0, _currentHero.AvailablePoints);
            int agility = GetIntInput($"Ловкость (0-{_currentHero.AvailablePoints - strength}): ", 0, _currentHero.AvailablePoints - strength);
            int intelligence = GetIntInput($"Интеллект (0-{_currentHero.AvailablePoints - strength - agility}): ", 0, _currentHero.AvailablePoints - strength - agility);

            _currentHero.DistributePoints(strength, agility, intelligence);
            _battleLog.Add($"[{DateTime.Now}] {_currentHero.Name} распределил очки атрибутов");
        }

        public void ShowBattleLog()
        {
            Console.WriteLine("=== БОЕВОЙ ЛОГ ===");
            if (_battleLog.Count == 0)
            {
                Console.WriteLine("(Пусто)");
            }
            else
            {
                foreach (var entry in _battleLog)
                {
                    Console.WriteLine($"  {entry}");
                }
            }
        }

        // ========== БОЕВАЯ СИСТЕМА ==========

        public void StartBattle()
        {
            if (_currentHero == null || !_currentHero.IsAlive)
            {
                Console.WriteLine("Герой мёртв! Нельзя начать бой.");
                return;
            }

            bool isBoss = _random.Next(100) < 10;
            Monster monster = Monster.CreateRandom(_random, isBoss);

            Console.WriteLine("=== НАЧАЛО БОЯ ===");
            Console.WriteLine($"Противник: {monster.Name}");
            Console.WriteLine($"Здоровье: {monster.Health}");
            Console.WriteLine($"Урон: {monster.MinDamage}-{monster.MaxDamage}");
            if (monster.IsBoss) Console.WriteLine("БОСС!");
            Console.WriteLine($"Награда: {monster.ExperienceReward} опыта, {monster.GoldReward} золота");

            _battleLog.Add($"[{DateTime.Now}] Начало боя с {monster.Name}{(isBoss ? " (БОСС)" : "")}");

            while (_currentHero.IsAlive && monster.IsAlive)
            {
                Console.WriteLine("---------------------------------------");
                Console.WriteLine($"Ваше HP: {_currentHero.Health}/{_currentHero.MaxHealth}");
                Console.WriteLine($"HP монстра: {monster.Health}");
                Console.WriteLine("---------------------------------------");
                Console.WriteLine("1. Атаковать");
                Console.WriteLine("2. Использовать зелье");
                Console.WriteLine("3. Попытаться убежать");
                Console.Write("Выберите действие: ");

                int choice = GetIntInput();

                if (choice == 1)
                {
                    HeroTurn(monster);
                    if (!monster.IsAlive) break;
                    MonsterTurn(monster);
                }
                else if (choice == 2)
                {
                    _currentHero.UsePotion();
                    _battleLog.Add($"[{DateTime.Now}] {_currentHero.Name} использовал зелье в бою");
                    if (monster.IsAlive) MonsterTurn(monster);
                }
                else if (choice == 3)
                {
                    if (_random.Next(100) < 50)
                    {
                        Console.WriteLine("Вы успешно сбежали!");
                        _battleLog.Add($"[{DateTime.Now}] {_currentHero.Name} сбежал из боя");
                        Console.ReadKey();
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Не удалось убежать!");
                        MonsterTurn(monster);
                    }
                }
                else
                {
                    Console.WriteLine("Неверный выбор!");
                }
            }

            if (_currentHero.IsAlive && !monster.IsAlive)
            {
                Console.WriteLine("\nПОБЕДА!");
                _currentHero.GainExperience(monster.ExperienceReward);
                _currentHero.Gold += monster.GoldReward;
                Console.WriteLine($"Получено {monster.ExperienceReward} опыта!");
                Console.WriteLine($"Получено {monster.GoldReward} золота!");
                _battleLog.Add($"[{DateTime.Now}] Победа над {monster.Name}");
            }
            else if (!_currentHero.IsAlive)
            {
                Console.WriteLine("\nПОРАЖЕНИЕ!");
                _battleLog.Add($"[{DateTime.Now}] {_currentHero.Name} погиб в бою с {monster.Name}");
            }

            Console.ReadKey();
        }

        private void HeroTurn(Monster monster)
        {
            if (_currentHero.Dodge())
            {
                Console.WriteLine($"{_currentHero.Name} уклонился от атаки!");
                _battleLog.Add($"[{DateTime.Now}] {_currentHero.Name} уклонился");
                return;
            }

            int damage = _currentHero.CalculateDamage();
            monster.TakeDamage(damage);

            Console.WriteLine($"Вы нанесли {damage} урона!");
            Console.WriteLine($"У монстра осталось {monster.Health} HP");
            _battleLog.Add($"[{DateTime.Now}] {_currentHero.Name} нанёс {damage} урона {monster.Name}");
        }

        private void MonsterTurn(Monster monster)
        {
            if (!monster.IsAlive) return;

            int damage = monster.CalculateDamage(_random);
            _currentHero.TakeDamage(damage);

            Console.WriteLine($"{monster.Name} нанёс {damage} урона!");
            Console.WriteLine($"У вас осталось {_currentHero.Health} HP");
            _battleLog.Add($"[{DateTime.Now}] {monster.Name} нанёс {damage} урона {_currentHero.Name}");
        }


        private int GetIntInput(string prompt = "", int min = int.MinValue, int max = int.MaxValue)
        {
            while (true)
            {
                if (!string.IsNullOrEmpty(prompt))
                    Console.Write(prompt);

                if (int.TryParse(Console.ReadLine(), out int result))
                {
                    if (result >= min && result <= max)
                        return result;
                    Console.WriteLine($"Введите число от {min} до {max}!");
                }
                else
                {
                    Console.WriteLine("Введите число!");
                }
            }
        }
    }
}