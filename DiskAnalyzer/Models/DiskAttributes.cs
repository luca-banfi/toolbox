using Spectre.Console;

namespace ConsoleToolBox.DiskAnalyzer.Models;

public class DiskAttributes(DriveInfo? drive)
{
    public DriveInfo? DiskInfo { get; } = drive;

    public DiskAttributes() : this(null) {}

    public void Print()
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("Disk Information");

        // colonne
        table
            .AddColumn("Type")
            .AddColumn("Label")
            .AddColumn("File System")
            .AddColumn("Free-Space")
            .AddColumn("Used-Space")
            .AddColumn("Total Volume Size");
        
        // righe
        if (DiskInfo != null)
            table
                .AddRow(
                    DiskInfo?.DriveType.ToString() ?? "Unknown",
                    DiskInfo?.VolumeLabel.ToString() ?? "",
                    DiskInfo?.DriveFormat.ToString() ?? "",
                    FormatSize(DiskInfo?.TotalFreeSpace ?? 0),
                    FormatSize((DiskInfo?.TotalSize - DiskInfo?.TotalFreeSpace) ?? 0),
                    FormatSize(DiskInfo?.TotalSize ?? 0)
                );
        
        AnsiConsole.Write(table);
    }
    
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

        return $"{number:n2} {suffixes[counter]}";
    }
}