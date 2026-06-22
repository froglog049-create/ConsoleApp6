using ConsoleApp6;

Console.ForegroundColor = ConsoleColor.Green;
Game g = new Game();

while (true)
{
    Console.Clear();
    Console.WriteLine("=== ГЛАВНОЕ МЕНЮ ===\n0. Выход\n1. Настройки\n2. Играть\n3. Достижения");
    int menu_int = -1;
    while (menu_int == -1)
    {
        try
        {
            menu_int = int.Parse(Console.ReadLine());
        }
        catch
        {
            Console.WriteLine("❌ Ошибка! ❌");
        }
    }

    if (menu_int == 0)
    {
        return;
    }
    else if (menu_int == 1)
    {
        Console.WriteLine("Раздел настроек...");
        Console.ReadKey();
    }
    else if (menu_int == 2)
    {
        while (true)
        {
            Console.WriteLine("=== ИГРА ===\n0. Назад\n1. Новая игра\n2. Продолжить");
            int menu_Game_int = -1;
            while (menu_Game_int == -1)
            {
                try
                {
                    menu_Game_int = int.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("❌ Ошибка! ❌");
                }
            }

            if (menu_Game_int == 0)
            {
                break;
            }
            else if (menu_Game_int == 1)
            {
                Console.WriteLine("Вы уверены?\n0. Да\n1. Нет");
                int New_Start = -1;
                while (New_Start == -1)
                {
                    try
                    {
                        New_Start = int.Parse(Console.ReadLine());
                    }
                    catch
                    {
                        Console.WriteLine("❌ Ошибка! ❌");
                    }
                }

                if (New_Start == 0)
                {
                    Console.Write("Введите имя героя: ");
                    string name = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(name))
                        name = "Ким";

                    Hero hero = new Hero(name);
                    g.SetHero(hero);
                    Console.WriteLine($"Герой {name} создан!");
                    Console.ReadKey();

                    g.ShowMainMenu();
                }
            }
            else if (menu_Game_int == 2)
            {
                if (g.LoadGame())
                {
                    Console.WriteLine("Загрузка успешна!");
                    Console.ReadKey();
                    g.ShowMainMenu();
                }
                else
                {
                    Console.WriteLine("Нет сохранения! Создайте нового героя.");
                    Console.ReadKey();
                }
            }
            else
            {
                Console.WriteLine("Неверный выбор!");
                Console.ReadKey();
            }
        }
    }
    else if (menu_int == 3)
    {
        Console.WriteLine("Раздел достижений...");
        Console.ReadKey();
    }
}