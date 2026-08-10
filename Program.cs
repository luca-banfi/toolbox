using System.ComponentModel;
using ConsoleToolBox;
using Spectre.Console.Cli;
using ConsoleToolBox.RAMAnalyzer;


// Esegue l'applicazione
var app = new CommandApp<ToolBoxCommand>();
return app.Run(args);

namespace ConsoleToolBox
{
    internal class ToolBoxCommand : Command<ToolBoxCommand.Settings>
    {
        // Inizializzazione possibili parametri e opzioni del CLI
        public class Settings : CommandSettings
        {
            /*
             * Crea l'opzione menu, che se inclusa rende Menu = true e viene quindi stampato.
             * * Documentazione: https://spectreconsole.net/cli/tutorials/quick-start-your-first-cli-app/
             */
            [CommandOption("-m|--menu", false)]
            [Description("Choose the tool from menu")]
            [DefaultValue(true)]
            public bool Menu { get; set; } 
        }
        
        #region Execute
        
            /// <summary>
            /// Esegue il programma tenendo conto dei parametri e opzioni passate
            /// </summary>
            protected override int Execute(CommandContext context, Settings settings, CancellationToken cancellation)
            {
                if (settings.Menu == true)
                {
                    int choice = 0;
                    MenuManager menu = new MenuManager(); 
                    choice = menu.Prompt();
                    Console.WriteLine(choice);
                    start(choice);
                }
                
                return 0;
            }
        
        #endregion

        public static async Task start (int choice)
        {
            await RamAnalyzer.OS_detection();
        }
    }
}


