using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace AutoService
{
    public partial class MainWindow : Window
    {
        int userId;
        string userRole;
        string userName;
        
        // Хранилища данных (без БД)
        private DataTable activeOrders;
        private DataTable allOrders;
        private DataTable spareParts;
        private DataTable clients;
        private DataTable myCars;
        private DataTable financeReport;
        
        public MainWindow(int uid, string role, string name)
        {
            InitializeComponent();
            userId = uid;
            userRole = role;
            userName = name;
            
            txtUserInfo.Text = $"{userRole} | {userName}";
            
            btnActiveOrders.Click += (s, e) => LoadActiveOrders();
            btnAllOrders.Click += (s, e) => LoadAllOrders();
            btnAddOrder.Click += (s, e) => AddOrder();
            btnMyCars.Click += (s, e) => LoadMyCars();
            btnSpareParts.Click += (s, e) => LoadSpareParts();
            btnClients.Click += (s, e) => LoadClients();
            btnFinance.Click += (s, e) => LoadFinance();
            btnLogout.Click += (s, e) => Logout();
            
            // Загружаем тестовые данные
            LoadTestData();
            LoadActiveOrders();
        }
        
        private void LoadTestData()
        {
            // ========== АКТИВНЫЕ ЗАКАЗЫ ==========
            activeOrders = new DataTable();
            activeOrders.Columns.Add("ID", typeof(int));
            activeOrders.Columns.Add("Клиент", typeof(string));
            activeOrders.Columns.Add("Автомобиль", typeof(string));
            activeOrders.Columns.Add("Статус", typeof(string));
            activeOrders.Columns.Add("Дата", typeof(string));
            activeOrders.Columns.Add("Стоимость", typeof(decimal));
            
            activeOrders.Rows.Add(101, "Иванов Иван", "Toyota Camry", "В работе", "25.12.2024", 15000);
            activeOrders.Rows.Add(102, "Петрова Мария", "Hyundai Solaris", "Ожидает запчасти", "26.12.2024", 8500);
            activeOrders.Rows.Add(103, "Сидоров Алексей", "Kia Rio", "Новый", "27.12.2024", 12000);
            activeOrders.Rows.Add(104, "Козлов Дмитрий", "Lada Vesta", "Диагностика", "28.12.2024", 3000);
            activeOrders.Rows.Add(105, "Морозова Елена", "Renault Logan", "В работе", "29.12.2024", 22000);
            
            // ========== ВСЕ ЗАКАЗЫ ==========
            allOrders = new DataTable();
            allOrders.Columns.Add("ID", typeof(int));
            allOrders.Columns.Add("Клиент", typeof(string));
            allOrders.Columns.Add("Автомобиль", typeof(string));
            allOrders.Columns.Add("Статус", typeof(string));
            allOrders.Columns.Add("Дата", typeof(string));
            allOrders.Columns.Add("Стоимость", typeof(decimal));
            
            allOrders.Rows.Add(98, "Смирнов Андрей", "Ford Focus", "Выполнен", "20.12.2024", 18500);
            allOrders.Rows.Add(99, "Васильева Ольга", "Nissan Qashqai", "Выполнен", "22.12.2024", 32000);
            allOrders.Rows.Add(100, "Павлов Сергей", "Skoda Octavia", "Отменен", "23.12.2024", 0);
            allOrders.Rows.Add(101, "Иванов Иван", "Toyota Camry", "В работе", "25.12.2024", 15000);
            allOrders.Rows.Add(102, "Петрова Мария", "Hyundai Solaris", "Ожидает запчасти", "26.12.2024", 8500);
            allOrders.Rows.Add(103, "Сидоров Алексей", "Kia Rio", "Новый", "27.12.2024", 12000);
            allOrders.Rows.Add(104, "Козлов Дмитрий", "Lada Vesta", "Диагностика", "28.12.2024", 3000);
            allOrders.Rows.Add(105, "Морозова Елена", "Renault Logan", "В работе", "29.12.2024", 22000);
            
            // ========== ЗАПЧАСТИ ==========
            spareParts = new DataTable();
            spareParts.Columns.Add("Артикул", typeof(string));
            spareParts.Columns.Add("Наименование", typeof(string));
            spareParts.Columns.Add("Бренд", typeof(string));
            spareParts.Columns.Add("Цена", typeof(decimal));
            spareParts.Columns.Add("Остаток", typeof(int));
            spareParts.Columns.Add("Статус", typeof(string));
            
            spareParts.Rows.Add("MOB-001", "Масло моторное 5W-40", "Shell", 2500, 50, "В НАЛИЧИИ");
            spareParts.Rows.Add("OF-002", "Фильтр масляный", "MANN", 500, 30, "В НАЛИЧИИ");
            spareParts.Rows.Add("TB-003", "Тормозные колодки", "TRW", 3500, 3, "КРИТИЧЕСКИ МАЛО");
            spareParts.Rows.Add("SA-004", "Сайлентблок", "Lemforder", 1200, 8, "МАЛО");
            spareParts.Rows.Add("SH-005", "Свеча зажигания", "NGK", 400, 40, "В НАЛИЧИИ");
            spareParts.Rows.Add("FL-006", "Фильтр воздушный", "BOSCH", 800, 12, "В НАЛИЧИИ");
            spareParts.Rows.Add("BR-007", "Тормозной диск", "BREMBO", 4500, 2, "КРИТИЧЕСКИ МАЛО");
            
            // ========== КЛИЕНТЫ ==========
            clients = new DataTable();
            clients.Columns.Add("ID", typeof(int));
            clients.Columns.Add("Фамилия", typeof(string));
            clients.Columns.Add("Имя", typeof(string));
            clients.Columns.Add("Телефон", typeof(string));
            clients.Columns.Add("Email", typeof(string));
            clients.Columns.Add("Статус", typeof(string));
            
            clients.Rows.Add(1, "Иванов", "Иван", "+7(916)123-45-67", "ivanov@mail.ru", "VIP");
            clients.Rows.Add(2, "Петрова", "Мария", "+7(915)234-56-78", "petrova@yandex.ru", "VIP");
            clients.Rows.Add(3, "Сидоров", "Алексей", "+7(917)345-67-89", "sidorov@gmail.com", "");
            clients.Rows.Add(4, "Козлов", "Дмитрий", "+7(918)456-78-90", "kozlov@bk.ru", "");
            clients.Rows.Add(5, "Морозова", "Елена", "+7(919)567-89-01", "morozova@mail.ru", "");
            clients.Rows.Add(6, "Смирнов", "Андрей", "+7(920)678-90-12", "smirnov@gmail.com", "");
            clients.Rows.Add(7, "Васильева", "Ольга", "+7(921)789-01-23", "vasilyeva@yandex.ru", "VIP");
            
            // ========== МОИ АВТОМОБИЛИ (для клиента с ID=3) ==========
            myCars = new DataTable();
            myCars.Columns.Add("ID", typeof(int));
            myCars.Columns.Add("Марка", typeof(string));
            myCars.Columns.Add("Модель", typeof(string));
            myCars.Columns.Add("Номер", typeof(string));
            myCars.Columns.Add("Год", typeof(int));
            myCars.Columns.Add("Пробег", typeof(int));
            
            myCars.Rows.Add(1, "Kia", "Rio", "С789ЕЕ77", 2019, 68000);
            myCars.Rows.Add(2, "Hyundai", "Solaris", "А456ВВ99", 2021, 35000);
            
            // ========== ФИНАНСОВЫЙ ОТЧЕТ ==========
            financeReport = new DataTable();
            financeReport.Columns.Add("Центр", typeof(string));
            financeReport.Columns.Add("Заказов", typeof(int));
            financeReport.Columns.Add("Доход", typeof(decimal));
            financeReport.Columns.Add("Средний чек", typeof(decimal));
            
            financeReport.Rows.Add("Автосервис на Ленина", 45, 890000, 19777);
            financeReport.Rows.Add("Автосервис на Пушкина", 38, 720000, 18947);
        }
        
        void LoadActiveOrders()
        {
            lblTitle.Text = "📋 Активные заказы";
            dataGrid.ItemsSource = activeOrders.DefaultView;
        }
        
        void LoadAllOrders()
        {
            lblTitle.Text = "📊 Все заказы";
            dataGrid.ItemsSource = allOrders.DefaultView;
        }
        
        void LoadSpareParts()
        {
            lblTitle.Text = "🔩 Остатки запчастей";
            dataGrid.ItemsSource = spareParts.DefaultView;
            
            // Подсветка строк
            dataGrid.Loaded += (s, e) =>
            {
                foreach (DataGridRow row in GetDataGridRows())
                {
                    var item = row.Item as DataRowView;
                    if (item != null)
                    {
                        if (item["Статус"].ToString() == "КРИТИЧЕСКИ МАЛО")
                            row.Background = new SolidColorBrush(Color.FromRgb(255, 200, 200));
                        else if (item["Статус"].ToString() == "МАЛО")
                            row.Background = new SolidColorBrush(Color.FromRgb(255, 255, 200));
                    }
                }
            };
        }
        
        void LoadClients()
        {
            lblTitle.Text = "👥 Список клиентов";
            dataGrid.ItemsSource = clients.DefaultView;
        }
        
        void LoadMyCars()
        {
            lblTitle.Text = "🚗 Мои автомобили";
            dataGrid.ItemsSource = myCars.DefaultView;
        }
        
        void LoadFinance()
        {
            lblTitle.Text = "💰 Финансовый отчет";
            dataGrid.ItemsSource = financeReport.DefaultView;
        }
        
        void AddOrder()
        {
            Window w = new Window();
            w.Title = "➕ Новый заказ";
            w.Width = 400;
            w.Height = 350;
            w.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            w.Owner = this;
            
            StackPanel p = new StackPanel() { Margin = new Thickness(15) };
            
            p.Children.Add(new TextBlock() { Text = "Выберите автомобиль:", FontWeight = FontWeights.Bold, Margin = new Thickness(0,0,0,5) });
            ComboBox cmbCars = new ComboBox() { Height = 35, Margin = new Thickness(0,0,0,15) };
            cmbCars.Items.Add("Toyota Camry (А123ВВ77)");
            cmbCars.Items.Add("Kia Rio (С789ЕЕ77)");
            cmbCars.Items.Add("Hyundai Solaris (В456СС99)");
            cmbCars.Items.Add("Lada Vesta (Х567РР88)");
            cmbCars.SelectedIndex = 0;
            p.Children.Add(cmbCars);
            
            p.Children.Add(new TextBlock() { Text = "Описание проблемы:", FontWeight = FontWeights.Bold, Margin = new Thickness(0,0,0,5) });
            TextBox txtProblem = new TextBox() { Height = 60, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0,0,0,15) };
            txtProblem.Text = "Требуется диагностика";
            p.Children.Add(txtProblem);
            
            Button btnSave = new Button() { Content = "✅ СОЗДАТЬ ЗАКАЗ", Height = 40, Background = Brushes.LightGreen, FontWeight = FontWeights.Bold };
            btnSave.Click += (x, y) =>
            {
                int newId = allOrders.Rows.Count + 100;
                allOrders.Rows.Add(newId, userName, cmbCars.SelectedItem.ToString(), "Новый", DateTime.Now.ToString("dd.MM.yyyy"), 0);
                activeOrders.Rows.Add(newId, userName, cmbCars.SelectedItem.ToString(), "Новый", DateTime.Now.ToString("dd.MM.yyyy"), 0);
                
                MessageBox.Show($"✅ Заказ #{newId} успешно создан!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                w.Close();
                LoadActiveOrders();
            };
            p.Children.Add(btnSave);
            
            w.Content = p;
            w.ShowDialog();
        }
        
        private System.Collections.Generic.IEnumerable<DataGridRow> GetDataGridRows()
        {
            var items = dataGrid.ItemsSource as System.Collections.IEnumerable;
            if (items == null) yield break;
            foreach (var item in items)
            {
                var row = dataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                if (row != null) yield return row;
            }
        }
        
        void Logout()
        {
            if (MessageBox.Show("Выйти из системы?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                LoginWindow login = new LoginWindow();
                login.Show();
                this.Close();
            }
        }
    }
}