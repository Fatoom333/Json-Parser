namespace Project3_1;
using JsonParser;

public class JsonHandler
{
    private List<Recipe> json;

    public JsonHandler()
    {
        json = new List<Recipe>();
    }

    public JsonHandler(string userInput)
    {
        string jsonText = StreamController.JsonRead(userInput);
        JsonParse parser = new JsonParse();
        this.json = new List<Recipe>();
        var json = parser.Parse(jsonText) as Dictionary<string, object>;
        
        foreach (List<object> recipes in json.Values)
        {
            foreach (var recipe in recipes)
            {
                Recipe recipeObj = new Recipe(recipe as Dictionary<string, object>);
                this.json.Add(recipeObj);   
            }
        }
    }

    public List<Recipe> Json
    {
        get => json;
    }
    
    public Recipe? GetRecipeById(string recipeId)
    {
        foreach (Recipe recipe in json)
        {
            if (recipe["id"]?.ToString() == recipeId)
            {
                return recipe;
            }
        }
        
        return null;
    }
    
    
    public override string ToString()
    {
        IEnumerable<string> recipesAsStrings = json.Select(recipe => recipe.ToString()); 
        return "{ \"recipes\" : [\n                   " +
               string.Join(",\n", recipesAsStrings) +
               "\n                    ]\n}";
    }
}