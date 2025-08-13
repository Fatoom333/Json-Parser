namespace Project3_1;

using System.Collections;
using System.Collections.Generic;

public class ConversionHandler
{
    
    public static Dictionary<string, int> ToDictionaryStringInt(object input)
    {
        if (input is IDictionary dict)
        {
            Dictionary<string, int> result = new Dictionary<string, int>();
            
            foreach (DictionaryEntry entry in dict)
            {
                if (entry.Key is string key)
                {
                    int value = 0;
                    if (entry.Value is int i) value = i;
                    else if (int.TryParse(entry.Value?.ToString(), out int intValue)) value = intValue;
                    result[key] = value;
                }
            }
            return result;
        }
        return null;
    }
    
    public static Dictionary<string, string> ToDictionaryStringString(object input)
    {
        if (input is IDictionary dict)
        {
            Dictionary<string, string> result = new Dictionary<string, string>();
            foreach (DictionaryEntry entry in dict)
            {
                if (entry.Key is string key) result[key] = entry.Value?.ToString();
            }
            return result;
        }
        return null;
    }

    
    public static Dictionary<string, object> ToDictionaryStringObject(object input)
    {
        if (input is IDictionary dict)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();
            foreach (DictionaryEntry entry in dict)
            {
                if (entry.Key is string key) result[key] = entry.Value;
            }
            return result;
        }
        return null;
    }

    public static List<object> ToListOfObject(object input)
    {
        
        if (input is IEnumerable enumerable)
        {
            List<object> list = new List<object>();
            foreach (var item in enumerable) list.Add(item);
            return list;
        }
        return null;
    }

    public static List<string> ToListOfString(object input)
    {
        if (input is IEnumerable enumerable)
        {
            List<string> list = new List<string>();
            foreach (var item in enumerable) list.Add(item?.ToString());
            return list;
        }
        return null;
    }
    
    public static List<Dictionary<string, object>> ToListOfDictionaryStringObject(object input)
    {
        if (input is IEnumerable enumerable)
        {
            List<Dictionary<string, object>> list = new List<Dictionary<string, object>>();
            foreach (var item in enumerable)
            {
                if (item is IDictionary dict)
                {
                    Dictionary<string, object> convertedDict = new Dictionary<string, object>(ToDictionaryStringObject(dict));
                    if (convertedDict != null) list.Add(convertedDict);
                }
            }
            return list;
        }
        return null;
    }
    
    public static List<Dictionary<string, string>> ToListOfDictionaryStringString(object input)
    {
        if (input is IEnumerable enumerable)
        {
            List<Dictionary<string, string>> list = new List<Dictionary<string, string>>();
            foreach (var item in enumerable)
            {
                if (item is IDictionary dict)
                {
                    Dictionary<string, string> convertedDict = new Dictionary<string, string>(ToDictionaryStringString(dict));
                    if (convertedDict != null) list.Add(convertedDict);
                }
            }
            return list;
        }
        return null;
    }
}