using BikeDrive.Models;

namespace BikeDrive.Helpers;

public static class Session
{
    public const string AdminRole = "Администратор";
    public const string ManagerRole = "Менеджер";
    public const string ClientRole = "Авторизированный клиент";

    public static User CurrentUser { get; set; }

    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role.RoleName == AdminRole;

    public static bool IsManager => CurrentUser != null && CurrentUser.Role.RoleName == ManagerRole;

    public static bool CanSearch => IsAdmin || IsManager;

    public static string UserName => CurrentUser == null ? "Гость" : CurrentUser.FullName;
}
