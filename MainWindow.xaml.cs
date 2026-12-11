using System.Text;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace Diakok_JSON_RB
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        List<Diak> diakok = new List<Diak>();
        public MainWindow()
        {
            InitializeComponent();
            Load();
        }
        private void Load()
        {
            string diakokstring=File.ReadAllText("diakok.json");
            diakok = JsonSerializer.Deserialize<List<Diak>>(diakokstring);
            dataGrid.ItemsSource = diakok;

        }

        private void hozzaada(object sender, RoutedEventArgs e)
        {
            Diak uj = new Diak(new Nev(keresztnévTextBox.Text,vezetéknévTextBox.Text), 
                telefonszámTextBox.Text, 
                emailcímTextBox.Text, 
                int.Parse(zsebpénzTextBox.Text),
                telefonTípusComboBox.Text);

            diakok.Add(uj);
            kiiras();
        }
        private void kiiras()
        {
            dataGrid.Items.Refresh();
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            string fajlba = JsonSerializer.Serialize(diakok, options);
            File.WriteAllText("diakok.json", fajlba);
        }

        private void torles(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak selectedDiak)
            {
                diakok.Remove(selectedDiak);
                kiiras();
            }
        }

        private void kivalasztas(object sender, SelectionChangedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak selectedDiak)
            {
                keresztnévTextBox.Text = selectedDiak.név.keresztnév;
                vezetéknévTextBox.Text = selectedDiak.név.vezetéknév;
                telefonszámTextBox.Text = selectedDiak.telefonszám;
                emailcímTextBox.Text = selectedDiak.emailcím;
                zsebpénzTextBox.Text = selectedDiak.zsebpénz.ToString();
                telefonTípusComboBox.Text = selectedDiak.telefonTípus;
            }
        }

        private void frissites(object sender, RoutedEventArgs e)
        {
            if(dataGrid.SelectedItem is Diak selectedDiak)
            {
                selectedDiak.név.keresztnév = keresztnévTextBox.Text;
                selectedDiak.név.vezetéknév = vezetéknévTextBox.Text;
                selectedDiak.telefonszám = telefonszámTextBox.Text;
                selectedDiak.emailcím = emailcímTextBox.Text;
                selectedDiak.zsebpénz = int.Parse(zsebpénzTextBox.Text);
                selectedDiak.telefonTípus = telefonTípusComboBox.Text;
                kiiras();
            }
        }
    }
}