using System.ComponentModel;
using ConsoleToolBox;
using System.Runtime.InteropServices;
using Spectre.Console;
using ConsoleToolBox.Linux;

namespace ConsoleToolBox.RAMAnalyzer;

public class RamAnalyzer
{
    public static async Task OS_detection()
    {
        // Status spinner for work
        AnsiConsole.Status()
            .Spinner(Spinner.Known.Aesthetic) //Test custom spinner animation
            .Start("Loading information about OS...", ctx => { Thread.Sleep(2500); });

        AnsiConsole.MarkupLine($"OS detected: [aqua]{RuntimeInformation.OSDescription}[/]\n");
        AnsiConsole.MarkupLine($"Architecture detected: [aqua]{RuntimeInformation.OSArchitecture}[/]\n");

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows)) //Windows
        {
            AnsiConsole.MarkupLine($"Detected Windows");
            Thread.Sleep(1000);

        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux)) //Linux
        {
            AnsiConsole.MarkupLine($"Detected Linux");
            Thread.Sleep(1000);
            await LinuxProcessesView.RunAsync();
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX)) //macOS
        {
            AnsiConsole.MarkupLine($"Detected macOS");
            Thread.Sleep(1000);

        }
        else
        {
            AnsiConsole.MarkupLine($"OS not detected");
            Thread.Sleep(1000);
        }
    }
}