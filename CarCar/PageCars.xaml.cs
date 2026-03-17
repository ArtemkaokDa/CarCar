using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
namespace CarCar
{
    /// <summary>
    /// Логика взаимодействия для PageCars.xaml
    /// </summary>
    public partial class PageCars : Page
    {
        public PageCars()
        {
            InitializeComponent();
            LoadCarsData(); // Загружаем при открытии страницы
        }

        private void LoadCarsData()
        {
            string dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CarCar_Data", "Cars1.accdb");
            string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                try
                {
                    connection.Open();
                    string sql = "SELECT * FROM CarsTable";
                    OleDbDataAdapter adapter = new OleDbDataAdapter(sql, connection);
                    System.Data.DataTable dt = new System.Data.DataTable();
                    adapter.Fill(dt);

                    dgCars.ItemsSource = dt.DefaultView; // Привязываем данные к таблице
                }
                catch (Exception ex) { MessageBox.Show("Ошибка загрузки авто: " + ex.Message); }
            }
        }

        // В методе BtnSaveCar_Click (в самом конце, после ExecuteNonQuery) добавь:
        // LoadCarsData();



        private void BtnSaveCar_Click(object sender, RoutedEventArgs e)
        {
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            // Пишем полное имя System.IO.Path, чтобы не было конфликта:
            string directoryPath = System.IO.Path.Combine(desktopPath, "CarCar_Data");
            string dbPath = System.IO.Path.Combine(directoryPath, "Cars1.accdb");

            // 2. Проверка данных (валидация)
            if (string.IsNullOrWhiteSpace(txtBrand.Text) || string.IsNullOrWhiteSpace(txtRegNum.Text))
            {
                MessageBox.Show("Марка и Гос. номер обязательны для заполнения!");
                return;
            }

            // 3. Сохранение
            string connString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";

            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                // SQL запрос к таблице CarsTable
                string sql = "INSERT INTO CarsTable (CarName, VIN, RegNumber) VALUES (?, ?, ?)";

                using (OleDbCommand command = new OleDbCommand(sql, connection))
                {
                    // Параметры строго по порядку знаков вопроса
                    command.Parameters.AddWithValue("@name", txtBrand.Text);
                    command.Parameters.AddWithValue("@vin", txtVin.Text);
                    command.Parameters.AddWithValue("@reg", txtRegNum.Text);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                        MessageBox.Show("Автомобиль успешно добавлен в справочник!");

                        // Очищаем поля
                        txtBrand.Clear();
                        txtVin.Clear();
                        txtRegNum.Clear();

                        // Если у тебя есть метод обновления таблицы на экране, вызываем его:
                        // LoadCarsData(); 
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при сохранении авто: " + ex.Message);
                    }
                }
            }
        }
    }
}
