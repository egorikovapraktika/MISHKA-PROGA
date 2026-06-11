using System;
using System.Data.SqlClient;
using System.Windows;

namespace AutoService
{
    public partial class RegisterWindow : Window
    {
        string connectionString;
        
        public RegisterWindow(string conn)
        {
            InitializeComponent();
            connectionString = conn;
            
            btnRegister.Click += BtnRegister_Click;
            btnCancel.Click += (s, e) => this.Close();
        }
        
        private void BtnRegister_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Введите пароль!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            if (txtPassword.Password != txtPasswordConfirm.Password)
            {
                MessageBox.Show("Пароли не совпадают!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM AppUsers WHERE Username = @login", conn);
                    checkCmd.Parameters.AddWithValue("@login", txtLogin.Text);
                    int exists = (int)checkCmd.ExecuteScalar();
                    
                    if (exists > 0)
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    
                    string sqlUser = @"INSERT INTO AppUsers (Username, PasswordHash, Role) 
                                     VALUES (@login, @pass, 'Клиент')";
                    SqlCommand cmdUser = new SqlCommand(sqlUser, conn);
                    cmdUser.Parameters.AddWithValue("@login", txtLogin.Text);
                    cmdUser.Parameters.AddWithValue("@pass", txtPassword.Password);
                    cmdUser.ExecuteNonQuery();
                    
                    MessageBox.Show("✅ Регистрация успешна!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}