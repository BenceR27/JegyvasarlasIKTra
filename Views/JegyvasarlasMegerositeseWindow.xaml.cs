using System.Windows;

namespace JegyvasarlasIKTra.Views
{
    public partial class JegyvasarlasMegerositeseWindow : Window
    {
        public JegyvasarlasMegerositeseWindow(string info)
        {
            InitializeComponent();
            InfoText.Text = info;
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false; 
            Close();
        }

        private void Buy_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true; 
            Close();
        }
    }
}