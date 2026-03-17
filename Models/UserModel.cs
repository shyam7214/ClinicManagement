namespace Fronthend.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Role { get; set; } = "";
        public string? Phone { get; set; }
    }

    public class CreateUserModel
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string Role { get; set; } = "";
        public string? Phone { get; set; }
    }

    public class UsersPageModel
    {
        public List<UserModel> Users { get; set; } = new();
        public CreateUserModel NewUser { get; set; } = new();
        public string? ErrorMessage { get; set; }
        public string? SuccessMessage { get; set; }
    }
}
