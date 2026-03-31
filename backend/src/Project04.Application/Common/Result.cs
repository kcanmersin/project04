namespace Project04.Application.Common;

public class Result<T>
{
    public bool IsSuccess { get; }
    public T? Data { get; }
    public string? Error { get; }
    public int StatusCode { get; }

    private Result(bool isSuccess, T? data, string? error, int statusCode)
    {
        IsSuccess = isSuccess;
        Data = data;
        Error = error;
        StatusCode = statusCode;
    }

    public static Result<T> Success(T data) =>
        new(true, data, null, 200);

    public static Result<T> Created(T data) =>
        new(true, data, null, 201);

    public static Result<T> Failure(string error, int statusCode = 400) =>
        new(false, default, error, statusCode);

    public static Result<T> NotFound(string message = "Kayit bulunamadi.") =>
        new(false, default, message, 404);

    public static Result<T> Unauthorized(string message = "Yetkisiz erisim.") =>
        new(false, default, message, 401);

    public static Result<T> Forbidden(string message = "Bu islem icin yetkiniz yok.") =>
        new(false, default, message, 403);
}
