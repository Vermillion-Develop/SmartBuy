using System;

namespace SmartBuyShared.RequestsDTO;

public class ApiResult<T>
{
    public bool IsSuccess { get; set; }
    public int StatusCode { get; set; }
    public string? ErrorMessage { get; set; }
    public T? Data { get; set; }

    public static ApiResult<T> Ok(T data, int statusCode = 200) => new()
    {
      IsSuccess = true,
      StatusCode = statusCode,
      Data = data  
    };

    public static ApiResult<T> Fail(string error, int statusCode = 0) => new()
    {
      IsSuccess = false,
      StatusCode = statusCode,
      ErrorMessage = error
    };
}
