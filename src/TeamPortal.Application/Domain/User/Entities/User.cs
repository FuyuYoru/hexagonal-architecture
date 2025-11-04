namespace TeamPortal.Application.Domain.Entities.User;

public enum UserRole
{
    Admin = 1,
    Moderator = 2,
    Employee = 3,
}

public class User
{
    public Guid Id { get; set; }
    public UserRole Role { get; set; } = UserRole.Employee;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Patronymic { get; set; } = null;
    public DateOnly BirthDate { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public bool IsActive { get; set; } = true;
    // public int Age =>
    //     DateTime.Today.Year - BirthDate.Year -
    //     (BirthDate > DateTime.Today.AddYears(-(DateTime.Today.Year - BirthDate.Year)) ? 1 : 0);
}