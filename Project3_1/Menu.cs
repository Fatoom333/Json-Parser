namespace Project3_1;

public static class Menu
{
    private static CommandHandler commandHandler = new CommandHandler();

    internal static void MainMenu()
    {
        ShowMenu(
            new[]
            {
                "1: Ввести данные (консоль/файл)",
                "2: Отфильтровать данные",
                "3: Отсортировать данные",
                "4: Получить информацию о рецепте",
                "5: Конвертация в Exel",
                "6: Вывести данные (консоль/файл)",
                "7: Выход"
            },
            command => commandHandler.ExecuteMain(command)
        );
    }

    internal static void DataInputMenu()
    {
        ShowMenu(
            new[]
            {
                "1: Ввести данные через консоль",
                "2: Ввести адрес файла",
            },
            command => commandHandler.ExecuteData(command)
        );
    }

    internal static void DataOutputMenu()
    {
        ShowMenu(
            new[]
            {
                "1: Вывести данные в консоль",
                "2: Вывести данные в файл",
            },
            command => commandHandler.WriteData(command)
        );
    }

    internal static void ChooseConvertSide()
    {
        ShowMenu(
            new[]
            {
                "1: Конвертировать в Exel",
                "2: Конвертировать в json"
            },
            command => commandHandler.Convert(command)
            );
    }
    

    private static void ShowMenu(string[] menuLines, Action<int> commandExecuter)
    {
        int minCommand = 1;
        int maxCommand = menuLines.Length;

        try
        {
            Console.Clear();
            foreach (string line in menuLines)
            {
                Console.WriteLine(line);
            }

            string input = Console.ReadLine();

            if (int.TryParse(input, out int command) && command >= minCommand && command <= maxCommand)
            {
                commandExecuter(command);
            }
            else
            {
                Console.WriteLine($"Ошибка: введите число в диапазоне от {minCommand} до {maxCommand}");
            }
        }
        catch (Exception ex)
        {
            Exceptions.Handle(ex);
            Console.WriteLine("\nНажмите любую клавишу, чтобы перезапустить...");
            Console.ReadKey(true);

            MainMenu();
            return;
        }

        Console.WriteLine("\nНажмите любую кнопку для продолжения");
        Console.ReadKey(true);
        MainMenu();
    }
}