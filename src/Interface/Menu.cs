
class Menu
{
    // Variables
    private readonly List<MenuOption> _options = new List<MenuOption>();
    private string _name = "Menu";
    private ConsoleColor _nameColor = ConsoleColor.White;

    private bool _requestExit;
    public bool RequestedExit => _requestExit;
    private int _selectedIndex = 0;

    // Constructors
    public Menu(string setName)
    {
        _name = setName;
    }

    public Menu(string setName, ConsoleColor setNameColor)
    {
        _name = setName;
        _nameColor = setNameColor;
    }

    // Methods
    public void AddOption(string label, ConsoleColor color, Action action, Func<bool>? setCondition = null)
    {
        _options.Add(new MenuOption(label, color, action, setCondition));
    }

    public void AddOption(string setLabel, Action setAction, Func<bool>? setCondition = null)
    {
        _options.Add(new MenuOption(setLabel, ConsoleColor.White, setAction, setCondition));
    }

    public void RequestExit()
    {
        _requestExit = true;
    }

    public void Reset()
    {
        _requestExit = false;
    }

    public void Run(PauseToken pauseToken)
    {
        while (!_requestExit)
        {
            if (pauseToken.IsPaused)
            {
                Thread.Sleep(50);
                continue;
            }
        }
    }

    public void MoveIndex(int direction)
    {
        int count = _options.Count;
        int next = _selectedIndex;

        do
        {
            next = (next + direction + count) % count;
        }
        while (!_options[next].isEnabled());

        _selectedIndex = next;
    }

    public void InvokeOption()
    {
        MenuOption option = _options[_selectedIndex];

        if (option.isEnabled())
        {
            option.action.Invoke();
        }
    }

    public void Display()
    {
        Console.Clear();
        ConsoleVibrant.WriteLine(_nameColor ,$"{_name}");

        for (int i = 0; i < _options.Count; i++)
        {
            MenuOption option = _options[i];

            if (!option.isEnabled())
            {
                ConsoleVibrant.WriteLine(ConsoleColor.DarkGray, $"  {option.label} (unavailable)");
            }
            else if (i == _selectedIndex)
            {
                Console.BackgroundColor = ConsoleColor.Red;
                ConsoleVibrant.WriteLine(option.color, $"  {option.label} ");
                Console.ResetColor();
            }
            else
            {
                ConsoleVibrant.WriteLine(option.color, $"  {option.label}");
            }
        }

        Console.WriteLine();
        ConsoleVibrant.WriteLine(ConsoleColor.Blue, "NAVIGATION [UP/DOWN] | SELECT [ENTER] | BACK [ESC]");
    }
}