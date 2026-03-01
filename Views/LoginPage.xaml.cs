using JegyvasarlasIKTra;
using MySqlConnector;
using System;
using System.Windows;
using System.Windows.Controls;

namespace JegyvasarlasIKTra.Views
{
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BackToRegister_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new RegisterPage());
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text.Trim();
            string jelszo = PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(jelszo))
            {
                MessageBox.Show("Add meg az emailt és jelszót!");
                return;
            }

            try
            {
                using var conn = new MySqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new MySqlCommand(
                    "SELECT id, email FROM users WHERE TRIM(email)=TRIM(@Email) AND jelszo=@Jelszo LIMIT 1;", conn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Jelszo", jelszo);

                using var reader = cmd.ExecuteReader();
                if (!reader.Read())
                {
                    MessageBox.Show("Hibás email vagy jelszó!");
                    return;
                }

                Session.UserId = Convert.ToInt32(reader["id"]);
                Session.Email = reader["email"]?.ToString() ?? "";

                NavigationService?.Navigate(new VasarlasPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba: " + ex.Message);
            }
        }
    }
}