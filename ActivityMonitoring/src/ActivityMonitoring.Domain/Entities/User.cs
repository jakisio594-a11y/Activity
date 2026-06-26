namespace ActivityMonitoring.Domain.Entities;

/// <summary>Учётная запись пользователя системы учёта посещаемости.</summary>
public class User
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;

    /// <summary>Хэш пароля (PBKDF2). В открытом виде пароль не хранится.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    public int RoleId { get; set; }
    public Role? Role { get; set; }

    public ICollection<VisitEvent> Events { get; set; } = new List<VisitEvent>();
}
