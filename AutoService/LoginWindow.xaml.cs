using System;
using System.Windows;
using System.Windows.Input;

namespace AutoService
{
    public partial class LoginWindow : Window
    {
        // ТЕСТОВЫЕ ПОЛЬЗОВАТЕЛИ (без БД)
        private class TestUser
        {
            public string Login { get; set; }
            public string Password { get; set; }
            public string Role { get; set; }
            public string Name { get; set; }
            public int UserId { get; set; }
        }
        
        private TestUser[] testUsers = new TestUser[]
        {
            new TestUser { Login = "admin", Password = "admin123", Role = "Администратор", Name = "Иван Админов", UserId = 1 },
            new TestUser { Login = "master", Password = "master123", Role = "Мастер", Name = "Дмитрий Смирнов", UserId = 2 },
            new TestUser { Login = "client", Password = "client123", Role = "Клиент", Name = "Алексей Сидоров", UserId = 3 },
            new TestUser { Login = "ivanov", Password = "123", Role = "Клиент", Name = "Иван Иванов", UserId = 4 },
            new TestUser { Login = "petrova", Password = "123", Role = "Клиент", Name = "Мария Петрова", UserId = 5 }
        };
        
        public LoginWindow()
        {
            InitializeComponent();
            
            btnLogin.Click += BtnLogin_Click;
            btnRegister.Click += BtnRegister_Click;
            btnClose.Click += (s, e) => Application.Current.Shutdown();
            MouseLeftButtonDown += (s, e) => DragMove();
        }
        
        void BtnLogin_Click(object s, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPass.Password))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            // Поиск пользователя
            var user = Array.Find(testUsers, u => u.Login == txtLogin.Text && u.Password == txtPass.Password);
            
            if (user != null)
            {
                MessageBox.Show($"✅ Добро пожаловать, {user.Name}!\nРоль: {user.Role}", 
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                
                MainWindow main = new MainWindow(user.UserId, user.Role, user.Name);
                main.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("❌ Неверный логин или пароль!\n\nТестовые данные:\nadmin / admin123\nmaster / master123\nclient / client123", 
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        void BtnRegister_Click(object s, RoutedEventArgs e)
        {
            MessageBox.Show("📝 В демо-версии регистрация отключена.\n\nИспользуйте тестовые данные:\nadmin / admin123\nmaster / master123\nclient / client123", 
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}