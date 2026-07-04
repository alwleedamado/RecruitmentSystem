namespace RecruitmentSystem.Application.Features.Users;

public class CreateUserRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;

    // Role as string so it can be validated with a friendly error message
    public string Role { get; set; } = string.Empty;
}
