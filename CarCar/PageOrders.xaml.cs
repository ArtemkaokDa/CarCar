using System;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace CarCar
{
    public partial class OrdersPage : Page
    {
        private string dbPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "CarCar_Data", "Cars1.accdb");
        private string connString => $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={dbPath};";

        public OrdersPage()
        {
            InitializeComponent();
            FillCarCombo();   // Заполняем выпадающий список номерами машин
            LoadOrdersData(); // Загружаем список всех заявок в таблицу
        }

        // 1. Метод для загрузки списка заявок в DataGrid
        private void LoadOrdersData()
        {
            using (OleDbConnection connection = new OleDbConnection(connString))
            {
                try
                {
                    connection.Open();
                    // Выбираем все данные из таблицы заявок
                    string sql = "SELECT * FROM OrdersTable ORDER BY OrderDate DESC"; // Свежие сверху
                    OleDbDataAdapter adapter = new OleDbDataAdapter(sql, connection);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    // Привязываем результат к DataGrid (убедись, что в XAML имя dgOrders)
                    dgOrders.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при загрузке таблицы заявок: " + ex.Message);
                }
            }
        }

        // 2. Метод заполнения ComboBox номерами из базы машин
        public void FillCarCombo()
        {
            cbCars.Items.Clear();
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
                        cbCars.Items.Add(reader["RegNumber"].ToString());
                    }
                }
                catch (Exception ex) { MessageBox.Show("Ошибка списка авто: " + ex.Message); }
            }
        }

        // 3. Обработчик кнопки создания заявки
        private void BtnAddOrder_Click(object sender, RoutedEventArgs e)
        {
            if (cbCars.SelectedItem == null || string.IsNullOrWhiteSpace(txtOrderNum.Text))
            {
                MessageBox.Show("Заполните номер заказа и выберите авто!");
                return;
            }

            using (OleDbConnection conn = new OleDbConnection(connString))
            {
                string sql = "INSERT INTO OrdersTable (OrderNumber, OrderDate, CarNumber) VALUES (?, ?, ?)";
                OleDbCommand cmd = new OleDbCommand(sql, conn);

                cmd.Parameters.AddWithValue("?", txtOrderNum.Text);
                // Если дата не выбрана в календаре, ставим текущую
                cmd.Parameters.AddWithValue("?", dateOrder.SelectedDate ?? DateTime.Now);
                cmd.Parameters.AddWithValue("?", cbCars.SelectedItem.ToString());

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Заявка добавлена!");

                    // ОЧИСТКА ПОЛЕЙ
                    txtOrderNum.Clear();

                    // ОБНОВЛЕНИЕ ТАБЛИЦЫ (чтобы сразу увидеть новую строку)
                    LoadOrdersData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка сохранения: " + ex.Message);
                }
            }
        }
    }
}