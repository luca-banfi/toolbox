using ConsoleToolBox.DiskAnalyzer.Models;
using Spectre.Console;

namespace ConsoleToolBox.DiskAnalyzer;

public static class DiskAnalyzer
{
    private static List<DriveInfo?>? _disksInfo = new();

    private static readonly EnumerationOptions Options = new EnumerationOptions
    {
        RecurseSubdirectories = true,       // Attraversa tutte le sottocartelle
        IgnoreInaccessible = true,          // Ignora in automatico gli errori di permesso (UnauthorizedAccessException)
        AttributesToSkip = FileAttributes.ReparsePoint // FONDAMENTALE: Ignora i Link Simbolici (Symlink)
    };
    
    /// <summary>
    /// Fa uno scan generale dei volumi montati sul pc
    /// </summary>
    /// <returns>Un oggetto DisksAttributes</returns>
    /// <exception cref="DirectoryNotFoundException">Lancia l'eccezione se la cartella non viene trovata</exception>
    public static DisksAttributes Scan()
    {
        string[] validFileSystems = { 
            "ext4", "ext3", "ext2", "btrfs", "xfs", 
            "vfat", "fat32", "fat16", "fat", "ntfs", "exfat", "f2fs"
        };
        
        try
        {
            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                // controlla se il file system è valido (ignora file system virtuali e inaccessibili)
                if (drive.IsReady && validFileSystems.Contains(drive.DriveFormat.ToLower()))
                {
                    _disksInfo?.Add(drive);
                    Console.WriteLine($"found {drive.Name}, {drive.DriveFormat}");
                }
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        
        return new DisksAttributes(_disksInfo);
    }
    

}