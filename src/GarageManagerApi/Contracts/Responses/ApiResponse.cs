namespace GarageManagerApi.Contracts.Responses
{
    public class ApiResponse<T>
    {
        public int StatusCode { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Result { get; set; }
        public List<string> Errors { get; set; } = new List<string>();

        public static ApiResponse<T> Success(T result, int statusCode = 200, string message = "Success")
        {
            return new ApiResponse<T>
            {
                StatusCode = statusCode,
                Message = message,
                Result = result
            };
        }

        public static ApiResponse<T> Fail(int statusCode = 404, string message = "Not Found", IEnumerable<string>? errors = null)
        {
            return new ApiResponse<T>
            {
                StatusCode = statusCode,
                Message = message,
                Result = default(T),
                Errors = errors?.ToList() ?? new List<string>()
            };
        }
    }
}
