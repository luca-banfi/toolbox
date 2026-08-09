using System.ComponentModel;
using ConsoleToolBox;
using ConsoleToolBox.DiskAnalyzer.Models;
using Spectre.Console.Cli;

// Esegue l'applicazione
var app = new CommandApp<ToolBoxCommand>();
return app.Run(args);

namespace ConsoleToolBox
{
    internal class ToolBoxCommand : Command<ToolBoxCommand.Settings>
    {
        private int choice = 0; // scelta nel menu
        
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
        
        
        
        /// <summary>
        /// Esegue il programma tenendo conto dei parametri e opzioni passate
        /// Si può trattare come se fosse la funzione Main() del programma
        /// </summary>
        protected override int Execute(CommandContext context, Settings settings, CancellationToken cancellation)
        {
            if (settings.Menu)
            {
                MenuManager menu = new MenuManager(); 
                choice = menu.Prompt();
                Console.WriteLine(choice);
            }
            
            /*
             * Qui sotto si può mettere codice di prova che verrà eseguito sempre
             * all'avvio del programma (dopo aver selezionato una qualsiasi scelta nel menu)
             */

            var result = DiskAnalyzer.DiskAnalyzer.Scan();
            result.PrintBasicView();
            
            
            
            /* end */
            return 0;
        }
        
        
    }
}


