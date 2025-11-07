using System.Diagnostics;
using System.Runtime.InteropServices;

internal class Program
{
    // Windows API импорты
    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    static extern int GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter,
        int X, int Y, int cx, int cy, uint uFlags);

    [DllImport("user32.dll", SetLastError = true)]
    static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    static extern int SetWindowText(IntPtr hWnd, string lpString);

    [DllImport("user32.dll")]
    static extern IntPtr GetDesktopWindow();

    [DllImport("user32.dll")]
    static extern IntPtr GetWindowDC(IntPtr hWnd);

    [DllImport("gdi32.dll")]
    static extern bool Rectangle(IntPtr hdc, int left, int top, int right, int bottom);

    [DllImport("user32.dll")]
    static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

    [DllImport("user32.dll")]
    static extern bool DrawEdge(IntPtr hdc, ref Rectangle lprc, uint edge, uint grfFlags);

    [DllImport("user32.dll")]
    static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

    // Константы
    const int GWL_STYLE = -16;
    const int GWL_EXSTYLE = -20;
    const uint SWP_NOSIZE = 0x0001;
    const uint SWP_NOMOVE = 0x0002;
    const uint SWP_NOZORDER = 0x0004;
    const uint SWP_FRAMECHANGED = 0x0020;
    const int WS_CAPTION = 0x00C00000;
    const int WS_THICKFRAME = 0x00040000;
    const int WS_MINIMIZEBOX = 0x00020000;
    const int WS_MAXIMIZEBOX = 0x00010000;
    const int WS_SYSMENU = 0x00080000;
    const int WS_EX_TOOLWINDOW = 0x00000080;
    const int WS_EX_DLGMODALFRAME = 0x00000001;
    const int SW_MAXIMIZE = 3;
    const int SW_MINIMIZE = 6;
    const int SW_RESTORE = 9;

    [StructLayout(LayoutKind.Sequential)]
    public struct Rectangle
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    static void Main(string[] args)
    {
        Console.WriteLine("=== УТИЛИТА ИЗМЕНЕНИЯ СТИЛЕЙ ОКОН ===");
        Console.WriteLine("Поиск основного приложения...");

        IntPtr mainWindow = FindMainWindow();

        if (mainWindow == IntPtr.Zero)
        {
            Console.WriteLine("Основное приложение не найдено! Запустите MainApp.exe сначала.");
            Console.ReadKey();
            return;
        }

        Console.WriteLine($"Окно найдено: {mainWindow}");
        ShowMenu(mainWindow);
    }

    static IntPtr FindMainWindow()
    {
        // Пробуем разные заголовки
        string[] possibleTitles = {
                "Основное приложение",
                "MainApp",
                "Демонстрационное приложение"
            };

        foreach (string title in possibleTitles)
        {
            IntPtr hWnd = FindWindow(null, title);
            if (hWnd != IntPtr.Zero)
                return hWnd;
        }

        return IntPtr.Zero;
    }

    static void ShowMenu(IntPtr hWnd)
    {
        while (true)
        {
            Console.WriteLine("\n=== ВЫБЕРИТЕ ДЕЙСТВИЕ ===");
            Console.WriteLine("1 - Изменить заголовок окна");
            Console.WriteLine("2 - Убрать/вернуть кнопки управления");
            Console.WriteLine("3 - Сделать окно поверх всех");
            Console.WriteLine("4 - Изменить стиль рамки");
            Console.WriteLine("5 - Минимизировать окно");
            Console.WriteLine("6 - Максимизировать окно");
            Console.WriteLine("7 - Восстановить размер");
            Console.WriteLine("8 - Сделать окно прозрачным (альфа)");
            Console.WriteLine("9 - Добавить тень к окну");
            Console.WriteLine("0 - Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ChangeWindowTitle(hWnd);
                    break;
                case "2":
                    ToggleWindowButtons(hWnd);
                    break;
                case "3":
                    MakeWindowTopMost(hWnd);
                    break;
                case "4":
                    ChangeWindowBorder(hWnd);
                    break;
                case "5":
                    MinimizeWindow(hWnd);
                    break;
                case "6":
                    MaximizeWindow(hWnd);
                    break;
                case "7":
                    RestoreWindow(hWnd);
                    break;
                case "8":
                    MakeWindowTransparent(hWnd);
                    break;
                case "9":
                    AddWindowShadow(hWnd);
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }
        }
    }

    static void ChangeWindowTitle(IntPtr hWnd)
    {
        Console.Write("Введите новый заголовок: ");
        string newTitle = Console.ReadLine();

        if (SetWindowText(hWnd, newTitle))
            Console.WriteLine("Заголовок изменен!");
        else
            Console.WriteLine("Ошибка изменения заголовка");
    }

    static void ToggleWindowButtons(IntPtr hWnd)
    {
        int currentStyle = GetWindowLong(hWnd, GWL_STYLE);

        // Переключаем кнопки минимизации и максимизации
        if ((currentStyle & WS_MINIMIZEBOX) != 0 && (currentStyle & WS_MAXIMIZEBOX) != 0)
        {
            // Убираем кнопки
            int newStyle = currentStyle & ~WS_MINIMIZEBOX & ~WS_MAXIMIZEBOX;
            SetWindowLong(hWnd, GWL_STYLE, newStyle);
            Console.WriteLine("Кнопки управления убраны");
        }
        else
        {
            // Возвращаем кнопки
            int newStyle = currentStyle | WS_MINIMIZEBOX | WS_MAXIMIZEBOX;
            SetWindowLong(hWnd, GWL_STYLE, newStyle);
            Console.WriteLine("Кнопки управления возвращены");
        }

        // Применяем изменения
        SetWindowPos(hWnd, IntPtr.Zero, 0, 0, 0, 0,
            SWP_NOSIZE | SWP_NOMOVE | SWP_NOZORDER | SWP_FRAMECHANGED);
    }

    static void MakeWindowTopMost(IntPtr hWnd)
    {
        const uint SWP_NOACTIVATE = 0x0010;
        SetWindowPos(hWnd, (IntPtr)(-1), 0, 0, 0, 0,
            SWP_NOSIZE | SWP_NOMOVE | SWP_NOACTIVATE);
        Console.WriteLine("Окно установлено поверх всех");
    }

    static void ChangeWindowBorder(IntPtr hWnd)
    {
        int currentStyle = GetWindowLong(hWnd, GWL_STYLE);

        // Переключаем толстую рамку
        if ((currentStyle & WS_THICKFRAME) != 0)
        {
            int newStyle = currentStyle & ~WS_THICKFRAME;
            SetWindowLong(hWnd, GWL_STYLE, newStyle);
            Console.WriteLine("Тонкая рамка установлена");
        }
        else
        {
            int newStyle = currentStyle | WS_THICKFRAME;
            SetWindowLong(hWnd, GWL_STYLE, newStyle);
            Console.WriteLine("Толстая рамка установлена");
        }

        SetWindowPos(hWnd, IntPtr.Zero, 0, 0, 0, 0,
            SWP_NOSIZE | SWP_NOMOVE | SWP_NOZORDER | SWP_FRAMECHANGED);
    }

    static void MinimizeWindow(IntPtr hWnd)
    {
        ShowWindow(hWnd, SW_MINIMIZE);
        Console.WriteLine("Окно минимизировано");
    }

    static void MaximizeWindow(IntPtr hWnd)
    {
        ShowWindow(hWnd, SW_MAXIMIZE);
        Console.WriteLine("Окно максимизировано");
    }

    static void RestoreWindow(IntPtr hWnd)
    {
        ShowWindow(hWnd, SW_RESTORE);
        Console.WriteLine("Размер окна восстановлен");
    }

    static void MakeWindowTransparent(IntPtr hWnd)
    {
        [DllImport("user32.dll")]
        static extern bool SetLayeredWindowAttributes(IntPtr hwnd, uint crKey,
            byte bAlpha, uint dwFlags);

        const int GWL_EXSTYLE = -20;
        const int WS_EX_LAYERED = 0x80000;
        const uint LWA_ALPHA = 0x2;

        int extendedStyle = GetWindowLong(hWnd, GWL_EXSTYLE);
        SetWindowLong(hWnd, GWL_EXSTYLE, extendedStyle | WS_EX_LAYERED);

        // Устанавливаем прозрачность 50%
        SetLayeredWindowAttributes(hWnd, 0, 128, LWA_ALPHA);
        Console.WriteLine("Прозрачность установлена на 50%");
    }

    static void AddWindowShadow(IntPtr hWnd)
    {
        const int CS_DROPSHADOW = 0x00020000;
        const int GCL_STYLE = -26;

        [DllImport("user32.dll")]
        static extern int SetClassLong(IntPtr hWnd, int nIndex, int dwNewLong);

        SetClassLong(hWnd, GCL_STYLE, CS_DROPSHADOW);
        Console.WriteLine("Тень добавлена к окну");
    }
}
}