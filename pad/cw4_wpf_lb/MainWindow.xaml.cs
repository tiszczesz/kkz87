using cw4_wpf_lb.Models;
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

namespace cw4_wpf_lb
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private FileRepo _repo;
        public MainWindow()
        {
            InitializeComponent();
            _repo = new FileRepo();
            //automatically load contacts from file to listbox
            //lbContacts.ItemsSource = _repo.Contacts;
            //or manulally load contacts from file to listbox
            loadContacts();
        }
        private void loadContacts()
        {
            foreach(string c in _repo.Contacts)
            {
                lbContacts.Items.Add(c);    
            }
        }

        private void AddContact(object sender, RoutedEventArgs e)
        {
            if(tbName.Text.Trim().Length == 0)
            {
                MessageBox.Show("brak danych");
                return;
            }
            lbContacts.Items.Add(tbName.Text.Trim());
            _repo.Contacts.Add(tbName.Text.Trim());
            _repo.SaveContacts();
            tbName.Clear();
        }

        private void DeleteContact(object sender, RoutedEventArgs e)
        {
            if(lbContacts.SelectedIndex == -1)
            {
                MessageBox.Show("nie wybrano kontaktu");
                return;
            }
            int selectedIndex = lbContacts.SelectedIndex;
            lbContacts.Items.RemoveAt(selectedIndex);
            _repo.Contacts.RemoveAt(selectedIndex);
            _repo.SaveContacts();
        }

        private void RemoveAll(object sender, RoutedEventArgs e)
        {
            lbContacts.Items.Clear();
            _repo.Contacts.Clear();
            _repo.SaveContacts();
        }

    
    }
}