using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.Identity.Client.NativeInterop;
using System.Net;
namespace SkyReservation.WebAPI.Wrappers;
public record Error(string Code , string Message)
{
    public static readonly Error None = new(string.Empty,string.Empty);
    public static readonly Error Create = new("با موفقیت ساخته شد","201");
    public static readonly Error UserInvalid = new("کاربر یافت نشد",string.Empty);
    public static readonly Error PasswordInvalid = new(string.Empty,string.Empty);
}
public class Result
{
    public bool IsSuccess { get; private set; }
    public bool IsFailur => !IsSuccess;
    public HttpStatusCode Status { get;  set; }
    public string Message { get; private set; }
    public DateTime DateTime { get; private set; }
    public Error? Error { get; set; }

    //Method
    public static Success(HttpStatusCode = HttpStatusCode.OK,string? Message =null)=>
        new (true,Message,);
}
public class Result<T> : Result
{
    public T? Data { get; set; }
}
