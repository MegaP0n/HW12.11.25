using System.Runtime.InteropServices;

internal class Program
{
    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
    static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    const uint WM_CLOSE = 0x0010;

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    static extern bool SetWindowText(IntPtr hWnd, string lpString);


    private static void Main(string[] args)
    {
        
        Console.WriteLine("Вывод информации:");

        MessageBox(IntPtr.Zero, "ФИО: Приходьков Кирилл Александрович", "Личная информация", 0);
        MessageBox(IntPtr.Zero, "Возраст: 16 лет", "Личная информация", 0);
        MessageBox(IntPtr.Zero, "Живу в г. Барнауле", "Личная информация", 0);

        Console.WriteLine("Вывод закончен");

    }
}