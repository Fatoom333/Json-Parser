namespace Project3_1;

using System.Text;
using System.Collections;
using System.Collections.Generic;

public struct Recipe
{
    private bool? ambittable;
    private bool? craftable;
    private bool? hintonly;
    private bool? notable;
    private int? warmup;
    private string actionid;
    private string audiooneshot;
    private string comments;
    private string desc;
    private string ending;
    private string id;
    private string inherits;
    private string label;
    private string startdescription;
    private List<Dictionary<string, string>> alt;
    private Dictionary<string, int> aspects;
    private Dictionary<string, int> deckeffects;
    private Dictionary<string, int> effects;
    private Dictionary<string, int> extantreqs;
    private Dictionary<string, object> fx;
    private Dictionary<string, string> fxreqs;
    private Dictionary<string, object> internaldeck;
    private List<object> linked;
    private List<Dictionary<string, object>> mutations;
    private List<Dictionary<string, object>> preslots;
    private Dictionary<string, int> purge;
    private Dictionary<string, int> reqs;
    private List<Dictionary<string, object>> slots;
    private Dictionary<string, int> xpans;
    private List<string> achievements;

    public Recipe(Dictionary<string, object> recipe)
    {
        foreach (KeyValuePair<string, object> kvp in recipe)
        {
            switch (kvp.Key.ToLower())
            {
                case nameof(ambittable):
                    ambittable = kvp.Value as bool?; 
                    break;
                case nameof(craftable):
                    craftable = kvp.Value as bool?;
                    break;
                case nameof(hintonly):
                    hintonly = kvp.Value as bool?;
                    break;
                case nameof(notable):
                    notable = kvp.Value as bool?;
                    break;
                case nameof(warmup):
                    warmup = kvp.Value as int?;
                    break;
                case nameof(actionid):
                    actionid = kvp.Value as string;
                    break;
                case nameof(audiooneshot):
                    audiooneshot = kvp.Value as string;
                    break;
                case nameof(comments):
                    comments = kvp.Value as string;
                    break;
                case nameof(desc):
                    desc = kvp.Value as string;
                    break;
                case nameof(ending):
                    ending = kvp.Value as string;
                    break;
                case nameof(id):
                    id = kvp.Value as string;
                    break;
                case nameof(inherits):
                    inherits = kvp.Value as string;
                    break;
                case nameof(label):
                    label = kvp.Value as string;
                    break;
                case nameof(startdescription):
                    startdescription = kvp.Value as string;
                    break;
                case nameof(alt):
                    alt = ConversionHandler.ToListOfDictionaryStringString(kvp.Value);
                    break;
                case nameof(aspects):
                    aspects = ConversionHandler.ToDictionaryStringInt(kvp.Value);
                    break;
                case nameof(deckeffects):
                    deckeffects = ConversionHandler.ToDictionaryStringInt(kvp.Value);
                    break;
                case nameof(effects):
                    effects = ConversionHandler.ToDictionaryStringInt(kvp.Value);
                    break;
                case nameof(extantreqs):
                    extantreqs = ConversionHandler.ToDictionaryStringInt(kvp.Value);
                    break;
                case nameof(fx):
                    fx = ConversionHandler.ToDictionaryStringObject(kvp.Value);
                    break;
                case nameof(fxreqs):
                    fxreqs = ConversionHandler.ToDictionaryStringString(kvp.Value);
                    break;
                case nameof(internaldeck):
                    internaldeck = ConversionHandler.ToDictionaryStringObject(kvp.Value);
                    break;
                case nameof(linked):
                    linked = ConversionHandler.ToListOfObject(kvp.Value);
                    break;
                case nameof(mutations):
                    mutations = ConversionHandler.ToListOfDictionaryStringObject(kvp.Value);
                    break;
                case nameof(preslots):
                    preslots = ConversionHandler.ToListOfDictionaryStringObject(kvp.Value);
                    break;
                case nameof(purge):
                    purge = ConversionHandler.ToDictionaryStringInt(kvp.Value);
                    break;
                case nameof(reqs):
                    reqs = ConversionHandler.ToDictionaryStringInt(kvp.Value);
                    break;
                case nameof(slots):
                    slots = ConversionHandler.ToListOfDictionaryStringObject(kvp.Value);
                    break;
                case nameof(xpans):
                    xpans = ConversionHandler.ToDictionaryStringInt(kvp.Value);
                    break;
                case nameof(achievements):
                    achievements = ConversionHandler.ToListOfString(kvp.Value);
                    break;
            }
        }
    }
    
    
    public object? this[string fieldName]
    {
        get
        {
            switch (fieldName.ToLower())
            {
                case nameof(ambittable):
                    return ambittable;
                case nameof(craftable):
                    return craftable;
                case nameof(hintonly):
                    return hintonly;
                case nameof(notable):
                    return notable;
                case nameof(warmup):
                    return warmup;
                case nameof(actionid):
                    return actionid;
                case nameof(audiooneshot):
                    return audiooneshot;
                case nameof(comments):
                    return comments;
                case nameof(desc):
                    return desc;
                case nameof(ending):
                    return ending;
                case nameof(id):
                    return id;
                case nameof(inherits):
                    return inherits;
                case nameof(label):
                    return label;
                case nameof(startdescription):
                    return startdescription;
                case nameof(alt):
                    return alt;
                case nameof(aspects):
                    return aspects;
                case nameof(deckeffects):
                    return deckeffects;
                case nameof(effects):
                    return effects;
                case nameof(extantreqs):
                    return extantreqs;
                case nameof(fx):
                    return fx;
                case nameof(fxreqs):
                    return fxreqs;
                case nameof(internaldeck):
                    return internaldeck;
                case nameof(linked):
                    return linked;
                case nameof(mutations):
                    return mutations;
                case nameof(preslots):
                    return preslots;
                case nameof(purge):
                    return purge;
                case nameof(reqs):
                    return reqs;
                case nameof(slots):
                    return slots;
                case nameof(xpans):
                    return xpans;
                case nameof(achievements):
                    return achievements;
                default:
                    throw new ArgumentException($"Поле '{fieldName}' не существует");
            }
        }
}
    
