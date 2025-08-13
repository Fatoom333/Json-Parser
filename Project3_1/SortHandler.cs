namespace Project3_1;
using System.Globalization;

public class SortHandler
{
    private JsonHandler jsonHandler;

    public SortHandler(JsonHandler jsonHandler)
    {
        this.jsonHandler = jsonHandler;
    }

    public void Sort()
    {
        List<string> sortFields = new List<string>(jsonHandler.Json.First().GetFilterableAndSortableFields());
        PrintSortableFields(sortFields);
        string fieldToSort = GetSortField(sortFields);
        int side = GetSortCriteria();
        PrintSortedFields(fieldToSort, side);
    }

    private void PrintSortableFields(List<string> sortFields)
    {
        Console.WriteLine("Возможные поля для сортировки");
        foreach (string field in sortFields)
        {
            Console.Write(field + " ");
        }

        Console.WriteLine();
    }

    private string GetSortField(List<string> sortFields)
    {
        string userInput;

        Console.WriteLine("Введите поле, которое нужно отсортировать");
        do
        {
            userInput = Console.ReadLine();
        } while (!sortFields.Contains(userInput));
        
        return userInput;
    }

    private int GetSortCriteria()
    {
        int criteria;
        string userInput;

        Console.WriteLine("1: Сортировать по убыванию");
        Console.WriteLine("2: Сортировать по возрастанию");
        do
        {
            userInput = Console.ReadLine();
        } while (!int.TryParse(userInput, out criteria) && !(criteria == 1 || criteria == 2));
        
        return criteria;
    }

    private void PrintSortedFields(string fieldToSort, int side)
    {
        List<Recipe> sortedRecipes;
        
        switch (side)
        {
            case 1:
                sortedRecipes = jsonHandler.Json.OrderByDescending(recipe => recipe[fieldToSort]).ToList();
                break;
            
            case 2:
                sortedRecipes = jsonHandler.Json.OrderBy(recipe => recipe[fieldToSort]).ToList();
                break;
            
            default:
                Console.WriteLine("Некорректный критерий сортировки");
                return;
        }
        Console.Clear();
        Console.WriteLine("Отсортированный список рецептов:");
        foreach (var recipe in sortedRecipes)
        {
            Console.WriteLine(recipe.ToString());
        }
    }
}