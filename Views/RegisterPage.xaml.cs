using JegyvasarlasIKTra;
using MySqlConnector;
using System;
using System.Windows;
using System.Windows.Controls;

namespace JegyvasarlasIKTra.Views
{
    public partial class RegisterPage : Page
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new LoginPage());
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string nev = NameBox.Text.Trim();
            string email = EmailBox.Text.Trim();
            string jelszo = PasswordBox.Password;
            string jelszo2 = PasswordAgainBox.Password;

            if (string.IsNullOrWhiteSpace(nev) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(jelszo))
            {
                MessageBox.Show("Minden mezőt tölts ki!");
                return;
            }

            if (jelszo != jelszo2)
            {
                MessageBox.Show("A két jelszó nem egyezik!");
                return;
            }

            try
            {
                using var conn = new MySqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using (var check = new MySqlCommand("SELECT COUNT(*) FROM users WHERE email=@Email;", conn))
                {
                    check.Parameters.AddWithValue("@Email", email);
                    int exists = Convert.ToInt32(check.ExecuteScalar());
                    if (exists > 0)
                    {
                        MessageBox.Show("Ez az email már létezik!");
                        return;
                    }
                }

                using (var cmd = new MySqlCommand(
                    "INSERT INTO users (nev, email, jelszo) VALUES (@Nev, @Email, @Jelszo);", conn))
                {
                    cmd.Parameters.AddWithValue("@Nev", nev);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@Jelszo", jelszo);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sikeres regisztráció! Most jelentkezz be.");
                NavigationService?.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }
    }
}