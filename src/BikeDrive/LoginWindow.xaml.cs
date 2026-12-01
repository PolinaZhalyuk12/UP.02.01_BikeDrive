using System.Windows;
using BikeDrive.Data;
using BikeDrive.Helpers;
using Microsoft.EntityFrameworkCore;

namespace BikeDrive;
/// <summary>
/// Класс отвечает за отображение и обработку окна авторизации пользователя.
/// Предоставляет методы для отображения формы входа, проверки учётных данных и управления сеансом.
/// </summary>
public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginBox.Text.Trim();
        string password = PasswordBox.Password;

        if (login == "" || password == "")
        {
            MessageHelper.ShowWarning("Введите логин и пароль. Если у вас нет учётной записи, нажмите «Войти как гость».");
            return;
        }

        try
        {
            using var db = new BikeDriveContext();
            var user = db.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user == null)
            {
                MessageHelper.ShowError("Неверный логин или пароль. Проверьте раскладку клавиатуры и попробуйте ещё раз.");
                PasswordBox.Clear();
                return;
            }

            Session.CurrentUser = user;
            OpenProducts();
        }
        catch (Exception ex)
        {
            MessageHelper.ShowError("Не удалось подключиться к базе данных. Проверьте, что SQL Server запущен " +
                                    "и в BikeDriveContext указано правильное имя сервера.\n\n" + ex.Message);
        }
    }

    private void GuestButton_Click(object sender, RoutedEventArgs e)
    {
        Session.CurrentUser = null;
        OpenProducts();
    }

    private void OpenProducts()
    {
        var productsWindow = new ProductsWindow();
        productsWindow.Show();
        Close();
    }
}
