namespace Project3_1;
using System.Text;

using ClosedXML.Excel;

public class ExelConvert
{
    private JsonHandler jsonHandler;

    public ExelConvert(JsonHandler jsonHandler)
    {
        this.jsonHandler = jsonHandler;
    }
    
    public void ConvertToExcel(string path)
    {
        XLWorkbook workbook = new XLWorkbook();
        IXLWorksheet worksheet = workbook.Worksheets.Add("Recipes");

        int currentRow = 1;
        worksheet.Cell(currentRow, 1).Value = "ambittable";
        worksheet.Cell(currentRow, 2).Value = "craftable";
        worksheet.Cell(currentRow, 3).Value = "hintonly";
        worksheet.Cell(currentRow, 4).Value = "notable";
        worksheet.Cell(currentRow, 5).Value = "warmup";
        worksheet.Cell(currentRow, 6).Value = "actionid";
        worksheet.Cell(currentRow, 7).Value = "audiooneshot";
        worksheet.Cell(currentRow, 8).Value = "comments";
        worksheet.Cell(currentRow, 9).Value = "desc";
        worksheet.Cell(currentRow, 10).Value = "ending";
        worksheet.Cell(currentRow, 11).Value = "id";
        worksheet.Cell(currentRow, 12).Value = "inherits";
        worksheet.Cell(currentRow, 13).Value = "label";
        worksheet.Cell(currentRow, 14).Value = "startdescription";
        worksheet.Cell(currentRow, 15).Value = "alt";
        worksheet.Cell(currentRow, 16).Value = "aspects";
        worksheet.Cell(currentRow, 17).Value = "deckeffects";
        worksheet.Cell(currentRow, 18).Value = "effects";
        worksheet.Cell(currentRow, 19).Value = "extantreqs";
        worksheet.Cell(currentRow, 20).Value = "fx";
        worksheet.Cell(currentRow, 21).Value = "fxreqs";
        worksheet.Cell(currentRow, 22).Value = "internaldeck";
        worksheet.Cell(currentRow, 23).Value = "linked";
        worksheet.Cell(currentRow, 24).Value = "mutations";
        worksheet.Cell(currentRow, 25).Value = "preslots";
        worksheet.Cell(currentRow, 26).Value = "purge";
        worksheet.Cell(currentRow, 27).Value = "reqs";
        worksheet.Cell(currentRow, 28).Value = "slots";
        worksheet.Cell(currentRow, 29).Value = "xpans";
        worksheet.Cell(currentRow, 30).Value = "achievements";

        foreach (Recipe recipe in jsonHandler.Json)
        {
            currentRow++;

            worksheet.Cell(currentRow, 1).Value = recipe["ambittable"]?.ToString();
            worksheet.Cell(currentRow, 2).Value = recipe["craftable"]?.ToString();
            worksheet.Cell(currentRow, 3).Value = recipe["hintonly"]?.ToString();
            worksheet.Cell(currentRow, 4).Value = recipe["notable"]?.ToString();
            worksheet.Cell(currentRow, 5).Value = recipe["warmup"]?.ToString();
            worksheet.Cell(currentRow, 6).Value = recipe["actionid"]?.ToString();
            worksheet.Cell(currentRow, 7).Value = recipe["audiooneshot"]?.ToString();
            worksheet.Cell(currentRow, 8).Value = recipe["comments"]?.ToString();
            worksheet.Cell(currentRow, 9).Value = recipe["desc"]?.ToString();
            worksheet.Cell(currentRow, 10).Value = recipe["ending"]?.ToString();
            worksheet.Cell(currentRow, 11).Value = recipe["id"]?.ToString();
            worksheet.Cell(currentRow, 12).Value = recipe["inherits"]?.ToString();
            worksheet.Cell(currentRow, 13).Value = recipe["label"]?.ToString();
            worksheet.Cell(currentRow, 14).Value = recipe["startdescription"]?.ToString();
            worksheet.Cell(currentRow, 15).Value = ListDictAsString(recipe["alt"] as List<Dictionary<string, object>>);
            worksheet.Cell(currentRow, 16).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["aspects"]));
            worksheet.Cell(currentRow, 17).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["deckeffects"]));
            worksheet.Cell(currentRow, 18).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["effects"]));
            worksheet.Cell(currentRow, 19).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["extantreqs"]));
            worksheet.Cell(currentRow, 20).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["fx"]));
            worksheet.Cell(currentRow, 21).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["fxreqs"]));
            worksheet.Cell(currentRow, 22).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["internaldeck"]));
            worksheet.Cell(currentRow, 23).Value =
                ListDictAsString(ConversionHandler.ToListOfDictionaryStringObject(recipe["linked"]));
            worksheet.Cell(currentRow, 24).Value =
                ListDictAsString(ConversionHandler.ToListOfDictionaryStringObject(recipe["mutations"]));
            worksheet.Cell(currentRow, 25).Value =
                ListDictAsString(ConversionHandler.ToListOfDictionaryStringObject(recipe["preslots"]));
            worksheet.Cell(currentRow, 26).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["purge"]));
            worksheet.Cell(currentRow, 27).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["reqs"]));
            worksheet.Cell(currentRow, 28).Value =
                ListDictAsString(ConversionHandler.ToListOfDictionaryStringObject(recipe["slots"]));
            worksheet.Cell(currentRow, 29).Value =
                Recipe.DictionaryAsString(ConversionHandler.ToDictionaryStringObject(recipe["xpans"]));
            worksheet.Cell(currentRow, 30).Value =
                ListAsString(ConversionHandler.ToListOfString(recipe["achievements"]));
        }

        workbook.SaveAs(path);
    }

    public string ConvertToJson(string path, string worksheetName = "Recipes")
    {
        using XLWorkbook workbook = new XLWorkbook(path);
        IXLWorksheet worksheet = workbook.Worksheet(worksheetName);
        
        IXLRow headerRow = worksheet.Row(1);
        int lastCol = headerRow.LastCellUsed()?.Address.ColumnNumber ?? 0;
        int lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;
        List<Dictionary<string, object?>> recipes = new List<Dictionary<string, object?>>();
        
        for (int rowNumber = 2; rowNumber <= lastRow; rowNumber++)
        {
            Dictionary<string, object?> rowDict = new Dictionary<string, object?>();

            for (int colNumber = 1; colNumber <= lastCol; colNumber++)
            {
                string header = headerRow.Cell(colNumber).GetString();
                if (string.IsNullOrWhiteSpace(header)) continue;

                string cellValue = worksheet.Cell(rowNumber, colNumber).GetString().Trim();
                
                if (string.IsNullOrEmpty(cellValue))
                {
                    rowDict[header] = null;
                }
                else
                {
                    rowDict[header] = cellValue;
                }
            }
            
            if (rowDict.Count > 0) recipes.Add(rowDict);
        }
        
        return ListOfDictionariesToJson(recipes);
    }
    
    private string ListOfDictionariesToJson(List<Dictionary<string, object?>> list)
    {
        StringBuilder sb = new StringBuilder();
        
        if (list.Count == 0 || list == null) return sb.ToString();
        
        sb.Append("[");

        for (int i = 0; i < list.Count; i++)
        {
            sb.Append(DictionaryToJsonString(list[i]));
            if (i < list.Count - 1) sb.Append(",");
        }

        sb.Append("]");
        return sb.ToString();
    }
    
    private string DictionaryToJsonString(Dictionary<string, object?> dict)
    {
        StringBuilder sb = new StringBuilder();
        sb.Append("{");

        int index = 0;
        foreach (var kvp in dict)
        {
            sb.Append($"\"{EscapeString(kvp.Key)}\":");
            if (kvp.Value == null)
            {
                sb.Append("null");
            }
            else
            {
                sb.Append($"\"{EscapeString(kvp.Value.ToString())}\"");
            }

            // Если это не последний элемент, ставим запятую
            if (index < dict.Count - 1)
            {
                sb.Append(",");
            }
            index++;
        }

        sb.Append("}");
        return sb.ToString();
    }
    
    private string ListDictAsString(List<Dictionary<string, object>>? list)
    {
        StringBuilder sb = new StringBuilder();
        
        if (list != null)
        {
            foreach (Dictionary<string, object> dict in list)
            {
                sb.AppendLine(Recipe.DictionaryAsString(dict));
            }
        }
        
        return sb.ToString();
    }

    private string ListAsString(List<string>? list)
    {
        if (list != null) return string.Join(", ", list);
        return "";
    }
    
    

    /// <summary>
    /// Минимальное экранирование спецсимволов в строке (кавычки, обратный слеш, переносы строк).
    /// </summary>
    private string EscapeString(string s)
    {
        return s
            .Replace("\\", "\\\\")   // Сначала экранируем обратный слеш
            .Replace("\"", "\\\"")   // Затем кавычки
            .Replace("\r", "\\r")    // Переносы
            .Replace("\n", "\\n");
    }
}