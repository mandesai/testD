namespace CrudDemo.MVC.Models
{
    public class LoginResponse
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public string Data { get; set; } = "";
    }
}
