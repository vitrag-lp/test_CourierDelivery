namespace SharedKernel
{
    public class ErrorResponse
    { 
        public ErrorResponse(int badRequest, string title, string message, IEnumerable<string> details)
        {
            this.StatusCode = badRequest;
            this.Error = title;
            this.Message = message;
            this.Details = details;
        }

        public int StatusCode { get; set; }
        public string Error { get; set; }
        public string Message { get; set; }
        public IEnumerable<string>? Details { get; set; } = null;
    }
}
