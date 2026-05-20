
class App
{
    private static Stack<Menu> menuStack = new Stack<Menu>();
    private static PauseToken pauseToken = new PauseToken{IsPaused = false};

    [STAThread]
    static async Task Main(string[] args)
    {
        Console.ResetColor();

        /// Variables
        Menu mainMenu = new Menu("STEAM REVIEW ANALYSIS TOOL", ConsoleColor.Blue);

        /// Main Menu
        mainMenu.AddOption("Fetch Reviews", async () =>
        {
            pauseToken.IsPaused = true;
            ClearDisplay();

            int appID = PromptInt("ENTER APP ID [NUMBER]");
            
            SteamReviewFetcher fetcher = new SteamReviewFetcher();
            await fetcher.Fetch(appID);
            
            Console.WriteLine("Fetch complete.");
            ConfirmPermission();
            pauseToken.IsPaused = false;
        });

        mainMenu.AddOption("Exit", CloseCurrentMenu);

        /// Program Loop
        DisplayMenu(mainMenu);
        while (menuStack.Count > 0)
        {
            if (pauseToken.IsPaused)
            {
                await Task.Delay(50);
                continue;
            }

            Menu currentMenu = menuStack.Peek();
            
            ClearDisplay();
            currentMenu.Display();

            ConsoleKey key = Console.ReadKey(true).Key;
            switch (key)
            {
                case ConsoleKey.UpArrow:
                    currentMenu.MoveIndex(-1);
                    break;

                case ConsoleKey.DownArrow:
                    currentMenu.MoveIndex(1);
                    break;

                case ConsoleKey.Enter:
                    currentMenu.InvokeOption();
                    break;

                case ConsoleKey.Escape:
                    CloseCurrentMenu();
                    break;
            }
        }
    }

    /// Helpers
    public static void DisplayMenu(Menu menu)
    {
        menuStack.Push(menu);
    }

    public static void CloseCurrentMenu()
    {
        menuStack.Pop();
    }

    public static void ConfirmPermission()
    {
        Console.WriteLine();
        ConsoleVibrant.WriteLine(ConsoleColor.DarkYellow, "PRESS [ANY KEY] TO CONTINUE");
        Console.ReadKey(true);
    }

    public static int PromptInt(string message)
    {
        while (true)
        {
            Console.WriteLine();
            ConsoleVibrant.WriteLine(ConsoleColor.DarkYellow, message);
            Console.Write("> ");

            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value))
                return value;

            ConsoleVibrant.WriteLine(ConsoleColor.Red, "INVALID NUMBER, TRY AGAIN");
        }
    }

    public static void ClearDisplay()
    {
        Console.Clear();
    }

    public static void DisplayProgressBar(int current, int max, int width = 40)
    {
        if (max <= 0) max = 1;

        double progress = (double)current / max;
        int filled = (int)(progress * width);

        string bar =
            "[ " +
            new string('█', filled) +
            new string('-', width - filled) +
            " ]";

        string percent = (progress * 100).ToString(".0#");

        Console.Write($"\r{bar} {percent}% ({current}/{max})");
        if (progress == 1)
        {
            Console.WriteLine();
            Console.WriteLine();
        }
    }
}
