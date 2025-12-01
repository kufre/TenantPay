using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Shared.Common;


public class Result<T>
{
  public bool IsSuccess { get; }
  public string? Error { get; }
  public string? ErrorCode { get; }
  public T Value { get; }

  protected Result(bool isSuccess, string? error, string? errorCode, T value = default!)
  {
    Value = value;
    IsSuccess = isSuccess;
    Error = error;
    ErrorCode = errorCode;
  }

  public static Result<T> Success(T value) => new(true, null, null, value);
  public static Result<T> Failure(string? error, string? errorCode = null) => new(false, error, errorCode, default!);
}

public class ApiResponse<T>
{
  public bool Success { get; init; }
  public string Message { get; init; }
  public T? Data { get; init; }

  private ApiResponse(bool success, string message, T? data = default)
  {
    Success = success;
    Message = message;
    Data = data;
  }

  public static ApiResponse<T> Ok(T data, string? message = "Request successful") => new(true, message ?? string.Empty, data);

  public static ApiResponse<T> BadRequest(string message) => new(false, message);
  public static ApiResponse<T> BadRequestWithCode(T data, string message) => new(false, message, data);

  public static ApiResponse<T> ServerError(string message) => new(false, message);
}
