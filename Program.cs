namespace ConsoleToolBox;

static class Program
{
    static void Main(string[] args)
    {
        int choice = 0;
        
        MenuManager menu = new MenuManager();
        
        choice = menu.Print();
        
        Console.WriteLine(choice);
    }
}


