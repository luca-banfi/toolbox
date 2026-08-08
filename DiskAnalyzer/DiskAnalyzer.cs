using ConsoleToolBox.DiskAnalyzer.Models;
using Spectre.Console;

namespace ConsoleToolBox.DiskAnalyzer;

public static class DiskAnalyzer
{
    private static DriveInfo? _diskInfo;

    private static readonly EnumerationOptions Options = new EnumerationOptions
    {
        RecurseSubdirectories = true,       // Attraversa tutte le sottocartelle
        IgnoreInaccessible = true,          // Ignora in automatico gli errori di permesso (UnauthorizedAccessException)
        AttributesToSkip = FileAttributes.ReparsePoint // FONDAMENTALE: Ignora i Link Simbolici (Symlink)
    };
    
    /// <summary>
    /// Fa uno scan generale del disco su cui monta la cartella *path*
    /// </summary>
    /// <param name="path">Il percorso della cartella da analizzare</param>
    /// <returns>Un oggetto DiskAttributes</returns>
    /// <exception cref="DirectoryNotFoundException">Lancia l'eccezione se la cartella non viene trovata</exception>
    public static DiskAttributes Scan(string path)
    {
        try
        {
            // Se la cartella non esiste lancia un eccezione
            if(!Directory.Exists(path)) throw new DirectoryNotFoundException();
            
            DirectoryInfo dirInfo = new DirectoryInfo(path);

            foreach (DriveInfo drive in DriveInfo.GetDrives())
            {
                if (drive.IsReady && drive.Name.Equals(path))
                {
                    _diskInfo = drive;
                }
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }
        
        return new DiskAttributes(_diskInfo);
    }
    

}