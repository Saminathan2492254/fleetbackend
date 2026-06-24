namespace UserService.DTO
{
    public class UserCreateDTO
    {
        public string Employee_Id { get; set; }
        public string Email_Id { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // Fleet Manager assigns this
    }

    public class UserLoginDTO
    {
        
        public string Email_Id { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }
}
