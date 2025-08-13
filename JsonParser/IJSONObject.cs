namespace JsonParser;

using System;
using System.Collections.Generic;

public interface IJSONObject
{
    /// <summary>
    /// Возвращает коллекцию строк, представляющую имена всех полей объекта JSON.
    /// </summary>
    IEnumerable<string> GetAllFields();

    /// <summary>
    /// Возвращает значение поля с указанным именем в формате строки. Возвращает null, если поле отсутствует.
    /// </summary>
    /// <param name="fieldName">Имя поля</param>
    /// <returns>Значение поля или null</returns>
    string GetField(string fieldName);

    /// <summary>
    /// Присваивает значение полю с указанным именем. Генерирует исключение KeyNotFoundException, если указанного поля не существует.
    /// </summary>
    /// <param name="fieldName">Имя поля</param>
    /// <param name="value">Значение</param>
    void SetField(string fieldName, string value);
}