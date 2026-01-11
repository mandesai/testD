namespace CrudDemo.MVC.Models
{
    public class ApiResponseSingle<T>
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public T? Data { get; set; }

    }
}
