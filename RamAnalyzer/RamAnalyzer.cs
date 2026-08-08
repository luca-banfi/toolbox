using System.ComponentModel;
using ConsoleToolBox;
using Spectre.Console.Cli;
using System.Runtime.InteropServices;

namespace ConsoleToolBox.RAMAnalyzer;

public class RamAnalyzer
{
        // Status spinner for work
    AnsiConsole.Status()
        .SpinnerStyle(Style.Aesthetic("yellow")) //Test custom spinner animation
        .Start("Loading informatio about OS...", ctx =>
        {
            Thread.Sleep(2500);
        });
  
    AnsiConsole.MarkupLine($"OS detected: [aqua]{RuntimeInformation.OSDescription}[/]\n");
    AnsiConsole.MarkupLine($"Architecture detected: [aqua]{RuntimeInformation.OSArchitecture}[/]\n");
    
    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))    //Windows
    {
        AnsiConsole.MarkupLine($"Detected Windows");
        Thread.Sleep(1000);
        await LinuxTopProcessesView.RunAsync();
    }
    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))    //Linux
    {
        AnsiConsole.MarkupLine($"Detected Linux");
        
    }
    else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))    //macOS
    {
        AnsiConsole.MarkupLine($"Detected macOS");
        
    }
    else
    {
    AnsiConsole.MarkupLine($"OS not detected");
    }
}namespace ConsoleToolBox.RAMAnalyzer;

public class RamAnalyzer
{
    //test
}
