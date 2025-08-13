using System.Text;

namespace Project3_1;

public class StreamController
{
    private static StreamReader _reader;
    private static StreamWriter _writer;

    
    public static string JsonRead(string userInput)
    {
        bool isConsole = InputSet(userInput);
        
        if (isConsole) return userInput;
        
        using (_reader)
        {
            return _reader.ReadToEnd();
        }
    }
    
    public static void JsonWrite(string userInput, string output = null)
    {
        bool isConsole = OutputSet(userInput);

        if (isConsole)
        {
            Console.WriteLine(userInput);
        }
        else
        {
            using (_writer)
            {
                _writer.WriteLine(output);
            }
        }
    }
    
    public static void ConsoleStandardInput()
    {
        Console.SetIn(new StreamReader(Console.OpenStandardInput()));
    }

    public static void ConsoleStandardOutput()
    {
        Console.SetOut(new StreamWriter(Console.OpenStandardOutput()));
    }
    
    private static bool InputSet(string userInput)
    {
        if (Path.IsPathFullyQualified(userInput))
        {
            _reader = new StreamReader(userInput, Encoding.UTF8);
            Console.SetIn(_reader);
            return false;
        }
        else
        {
            _reader = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
            Console.SetIn(_reader);
            return true;
        }
    }

    private static bool OutputSet(string userInput)
    {
        if (Path.IsPathFullyQualified(userInput))
        {
            _writer = new StreamWriter(userInput, false, Encoding.UTF8);
            Console.SetOut(_writer);
            return false;
        }
        else
        {
            _writer = new StreamWriter(Console.OpenStandardOutput(), Encoding.UTF8);
            Console.SetOut(_writer);
            return true;
        }
    }
}