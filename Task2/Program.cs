using System.Diagnostics;
using System.Runtime.InteropServices;

internal class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

    const uint WM_CLOSE = 0x0010;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern bool SetWindowText(IntPtr hWnd, string lpString);

    const uint WM_SETTEXT = 0x000C;

    private static void Main(string[] args)
    {
        var notepadProcess = Process.Start("notepad.exe");

        Thread.Sleep(1000);

        var notepadProcessId = FindWindow("notepad", null);
        Console.WriteLine(notepadProcessId);

        if(notepadProcessId != IntPtr.Zero)
        {
            Console.WriteLine("Выберите действие:");
            Console.WriteLine("1. Заменить заголовок окн на ваш вариант;");
            Console.WriteLine("2. Заменить заголовок окна на \"pon\"");
            int uc = int.Parse(Console.ReadLine());
            switch (uc)
            {
                case 1:
                    Console.Write("Введите ваш вариант заголовка: ");
                    string title = Console.ReadLine();
                    SendMessage(notepadProcessId, WM_SETTEXT, IntPtr.Zero, title);
                    break;

                case 2:

                    SendMessage(notepadProcessId, WM_SETTEXT, IntPtr.Zero, "pon");
                    break;
            }
            Console.WriteLine("Через 10 секунд окно будет закрыто!");
            Thread.Sleep(10000);
            SendMessage(notepadProcessId, WM_CLOSE, IntPtr.Zero, null);
        }
        else
        {
            Console.WriteLine("Окно не найдено!");
        }

            
    }
}