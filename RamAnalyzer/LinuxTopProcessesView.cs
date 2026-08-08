using System.ComponentModel;
using ConsoleToolBox;
using Spectre.Console.Cli;
using System.Runtime.InteropServices;

namespace ConsoleToolBox.LinuxTopProcessesView;


static class LinuxTopProcessesView
{
    public static async Task RunAsync()
    {
        AnsiConsole.MarkupLine("[bold green]Top 5 processi per uso RAM[/]  —  Premi [yellow]Ctrl+C[/] per uscire\n");
 
        var table = new Table().Border(TableBorder.Rounded).Expand();
        table.AddColumn("Processo");
        table.AddColumn(new TableColumn("PID").Centered());
        table.AddColumn(new TableColumn("RAM (MB)").RightAligned());
 
        await AnsiConsole.Live(table)
            .StartAsync(async ctx =>
            {
                while (true)
                {
                    var top5 = ProcessRamReader.GetTopProcesses(5);
 
                    table.Rows.Clear();
                    foreach (var (name, pid, megabytes) in top5)
                        table.AddRow(name, pid.ToString(), $"{megabytes:0.0}");
 
                    ctx.Refresh();
 
                    await Task.Delay(1500);
                }
            });
    }
}
 
