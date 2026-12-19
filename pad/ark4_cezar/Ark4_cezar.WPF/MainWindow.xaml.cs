
using ark4_cezar.Console;
using Microsoft.Win32;
using System.IO;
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

namespace Ark4_cezar.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Cezar cezar = new Cezar();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void EncodeButton(object sender, RoutedEventArgs e)
        {
            int key = 0;
            try
            {
                 key = Convert.ToInt32(KeyTextBox.Text);
            }
            catch (FormatException)
            {
                key = 0;
            }

            string content = InputTextBox.Text;
            string encoded = cezar.Encrypt(content, key);
            OutputLabel.Content = encoded;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.DefaultExt = ".txt";
            saveFileDialog.Title = "Zapisz szyfr do pliku";
            if (saveFileDialog.ShowDialog() == true)
            {
                //MessageBox.Show("Zapisano do pliku: " + saveFileDialog.FileName);
                File.WriteAllText(saveFileDialog.FileName, OutputLabel.Content?.ToString());
            }
        }

        private void Load_Button(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Wczytaj z pliku";
            openFileDialog.Filter = "Pliki tekstowe (*.txt)|*.txt|Pliki CSV|*.csv|Wszystkie pliki (*.*)|*.*";
            //openFileDialog.InitialDirectory = AppDomain.CurrentDomain.BaseDirectory;
            if (openFileDialog.ShowDialog()==true) {
                InputTextBox.Text = File.ReadAllText(openFileDialog.FileName, Encoding.UTF8);
            }
        }
    }
}