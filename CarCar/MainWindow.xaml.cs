using System.Windows;

namespace CarCar
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // По желанию: открываем сразу страницу машин при старте
            // MainFrame.Navigate(new CarsPage());
        }

        // 1. Метод для перехода к Автомобилям
        private void ShowCars(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PageCars());
        }

        // 2. Метод для перехода к Заявкам
        private void ShowOrders(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new OrdersPage());
        }

        // 3. Метод для перехода к Водителям
        private void ShowDrivers(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new DriversPage());
        }
    }
}