using ConsoleToolBox.DiskAnalyzer.Models;
using Spectre.Console;

namespace ConsoleToolBox.DiskAnalyzer;

public static class DiskAnalyzer
{
    private static long _totalUsedSpace = 0;
    private static long _totalFilesVisited = 0;
    private static long _totalDiskSize = 0;
    

    // cartelle di sistema da escludere
    private static readonly string[] ExcludedDirectories = 
    {
        "/proc",
        "/sys",
        "/dev",
        "/run",
        "/mnt",
        "/media",
        "/lost+found"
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

            Console.WriteLine($"Directory: {path}");
            
            DirectoryInfo dirInfo = new DirectoryInfo(path);

            AnsiConsole.Status()
                .Start(
                "Analyzing subdirectories...",
                ctx =>
                {
                    DirectoryInfo rootDir = new DirectoryInfo("/");

                    foreach (DirectoryInfo dir in rootDir.EnumerateDirectories())
                    {

                        string fullPath = dir.FullName.ToLowerInvariant();

                        // se è una cartella di sistema viene esclusa
                        if (Array.Exists(ExcludedDirectories, fullPath.StartsWith))
                        {
                            
                            //Console.WriteLine($"Ignored system directory: [yellow]{dir.Name}[/]");
                            continue;
                        }

                        ctx.Status($"Reading subdirectory: [green]{dir.Name}[/]");

                        var drive = new DriveInfo(dir.FullName);

                        // ! Legge circa 7GB di troppo
                        // ! Da risolvere
                        ScanDirectory(dir, ref _totalUsedSpace, ref _totalFilesVisited, ctx);
                    }


                    AnsiConsole.Markup("[green]Operation completed[/]\n");
                }
            );

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex);
        }

        _totalDiskSize = GetDiskTotalSizeInBytes();
        
        return new DiskAttributes(_totalUsedSpace, _totalDiskSize, _totalFilesVisited);
    }


    /// <summary>
    /// Fa uno scan di tutte le sottocartelle della *dir*
    /// </summary>
    /// <param name="dir">DirectoryInfo della cartella di partenza</param>
    /// <param name="totalBytes">Riferimento alla variabile che conterrà l'uso totale dello spazio</param>
    /// <param name="totalFiles">Riferimento alla variabile che consterrà il numero di file analizzati</param>
    /// <param name="ctx">StatusContext</param>
    private static void ScanDirectory(DirectoryInfo dir, ref long totalBytes, ref long totalFiles, StatusContext ctx)
    {
        // opzioni per l'enumerazione dei file
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            AttributesToSkip = FileAttributes.ReparsePoint // Ignora symlinks
        };

        try
        {
            // ottiene l'enumeratore nel quale ci si può muovere manualmente con MoveNext()
            using var enumerator = dir.EnumerateFiles("*", options).GetEnumerator();

            while (true)
            {
                try
                {
                    // se l'enumeratore non riesce a muoversi al prossimo elemento
                    if (!enumerator.MoveNext())
                        break;

                    FileInfo file = enumerator.Current;
                    totalBytes += file.Length;
                    totalFiles++;
                }
                catch { /**/ }
            }
        }
        catch { /**/ }
        
        // TODO: risolvere il fatto che legge diversi GB in più di memoria occupata
    }
    
    /// <summary>
    /// Calcola, tramite DriveInfo.GetDrives(), lo spazio totale del disco su cui monta "/"
    /// </summary>
    /// <returns>Lo spazio totale del disco (partizione)</returns>
    private static long GetDiskTotalSizeInBytes()
    {
        foreach (DriveInfo drive in DriveInfo.GetDrives())
        {
            if (drive.IsReady && drive.Name.Equals("/"))
            {
                return drive.TotalSize;       
            }
        }
        
        // se non trova "/" ritorna 0
        return 0;
    }

}