using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace CarCar
{
    public partial class DriversPage : Page
    {
        private string dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CarCar_Data", "Cars1.accdb");
        private string connString => $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";

        public DriversPage()
        {
            InitializeComponent();
            FillCarCombo();   // Заполняем выпадающий список номерами машин
            LoadDriversData(); // Загружаем список водителей в таблицу
        }

        // 1. Загрузка номеров машин из CarsTable для выбора
        private void FillCarCombo()
        {
            cbCarNumbers.Items.Clear();
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT RegNumber FROM CarsTable";
                    OleDbCommand cmd = new OleDbCommand(sql, conn);
                    OleDbDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        cbCarNumbers.Items.Add(reader["RegNumber"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке списка машин: " + ex.Message);
                }
            }
        }

        // 2. Загрузка всех водителей в таблицу (DataGrid)
        private void LoadDriversData()
        {
            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT * FROM DriversTable";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(sql, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgDrivers.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка загрузки таблицы водителей: " + ex.Message);
                }
            }
        }

        // 3. Сохранение нового водителя
        private void BtnAddDriver_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || cbCarNumbers.SelectedItem == null)
            {
                MessageBox.Show("Введите ФИО и выберите номер авто!");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                // Запрос к таблице DriversTable
                string sql = "INSERT INTO DriversTable (FullName, CarNumber) VALUES (?, ?)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("?", txtFullName.Text);
                cmd.Parameters.AddWithValue("?", cbCarNumbers.SelectedItem.ToString());

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Водитель успешно привязан к автомобилю!");

                    // Очистка и обновление
                    txtFullName.Clear();
                    cbCarNumbers.SelectedIndex = -1; // Сброс выбора в комбобоксе
                    LoadDriversData(); // Обновляем таблицу на экране
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения водителя: " + ex.Message);
                }
            }
        }
    }
}