using System.ComponentModel;
using ConsoleToolBox;
using Spectre.Console.Cli;
using System.Runtime.InteropServices;

namespace ConsoleToolBox.ProcessRamReader;


static class ProcessRamReader
{
    public static List<(string Name, int Pid, double Megabytes)> GetTopProcesses(int count)
    {
        var processes = new List<(string Name, int Pid, long RssKb)>();
 
        foreach (var pidDir in Directory.EnumerateDirectories("/proc"))
        {
            string pidStr = Path.GetFileName(pidDir);
 
            if (!int.TryParse(pidStr, out int pid))
                continue;
 
            try
            {
                long rssKb = ReadVmRssKb(pidDir);
                if (rssKb <= 0)
                    continue;
 
                string name = ReadProcessName(pidDir);
                processes.Add((name, pid, rssKb));
            }
            catch (IOException)
            {
                // il processo è terminato tra l'enumerazione e la lettura: si ignora
            }
            catch (UnauthorizedAccessException)
            {
                // processo di un altro utente: senza permessi per leggerlo, si ignora
            }
        }
 
        return processes
            .OrderByDescending(p => p.RssKb)
            .Take(count)
            .Select(p => (p.Name, p.Pid, p.RssKb / 1024.0))
            .ToList();
    }


  
    static long ReadVmRssKb(string pidDir) //va a leggere ogni riga del file status fino a quando on trova VmRSS
    {
        foreach (var line in File.ReadLines(Path.Combine(pidDir, "status")))
            if (line.StartsWith("VmRSS:")) 
            {
                var parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                return long.Parse(parts[1]);
            }
        }
        return 0;
    }
 
    static string ReadProcessName(string pidDir) //va a leggere il nome abbreviato del processo
    {
        return File.ReadAllText(Path.Combine(pidDir, "comm")).Trim();
    }
}
 
