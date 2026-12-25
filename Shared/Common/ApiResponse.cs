using System;
using System.Collections.Generic;
using System.Text;

namespace Shared.Common;

    public class ApiResponse<T>
    {
    public int StatusCode { get; set; }
    public string? Message { get; set; }
    public T? Data { get; set; }

    public static ApiResponse<T> Success(T data, string message = "Success",int StatusCode = 200)
    {
        return new ApiResponse<T>
        {
            StatusCode = StatusCode,
            Message = message ?? "Request successful.",
            Data = data
        };
    }

    public static ApiResponse<T> Fail(int StatusCode,string message)
    {
        return new ApiResponse<T>
        {
            StatusCode = StatusCode,
            Message = message ?? "Request failed.",
            Data = default
        };
    }
}

