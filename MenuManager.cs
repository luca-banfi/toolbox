using Spectre.Console;

namespace ConsoleToolBox;

public class MenuManager
{
    private string? _rawChoice = null;
    private static readonly List<string> Options =
    [
        "Disk Analyzer",
        "RAM Analyzer",
        "Network Analyzer",
        "Process Analyzer"
    ];

    private readonly SelectionPrompt<string> _prompt = new SelectionPrompt<string>()
        .Title("Choose the tool")
        .AddChoices(Options);

    public int PromptMenu()
    {
        // legge la scelta dall'utente
        _rawChoice = AnsiConsole.Prompt(_prompt);
        
        // mappa la scelta in un int
        int choice = _rawChoice switch
        {
            "Disk Analyzer" => 1,
            "RAM Analyzer" => 2,
            "Network Analyzer" => 3,
            "Process Analyzer" => 4,
            _ => 0
        };
        
        // echo della scelta
        Console.WriteLine($"\nYou chose {_rawChoice}!");

        return choice;
    }

}