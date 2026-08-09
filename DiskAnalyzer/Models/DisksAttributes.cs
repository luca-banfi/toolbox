using Spectre.Console;

namespace ConsoleToolBox.DiskAnalyzer.Models;

public class DisksAttributes(List<DriveInfo?>? drive)
{
    private List<DriveInfo?>? DiskInfoList { get; } = drive;

    // Costruttore vuoto
    public DisksAttributes() : this(null) {}

    /// <summary>
    /// Stampa a terminale la tabella basilare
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
        // TODO
    }
    
    
    /// <summary>
    /// Formatta il valore in Byte in un multiplo più comodo
    /// </summary>
    /// <param name="bytes">Valore in byte da formattare</param>
    /// <returns>La stringa con il valore formattato</returns>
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