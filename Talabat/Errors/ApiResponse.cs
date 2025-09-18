
namespace Talabat.Errors
{
    public class ApiResponse
    {
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public ApiResponse(int statusCode, string?message = null)
        {
            StatusCode = statusCode;
            Message = message ?? GetDefaultMessageForStatusCode(StatusCode);
        }

        private string? GetDefaultMessageForStatusCode(int? statusCode)
        {
            //500 => internal server error 
            //400 => Bad request 
            //401 => Aunathorize 
            //404 => not found 
            // C# 7
            return StatusCode switch //Switch expresion 
            {
                400 => "Bad Request",
                401 => "You Are Not Authorize",
                404 => "Request Not Found ",
                500 => "Internal Server Error",
                _ => null
            };
        }

    }
}
