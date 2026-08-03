using System;

namespace Application.Core;

public class Results<T>
{
    public bool IsSuccess { get; set; }
    public T? Value { get; set; }
    public string? Error { get; set; }

    public int Code { get; set; }

    public static Results<T> Success(T value)
    {
        return new Results<T> { IsSuccess = true, Value = value };
    }

    public static Results<T> Failure(string error, int code)
    {
        return new Results<T> { IsSuccess = false, Error = error, Code = code };
    }

}