    public List<string> GetFilterableAndSortableFields()
    {
        List<string> fields = new List<string>();
        fields.Add(nameof(ambittable));
        fields.Add(nameof(craftable));
        fields.Add(nameof(hintonly));
        fields.Add(nameof(notable));
        fields.Add(nameof(warmup));
        fields.Add(nameof(actionid));
        fields.Add(nameof(audiooneshot));
        fields.Add(nameof(comments));
        fields.Add(nameof(desc));
        fields.Add(nameof(ending));
        fields.Add(nameof(id));
        fields.Add(nameof(inherits));
        fields.Add(nameof(label));
        fields.Add(nameof(startdescription));
        
        return fields;
    }
    
    
    
    public Type GetFieldType(string fieldName)
    {
        switch (fieldName.ToLower())
        {
            case nameof(ambittable):
                return typeof(bool?);
            case nameof(craftable):
                return typeof(bool?);
            case nameof(hintonly):
                return typeof(bool?);
            case nameof(notable):
                return typeof(bool?);
            case nameof(warmup):
                return typeof(int?);
            case nameof(actionid):
                return typeof(string);
            case nameof(audiooneshot):
                return typeof(string);
            case nameof(comments):
                return typeof(string);
            case nameof(desc):
                return typeof(string);
            case nameof(ending):
                return typeof(string);
            case nameof(id):
                return typeof(string);
            case nameof(inherits):
                return typeof(string);
            case nameof(label):
                return typeof(string);
            case nameof(startdescription):
                return typeof(string);
            default:
                throw new ArgumentException($"Поле '{fieldName}' не существует или с ним невозможно работать");
        }
    }
    
