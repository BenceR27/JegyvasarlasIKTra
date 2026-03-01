using JegyvasarlasIKTra;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace JegyvasarlasIKTra.Views
{
    public partial class VasarlasPage : Page
    {
        private List<Station> _allStations = new();

        public VasarlasPage()
        {
            InitializeComponent();
            Loaded += VasarlasPage_Loaded;
        }

        private void VasarlasPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (Session.UserId <= 0)
            {
                NavigationService?.Navigate(new LoginPage());
                return;
            }

            WelcomeText.Text = $"Vásárlás - bejelentkezve: {Session.Email}";
            LoadStations();
        }

        private void LoadStations()
        {
            try
            {
                var list = new List<Station>();

                using var conn = new MySqlConnection(AppConfig.ConnectionString);
                conn.Open();

                using var cmd = new MySqlCommand("SELECT id, allomas FROM menetrend ORDER BY id;", conn);
                using var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Station
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Allomas = reader["allomas"]?.ToString() ?? ""
                    });
                }

                _allStations = list;

                InduloCombo.ItemsSource = _allStations;
                ErkezoCombo.ItemsSource = new List<Station>();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Állomások betöltése sikertelen: " + ex.Message);
                InduloCombo.ItemsSource = new List<Station>();
                ErkezoCombo.ItemsSource = new List<Station>();
            }
        }


        private void InduloCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (InduloCombo.SelectedValue == null)
            {
                ErkezoCombo.ItemsSource = new List<Station>();
                return;
            }

            int induloId = (int)InduloCombo.SelectedValue;

            var filtered = _allStations
                .Where(s => s.Id > induloId)
                .ToList();

            ErkezoCombo.ItemsSource = filtered;
            ErkezoCombo.SelectedIndex = -1;
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (InduloCombo.SelectedValue == null || ErkezoCombo.SelectedValue == null)
            {
                MessageBox.Show("Válaszd ki az induló és érkező állomást!");
                return;
            }

            int induloId = (int)InduloCombo.SelectedValue;
            int erkezoId = (int)ErkezoCombo.SelectedValue;

            if (induloId >= erkezoId)
            {
                MessageBox.Show("Az érkező állomásnak az induló után kell lennie!");
                return;
            }


            int szakaszok = erkezoId - induloId;
            decimal netto = szakaszok * 150m;
            decimal brutto = netto * 1.15m;

            string induloNev = ((Station)InduloCombo.SelectedItem).Allomas;
            string erkezoNev = ((Station)ErkezoCombo.SelectedItem).Allomas;

            string info =
                $"Útvonal: {induloNev} → {erkezoNev}\n" +
                $"Megállók: {szakaszok}\n" +
                $"Fizetendő: {brutto:0} Ft (15% ÁFA-val)";

            var dlg = new JegyvasarlasMegerositeseWindow(info)
            {
                Owner = Window.GetWindow(this)
            };

            bool? buy = dlg.ShowDialog();
            if (buy != true)
                return;


            try
            {
                using var conn = new MySqlConnection(AppConfig.ConnectionString);
                conn.Open();


                string userNev = "";
                using (var nameCmd = new MySqlCommand("SELECT nev FROM users WHERE id=@Id LIMIT 1;", conn))
                {
                    nameCmd.Parameters.AddWithValue("@Id", Session.UserId);
                    userNev = nameCmd.ExecuteScalar()?.ToString() ?? "";
                }


                using (var cmd = new MySqlCommand(
                    "INSERT INTO tickets (user_id, user_nev, indulasi_allomas_id, erkezesi_allomas_id, ar) " +
                    "VALUES (@UserId, @UserNev, @InduloId, @ErkezoId, @Ar);", conn))
                {
                    cmd.Parameters.AddWithValue("@UserId", Session.UserId);
                    cmd.Parameters.AddWithValue("@UserNev", userNev);
                    cmd.Parameters.AddWithValue("@InduloId", induloId);
                    cmd.Parameters.AddWithValue("@ErkezoId", erkezoId);
                    cmd.Parameters.AddWithValue("@Ar", brutto);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Sikeres vásárlás! A jegy elmentve.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mentési hiba: " + ex.Message);
            }
        }
    }

    public class Station
    {
        public int Id { get; set; }
        public string Allomas { get; set; } = "";
    }
}