namespace BudgetTrackerClient.Contracts
{
    public class ApiResult
    {
        public bool IsSuccess { get; private set; }
        public string? Error { get; private set; }

        private ApiResult() { }

        public static ApiResult Success()
        {
            return new ApiResult { IsSuccess = true };
        }

        public static ApiResult Failure(string error)
        {
            if (string.IsNullOrWhiteSpace(error)) throw new ArgumentException("Error cannot be empty.", nameof(error));

            return new ApiResult { IsSuccess = false, Error = error };
        }
    }

    public class ApiResult<T> where T : class
    {
        public bool IsSuccess { get; private set; }
        public T? Data { get; private set; }
        public string? Error { get; private set; }

        private ApiResult()
        {
        }

        public static ApiResult<T> Success(T data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));

            var apiResult = new ApiResult<T>
            {
                IsSuccess = true,
                Data = data,
                Error = null
            };

            return apiResult;
        }

        public static ApiResult<T> Failure(string error)
        {
            if (string.IsNullOrWhiteSpace(error)) throw new ArgumentException("Error cannot be empty.", nameof(error));

            var apiResult = new ApiResult<T>
            {
                IsSuccess = false,
                Data = null,
                Error = error
            };

            return apiResult;
        }
    }
}
