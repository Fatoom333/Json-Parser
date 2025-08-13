namespace JsonParser;

using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

public class JsonParse
{
    private int index;
    private string json;

    /// <summary>
    /// Основной метод для парсинга текста JSON.
    /// </summary>
    /// <param name="jsonText">Строка, представляющая JSON</param>
    /// <returns>Объект, представляющий представление json в Dictionary<string, object></returns>
    public object Parse(string jsonText)
    {
        json = jsonText.Trim();
        index = 0;
        return ParseValue();
    }

    /// <summary>
    /// Определяет тип текущего значения в JSON и вызывает соответствующий метод парсинга
    /// </summary>
    /// <returns>Объект, представляющий значение в JSON</returns>
    private object ParseValue()
    {
        SkipWhiteSpace();

        if (json[index] == '{') return ParseDict();
        if (json[index] == '[') return ParseArray();
        if (json[index] == '"') return ParseString();
        if (char.IsDigit(json[index]) || json[index] == '-') return ParseNumber();
        if (json.Substring(index).StartsWith("null"))
        {
            index += 4;
            return null;
        }

        if (json.Substring(index).StartsWith("true"))
        {
            index += 4;
            return true;
        }

        if (json.Substring(index).StartsWith("false"))
        {
            index += 5;
            return false;
        }

        throw new IncorrectTokenException($"Некорректный токен на позиции {index}");
    }

    /// <summary>
    /// Парсит словарь
    /// </summary>
    /// <returns>Словарь ключ-значение</returns>
    private Dictionary<string, object> ParseDict()
    {
        Dictionary<string, object> dict = new Dictionary<string, object>();
        index++;
        SkipWhiteSpace();

        while (json[index] != '}')
        {
            string key = ParseString().ToLower();
            SkipWhiteSpace();

            if (json[index] != ':') throw new JsonStructureException($"Отсутсвие {':'} после ключа");
            index++;
            SkipWhiteSpace();

            dict[key] = ParseValue();
            SkipWhiteSpace();

            if (json[index] == ',') index++;
            SkipWhiteSpace();
        }

        index++;

        return dict;
    }

    /// <summary>
    /// Парсит список объектов
    /// </summary>
    /// <returns>Список объектов (List<object>)</returns>
    private List<object> ParseArray()
    {
        var list = new List<object>();
        index++;
        SkipWhiteSpace();

        while (json[index] != ']')
        {
            list.Add(ParseValue());
            SkipWhiteSpace();

            if (json[index] == ',') index++;
            SkipWhiteSpace();
        }

        index++;

        return list;
    }

    /// <summary>
    /// Парсит строку
    /// </summary>
    /// <returns>Распарсенная строка в виде объекта string</returns>
    private string ParseString()
    {
        StringBuilder sb = new StringBuilder();
        index++;

        while (json[index] != '"')
        {
            if (json[index] == '\\')
            {
                index++;
                if (json[index] == 'n') sb.Append('\n');
                else if (json[index] == 'r') sb.Append('\r');
                else sb.Append(json[index]);
            }
            else
            {
                sb.Append(json[index]);
            }

            index++;
        }

        index++;

        return sb.ToString();
    }

    /// <summary>
    /// Парсит числа
    /// </summary>
    /// <returns>Число в формате int или double</returns>
    private object ParseNumber()
    {
        int start = index;

        while (index < json.Length && (char.IsDigit(json[index]) || json[index] == '.' || json[index] == '-'))
        {
            index++;
        }

        string num = json.Substring(start, index - start);

        if (int.TryParse(num, out int intResult))
        {
            return intResult;
        }
        else if (double.TryParse(num, System.Globalization.CultureInfo.InvariantCulture, out double doubleResult))
        {
            return doubleResult;
        }

        throw new NumberParsingException($"Не удалось отпарсить число на позиции {index}: {num}");
    }

    /// <summary>
    /// Пропускает пробелы для перехода к следующему значимому элементу
    /// </summary>
    private void SkipWhiteSpace()
    {
        while (index < json.Length && char.IsWhiteSpace(json[index])) ++index;
    }
}