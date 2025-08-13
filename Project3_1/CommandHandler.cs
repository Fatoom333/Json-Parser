namespace Project3_1;
using System.Text;

public class CommandHandler
{
    private JsonHandler jsonHandler;
    
    public void ExecuteMain(int command)
    {
        switch (command)
        {
            case 7:
                Environment.Exit(0);
                break;
            case 1:
                Menu.DataInputMenu();
                break;
            case 2:
                if (jsonHandler != null)
                {
                    FilterHandler filterHandler = new FilterHandler(jsonHandler);
                    filterHandler.Filter();
                }
                else throw new ArgumentException("Вначале введите данные");
                break;
            case 3:
                if (jsonHandler != null)
                {
                    SortHandler sortHandler = new SortHandler(jsonHandler);
                    sortHandler.Sort();
                }
                else throw new ArgumentException("Вначале введите данные");
                break;
            case 4:
                if (jsonHandler != null)
                {
                    string recipeId = GetUserInput("Введите id рецепта, который Вам нужен", ConsoleKey.Enter).Trim();
                    Recipe? recipe = jsonHandler.GetRecipeById(recipeId);
                    if (recipe != null) Console.WriteLine(recipe.ToString());
                    else Console.WriteLine("Такого рецепта нет");
                }
                else throw new ArgumentException("Вначале введите данные");
                break;
            case 5:
                if (jsonHandler != null)
                {
                    Menu.ChooseConvertSide();
                }
                else throw new ArgumentException("Вначале введите данные");
                break;
            case 6:
                if (jsonHandler != null)
                {
                    Menu.DataOutputMenu();
                }
                else throw new ArgumentException("Вначале введите данные");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(command), $"Неизвестная команда: {command}");
        }
    }
    
    public void ExecuteData(int command)
    {
        switch (command)
        {
            case 1:
                jsonHandler = new JsonHandler(GetUserInput("Введите строки. Для завершения ввода нажмите Esc", ConsoleKey.Escape));
                break;
            case 2:
                jsonHandler = new JsonHandler(GetFilePath());
                StreamController.ConsoleStandardInput();
                break;
            default:
                throw new ArgumentOutOfRangeException($"Неизвестная команда: {command}");
        }
    }

    public void WriteData(int command)
    {
        switch (command)
        {
            case 1:
                StreamController.JsonWrite(jsonHandler.ToString());
                break;
            case 2:
                StreamController.JsonWrite(GetFilePath(), jsonHandler.ToString());
                break;
        }
        
        StreamController.ConsoleStandardOutput();
    }

    public void Convert(int command)
    {
        ExelConvert exelConverter = new ExelConvert(jsonHandler);
        switch (command)
        {
            case 1:
                exelConverter.ConvertToExcel(GetFilePath());
                break;
            case 2:
                exelConverter.ConvertToJson(GetFilePath());
                break;
        }
    }

    private static string GetUserInput(string message, ConsoleKey key)
    {
        string input;
        StringBuilder userInput = new StringBuilder();

        Console.WriteLine(message);
        do
        {
            input = Console.ReadLine();
            userInput.AppendLine(input);
        } while (Console.ReadKey(true).Key != key);

        return userInput.ToString();
    }

    private static string GetFilePath()
    {
        string? userInput = "";
        
        while (!Path.IsPathFullyQualified(userInput))
        {
            Console.WriteLine("Введите адрес файла: ");
            userInput = Console.ReadLine();
        }
        
        return userInput;
    }
}