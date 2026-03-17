using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO; // Добавили для работы с файлами
using System.Windows;
using System.Windows.Controls;

namespace CarCar
{
    public partial class WindowDate : Window
    {
        // Выносим строку подключения в переменную, чтобы не дублировать
        private string dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CarCar_Data", "Cars1.accdb");
        private string connString => $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";

        public WindowDate()
        {
            InitializeComponent();
            LoadData(); // Загружаем данные при открытии окна
        }

        // МЕТОД ЗАГРУЗКИ (его у тебя не было)
        public void LoadData()
        {
            try
            {
                List<Car> cars = new List<Car>();

                string folderPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CarCar_Data");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                    MessageBox.Show("Папка создана на рабочем столе. Положи в неё файл Cars.accdb!");
                    return; // Выходим, так как файла еще точно нет
                }

                if (!File.Exists(dbPath))
                {
                    MessageBox.Show("Файл базы данных Cars.accdb не найден в папке на рабочем столе!");
                    return;
                }

                using (OleDbConnection connection = new OleDbConnection(connString))
                {
                    string sql = "SELECT * FROM CarsTable";
                    OleDbCommand command = new OleDbCommand(sql, connection);
                    connection.Open();
                    OleDbDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        cars.Add(new Car
                        {
                            Id = Convert.ToInt32(reader["ID"]),
                            Name = reader["CarName"].ToString(),
                            Vin = reader["VIN"].ToString(),
                            RegistrationNumber = reader["RegNumber"].ToString()
                        });
                    }
                }
                dgCars.ItemsSource = cars;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке: " + ex.Message);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgCars.SelectedItem is Car selectedCar)
            {
                using (OleDbConnection connection = new OleDbConnection(connString))
                {
                    string sql = "DELETE FROM CarsTable WHERE ID = ?";
                    OleDbCommand command = new OleDbCommand(sql, connection);
                    command.Parameters.AddWithValue("?", selectedCar.Id);

                    connection.Open();
                    command.ExecuteNonQuery();
                }
                LoadData(); // Теперь метод существует и обновит таблицу
            }
            else
            {
                MessageBox.Show("Сначала выберите машину в таблице!");
            }
        }

        private void dgCars_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Здесь можно будет написать код для редактирования (UPDATE)
        }
    }
}