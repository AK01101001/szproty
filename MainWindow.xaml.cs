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

namespace szproty
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NumerChanged(object sender, RoutedEventArgs e)
        {
            TextBox numer  = sender as TextBox;
            if (int.TryParse(numer.Text, out int num))
            {
                img1.Source = new BitmapImage(new Uri("img/"+num.ToString() + "-zdjecie.jpg",UriKind.Relative));
                img1.Source = new BitmapImage(new Uri("img/"+num.ToString() + "-odcisk.jpg",UriKind.Relative));
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}