    public bool IsFieldNull(string fieldName)
    {
        switch (fieldName.ToLower())
        {
            case nameof(ambittable):
                return ambittable == null;
            case nameof(craftable):
                return craftable == null;
            case nameof(hintonly):
                return hintonly == null;
            case nameof(notable):
                return notable == null;
            case nameof(warmup):
                return warmup == null;
            case nameof(actionid):
                return actionid == null;
            case nameof(audiooneshot):
                return audiooneshot == null;
            case nameof(comments):
                return comments == null;
            case nameof(desc):
                return desc == null;
            case nameof(ending):
                return ending == null;
            case nameof(id):
                return id == null;
            case nameof(inherits):
                return inherits == null;
            case nameof(label):
                return label == null;
            case nameof(startdescription):
                return startdescription == null;
            default:
                throw new ArgumentException($"Поле '{fieldName}' не существует или с ним невозможно работать");
        }
}
    
    public override string ToString()
    {
        Dictionary<string, object> recipe = new Dictionary<string, object>
        {
            { nameof(ambittable), ambittable },
            { nameof(craftable), craftable },
            { nameof(hintonly), hintonly },
            { nameof(notable), notable },
            { nameof(warmup), warmup },
            { nameof(actionid), actionid },
            { nameof(audiooneshot), audiooneshot },
            { nameof(comments), comments },
            { nameof(desc), desc },
            { nameof(ending), ending },
            { nameof(id), id },
            { nameof(inherits), inherits },
            { nameof(label), label },
            { nameof(startdescription), startdescription },
            { nameof(alt), alt },
            { nameof(aspects), aspects },
            { nameof(deckeffects), deckeffects },
            { nameof(effects), effects },
            { nameof(extantreqs), extantreqs },
            { nameof(fx), fx },
            { nameof(fxreqs), fxreqs },
            { nameof(internaldeck), internaldeck },
            { nameof(linked), linked },
            { nameof(mutations), mutations },
            { nameof(preslots), preslots },
            { nameof(purge), purge },
            { nameof(reqs), reqs },
            { nameof(slots), slots },
            { nameof(xpans), xpans },
            { nameof(achievements), achievements }
        };

        return DictionaryAsString(recipe);
    }
    
    public static string DictionaryAsString(Dictionary<string, object>? dict, int indent = 0)
    {
        var sb = new StringBuilder();

        if (dict == null || dict.Count == 0) return sb.ToString();
        
        foreach (KeyValuePair<string, object> kvp in dict)
        {
            if (kvp.Value != null)
            {
                sb.Append(new string(' ', indent * 2));
                sb.Append($"\"{kvp.Key}\" : ");

                if (kvp.Value is IDictionary)
                {
                    sb.AppendLine("{");
                    sb.Append(DictionaryAsString(ConversionHandler.ToDictionaryStringObject(kvp.Value), indent + 1));
                    sb.Append(new string(' ', indent * 2));
                    sb.AppendLine("}");
                }
                else if (kvp.Value is IList list)
                {
                    sb.AppendLine("[");
                    foreach (var item in list)
                    {
                        if (item is IDictionary)
                        {
                            sb.Append(new string(' ', (indent + 1) * 2));
                            sb.AppendLine("{");
                            sb.Append(DictionaryAsString(ConversionHandler.ToDictionaryStringObject(item), indent + 2));
                            sb.Append(new string(' ', (indent + 1) * 2));
                            sb.AppendLine("},");
                        }
                        else
                        {
                            sb.Append(new string(' ', (indent + 1) * 2));
                            sb.AppendLine(item + ",");
                        }
                    }
                    sb.Append(new string(' ', indent * 2));
                    sb.AppendLine("]");
                }
                else
                {
                    sb.AppendLine($"\"{kvp.Value?.ToString()}\"");
                }
            }
        }
            

        return sb.ToString();
    }
}