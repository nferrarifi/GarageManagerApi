namespace GarageManagerApi.Services
{
    public class ServiceResult<T>
    {
        public bool Success { get; set; }
        public string? Error { get; set; }
        public T? Data { get; set; }
        public ServiceErrorType? ErrorType { get; set; }
        public ServiceResult(bool success, string? error = null, T? data = default, ServiceErrorType? errorType = null)
        {
            Success = success;
            Error = error;
            Data = data;
            ErrorType = errorType;
        }
    }
}
