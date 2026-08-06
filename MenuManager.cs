using ConsoleToolBox.Interfaces;
using Spectre.Console;

namespace ConsoleToolBox;

public class MenuManager : IPrintable
{
    private string? _rawChoice;
    private static readonly List<string> Options =
    [
        "Disk Analyzer",
        "RAM Analyzer",
        "Network Analyzer",
        "Process Analyzer",
        "Exit"
    ];

    private readonly SelectionPrompt<string> _prompt = new SelectionPrompt<string>()
        .Title("[cyan]Choose the [bold]tool[/][/]:")
        .WrapAround()   // permette di navigare tra le opzioni in modo circolare
        .HighlightStyle(new Style(Color.Green, null, Decoration.Bold))
        .AddChoices(Options);

    ///<summary>Prompta il menu all'utente</summary>
    ///<returns>Codice numerico della scelta</returns> 
    public int Print()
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
            "Exit" => 5,
            _ => 0
        };
        
        // echo della scelta
        AnsiConsole.MarkupLine($"\nYou chose [green]{_rawChoice}[/]!");

        return choice;
    }

}