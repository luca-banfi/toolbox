using Spectre.Console;

namespace ConsoleToolBox.DiskAnalyzer.Models;

public class DisksAttributes(List<DriveInfo?>? drive)
{
    private List<DriveInfo?>? DiskInfoList { get; } = drive;

    // Costruttore vuoto
    public DisksAttributes() : this(null) {}

    /// <summary>
    /// Prints the basic table to the terminal.
    /// </summary>
    public void PrintBasicView()
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[green]Disks Information[/]");

        // colonne
        table
            .AddColumn("Type")
            .AddColumn("Mounted on")
            .AddColumn("Format")
            .AddColumn("Used", c => c.RightAligned())
            .AddColumn("Free", c => c.RightAligned())
            .AddColumn("Total", c => c.RightAligned());
        
        // righe
        if (DiskInfoList != null)
            foreach (var disk in DiskInfoList)
            {
                table
                    .AddRow(
                        disk?.DriveType.ToString() ?? "Unknown",
                        disk?.VolumeLabel.ToString() ?? "",
                        disk?.DriveFormat.ToString() ?? "",
                        FormatSize((disk?.TotalSize - disk?.TotalFreeSpace) ?? 0),
                        FormatSize(disk?.TotalFreeSpace ?? 0),
                        FormatSize(disk?.TotalSize ?? 0)
                    );
            }

        AnsiConsole.Write(table);
    }

    public void PrintChartView()
    {
        if (DiskInfoList != null)
        {
            foreach (var drive in DiskInfoList)
            {
                if (drive != null)
                {
                    var table = new Table().RoundedBorder();
                    
                    var chart = new BreakdownChart();
                    var used = drive.TotalSize - drive.TotalFreeSpace;
                    var total = drive.TotalSize;
                    var usedPercent = Math.Round((double)used / total * 100, 2);
                    var freePercent = Math.Round((double)drive.TotalFreeSpace / total * 100, 2);
                    var diskLabel = drive.VolumeLabel ?? "Unknown";
                    table.AddColumn(diskLabel);
                    
                    chart
                        .ShowPercentage()
                        .AddItem($"Used ({FormatSize(used)})", usedPercent, Color.Red)
                        .AddItem($"Free ({FormatSize(drive.TotalFreeSpace)})", freePercent, Color.Green);

                    table.AddRow(chart);
                    
                    AnsiConsole.Write(table);
                    AnsiConsole.WriteLine();
                }
            }
        }
    }

    public void PrintCompleteView()
    {
        // TODO
    }
    
    
    /// <summary>
    /// Formats a byte value into a more convenient unit.
    /// </summary>
    /// <param name="bytes">Byte value to format</param>
    /// <returns>The formatted value string</returns>
    private static string FormatSize(long bytes)
    {
        string[] suffixes = { "B", "KB", "MB", "GB", "TB" };
        int counter = 0;
        decimal number = bytes;

        while (Math.Round(number / 1024) >= 1)
        {
            number /= 1024;
            counter++;
        }

        return $"{number:n1} {suffixes[counter]}";
    }
}