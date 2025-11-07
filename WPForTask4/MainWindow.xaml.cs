    using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace WPForTask4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private DispatcherTimer timer;

        public MainWindow()
        {
            InitializeComponent();
            InitializeTimer();
            SetupEventHandlers();
        }

        private void InitializeTimer()
        {
            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += (s, e) => TimeText.Text = DateTime.Now.ToString("HH:mm:ss");
            timer.Start();
        }

        private void SetupEventHandlers()
        {
            ActionButton1.Click += (s, e) => StatusText.Text = "Нажата основная кнопка";
            ActionButton2.Click += (s, e) => StatusText.Text = "Нажата вторая кнопка";
            ResetButton.Click += (s, e) => ResetApplication();
            ToggleButton.Click += (s, e) => StatusText.Text = "Режим переключения активирован";

            InputTextBox.TextChanged += (s, e) =>
                StatusText.Text = $"Текст изменен: {InputTextBox.Text}";
        }

        private void ResetApplication()
        {
            InputTextBox.Text = "Введите текст здесь...";
            PasswordBox.Password = "password";
            AgreementCheckBox.IsChecked = true;
            StatusText.Text = "Приложение сброшено";
        }
    }
}