namespace CrudDemo.MVC.Models
{
    public class ApiResponseList<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public List<T>? Data { get; set; }
    }

}
