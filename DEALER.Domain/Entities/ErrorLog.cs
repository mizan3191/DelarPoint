namespace DEALER.Domain
{
    /// <summary>
    /// Application error captured by the global error boundary, the request
    /// middleware or a page's catch block and stored in dbo.ErrorLogs.
    /// </summary>
    public class ErrorLog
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
