using System.Windows;
using JegyvasarlasIKTra.Views;

namespace JegyvasarlasIKTra
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new RegisterPage());
        }
    }
}