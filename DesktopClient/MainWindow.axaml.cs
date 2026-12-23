using System;
using System.IO;
using System.Net.Http.Json;
using System.Net.Security;
using System.Text.Json;
using System.Text.Json.Serialization;
using Avalonia.Controls;
using DesktopClient.Models;
using MsBox.Avalonia;

namespace DesktopClient;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Opened += MainWindow_Opened;
    }

    private async void MainWindow_Opened(object? sender, System.EventArgs e)
    {
        // Автоматический заход мастера в аккаунт
        if(!File.Exists("auth.txt")) return;

        string savedToken = File.ReadAllText("auth.txt").Trim();
        if(string.IsNullOrEmpty(savedToken)) return;

        EmailTb.IsEnabled = false;
        PasswordTb.IsEnabled = false;
        EnterBtn.IsEnabled = false;
        EnterBtn.Content = "Загрузка...";

        try
        {
            Session.SetToken(savedToken);
            var response = await Session.Client.GetAsync("api/Auth/me");

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var options = new JsonSerializerOptions {PropertyNameCaseInsensitive = true};
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<UserProfileDto>>(json, options);

                if(result != null && result.Success && result.Data != null)
                {
                    Session.FullName = result.Data.Surname + " " + result.Data.Name;
                    Session.Role = result.Data.Role;
                    Session.IdWork = result.Data.IdWork;

                    new HomeWindow().Show();
                    this.Close();
                    return;
                }
            }

            // если токен теперь недействителен
            File.Delete("auth.txt");
            Session.Token = "";
        }
        catch
        {
            
        }
        finally
        {
            EmailTb.IsEnabled = true;
            PasswordTb.IsEnabled = true;
            EnterBtn.IsEnabled = true;
            EnterBtn.Content = "Войти";
        }
    }

    private async void EnterBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        // Типа валидация данных
        ErrorTb.IsVisible = false;
        string email = EmailTb.Text.Trim() ?? "";
        string password = PasswordTb.Text.Trim() ?? "";

        if(password.Length < 8)
        {
            ErrorTb.Text="Ошибка: Длина пароля должна быть минимум 8 символов";
            ErrorTb.IsVisible = true;
            return;
        }

        var parts = email.Split("@");
        if(parts.Length != 2)
        {
            ErrorTb.Text = "Ошибка: Некорректный email";
            ErrorTb.IsVisible = true;
            return;
        }
        if (!parts[1].Contains("."))
        {
            ErrorTb.Text = "Ошибка: Некорректный email";
            ErrorTb.IsVisible = true;
            return;
        }


        // Блокировка всего во время ожидания ответа
        EmailTb.IsEnabled = false;
        PasswordTb.IsEnabled = false;
        EnterBtn.IsEnabled = false;
        EnterBtn.Content = "Загрузка...";

        try
        {
            var data = new LoginRequest{Email = email, Password = password};
            string url = $"api/Auth/login?email={Uri.EscapeDataString(email)}&password={Uri.EscapeDataString(password)}";
            var response = await Session.Client.PostAsync(url, null);

            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                var options = new JsonSerializerOptions {PropertyNameCaseInsensitive = true };
                var json = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiResponse<LoginResponse>>(json, options);

                if(result != null && result.Success && result.Data != null)
                {
                    // Созраняем данные в Session
                    Session.SetToken(result.Data.Token);
                    Session.FullName = result.Data.Surname + " " + result.Data.Name;
                    Session.Role = result.Data.Role;
                    Session.IdWork = result.Data.IdWork;

                    // Если кнопка про запомнить нажата - сохраняем токен в файл
                    if(RememberMeCb.IsChecked == true)
                    {
                        File.WriteAllText("auth.txt", result.Data.Token);
                    }

                    new HomeWindow().Show();
                    this.Close();
                    return;
                }
            }
            else if(response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                ErrorTb.Text = "Ошибка: Неверный email или пароль";
                ErrorTb.IsVisible = true;
            }
            else if(response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            {
                ErrorTb.Text = "Ошибка: Сервер временно недоступен. Попробуйте позже";
                ErrorTb.IsVisible = true;
            }
            else
            {
                ErrorTb.Text = "Ошибка: Ошидка соединения с сервером. Проверьте доступность сети";
                ErrorTb.IsVisible = true;
            }
        }
        catch
        {
            ErrorTb.Text = "Ошибка: Ошидка соединения с сервером. Проверьте доступность сети";
            ErrorTb.IsVisible = true;
        }
        finally
        {
            // Возврат к изначальному состоянию
            EmailTb.IsEnabled = true;
            PasswordTb.IsEnabled = true;
            EnterBtn.IsEnabled = true;
            EnterBtn.Content = "Войти";
        }

    }

    private void ForgotPasswordBtn_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var msg = MessageBoxManager.GetMessageBoxStandard("Внимание", "Для восстановления пароля обратитесь к администратору системы");
        msg.ShowWindowDialogAsync(this);
    }
}