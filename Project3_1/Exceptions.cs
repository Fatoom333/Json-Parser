namespace Project3_1;

public class Exceptions
{
    public static void Handle(Exception ex)
    {
        string message;
        switch (ex)
        {
            case ArgumentNullException:
                message = "Аргумент не может быть null.";
                break;
            case ArgumentOutOfRangeException:
                message = "Аргумент находится вне допустимого диапазона значений.";
                break;
            case InvalidOperationException:
                message = "Неправильная операция для текущего состояния объекта.";
                break;
            case FileNotFoundException:
                message = "Файл не найден.";
                break;
            case FormatException:
                message = "Неверный формат.";
                break;
            case IndexOutOfRangeException:
                message = "Индекс находится вне границ массива.";
                break;
            case DivideByZeroException:
                message = "Деление на ноль.";
                break;
            default:
                message = ex.Message;
                break;
        }

        Console.WriteLine(message);
    }
}