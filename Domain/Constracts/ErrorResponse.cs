using Microsoft.EntityFrameworkCore.Metadata;

namespace DotNetAuth.Domain.Constracts
{
    public class ErrorResponse
    {
        public string Titel { get; set; }
        public int StatusCode { get; set; }
        public string  Message { get; set; }
    }
}
