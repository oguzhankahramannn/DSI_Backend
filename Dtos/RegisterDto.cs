public class RegisterDto
{
    public string Username { get; set; }
    public string Password { get; set; }
    public int RoleId { get; set; }

     public int? EmployeeId { get; set; }  // Opsiyonel olduğu için nullable


}
