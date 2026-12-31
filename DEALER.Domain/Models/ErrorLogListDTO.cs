namespace DEALER.Domain.Models
{
    /// <summary>Lightweight row shown on the Error Log page.</summary>
    public class ErrorLogListDTO
    {
        public int Id { get; set; }
        public string Message { get; set; }
        public string InnerException { get; set; }
        public string StackTrace { get; set; }
        public string RequestPath { get; set; }
        public string UserName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
