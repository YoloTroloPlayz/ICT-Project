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
using System.IO.Ports;
using CSharpProject;
using System.Threading.Tasks;
using System.Security.Policy;

namespace CSharpProject
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SerialPort _serialPort = new SerialPort();

        public MainWindow()
        {
            InitializeComponent();

            foreach (var poortnaam in SerialPort.GetPortNames())
            {
                ComPoorten.Items.Add(poortnaam);
            }
        }

        private async void DeGokKnop_Click(object sender, RoutedEventArgs e)
        {
            if(!_serialPort.IsOpen)
            {
                try
                {
                    _serialPort.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Fout bij openen van de seriële poort: " + ex.Message);
                }
            }
            // indien poort nog steeds niet geopend is toch ook lokaal gokken
            Gokken.Start_Generatie();
            await Update_UI(); 
        }

        private async Task Update_UI()
        {
            while (Gokken.GeneratieGestopt == false)
            {
                await Task.Delay(70); // omdat getallen om de 6ms worden gegenereerd (wel niet echt proper)
                Getal_1.Content = Gokken.WeergaveGetal;
                _serialPort.Write(Gokken.WeergaveGetal + ";"); // voeg ; toe als scheidingsteken
            }
            if (Gokken.Gewonnen == true) Getal_1.Content += " Gewonnen!"; await Task.Delay(80); _serialPort.Write(" Gewonnen!\n");
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
        }

        private void ConnectComPoorten_Click(object sender, RoutedEventArgs e)
        {
            if (!_serialPort.IsOpen)
            {
                try
                {
                    _serialPort.DataBits = 8;
                    _serialPort.Parity = Parity.None;
                    _serialPort.StopBits = StopBits.One;
                    _serialPort.PortName = ComPoorten.SelectedItem.ToString();
                    _serialPort.BaudRate = 115200;
                    _serialPort.Open();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Fout bij openen COM poort {ex}");
                }
            }
        }

        private void ComPoorten_DropDownOpened(object sender, EventArgs e)
        {
            foreach (var poortnaam in SerialPort.GetPortNames())
            {
                if (!ComPoorten.Items.Contains(poortnaam))
                { ComPoorten.Items.Add(poortnaam); }
            }
        }
    }
}