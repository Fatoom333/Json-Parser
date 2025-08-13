namespace Project3_1;
using System.Globalization;

public class FilterHandler
{
    private JsonHandler jsonHandler;

    public FilterHandler(JsonHandler jsonHandler)
    {
        this.jsonHandler = jsonHandler;
    }
    
    public void Filter()
    {
        List<string> filterFields = new List<string>(jsonHandler.Json.First().GetFilterableAndSortableFields());
        PrintFilterableFields(filterFields);
        string fieldToFilter = GetFilterField(filterFields);
        Type fieldType = jsonHandler.Json.First().GetFieldType(fieldToFilter);
        List<object> criteria = new List<object>(GetFilterCriteria(fieldType));
        PrintFilteredRecipes(fieldToFilter, criteria);
    }
    
    private void PrintFilterableFields(List<string> filterFields)
    {
        Console.WriteLine("Возможные поля для фильтрации:");
        foreach (string field in filterFields)
        {
            Console.Write(field + " ");
        }

        Console.WriteLine();
    }

    private string GetFilterField(List<string> filterFields)
    {
        string userInput;
        
        Console.WriteLine("Введите поле, которое нужно отфильтровать");
        do
        {
            userInput = Console.ReadLine();
        } while (!filterFields.Contains(userInput));
        
        return userInput;
    }

    private List<object> GetFilterCriteria(Type fieldType)
    {
        List<string> criteria = new List<string>();
        List<object> criteriaList = new List<object>();
        string userInput;

        Console.WriteLine($"Введите все значения, которые должны содержаться в указанном поле \nВсе значения должны быть типа {fieldType} \nОБЯЗАТЕЛЬНО, через Enter \nЧтобы остановить нажмите Esc");
        do
        {
            userInput = Console.ReadLine();
            if (userInput != null)
            {
                criteria.Add(userInput);
            }
        } while (Console.ReadKey(true).Key != ConsoleKey.Backspace);

        foreach (string cr in criteria)
        {
            if (!CanConvert(cr, fieldType, out object? converted))
                throw new InputParseException("Все критерии должны быть одного типа, соответсвующее полю");
            criteriaList.Add(converted);
        }
        return criteriaList;
    }
    
    private void PrintFilteredRecipes(string fieldToFilter, List<object> criteria)
    {
        Console.Clear();
        foreach (Recipe recipe in jsonHandler.Json)
        {
            if (!recipe.IsFieldNull(fieldToFilter) && criteria.Any(c =>
                {
                    var recipeValue = recipe[fieldToFilter]?.ToString();

                    if (int.TryParse(recipeValue, out int intRecipeValue) &&
                        int.TryParse(c.ToString(), out int intCriteriaValue))
                    {
                        return intCriteriaValue == intRecipeValue;
                    }
                    
                    return recipeValue.Contains(c.ToString());
                }))
                Console.WriteLine(recipe);
        }
    }

    private static bool CanConvert(string userInput, Type targetType, out object? converted)
    {
        if (targetType == typeof(string))
        {
            converted = userInput;
            return true;
        }
        else if (targetType == typeof(int?) && int.TryParse(userInput, out int intValue))
        {
            converted = intValue;
            return true;
        }
        else if (targetType == typeof(bool?) && bool.TryParse(userInput, out bool boolValue))
        {
            converted = boolValue;
            return true;
        }
        else
        {
            converted = null;
            return false;
        }
    }
}