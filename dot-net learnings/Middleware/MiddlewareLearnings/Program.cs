using MiddlewareLearnings.CustomMiddleware;

namespace MiddlewareLearnings;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        builder.Services.AddTransient<MyCustomMiddleware>();
        builder.Services.AddTransient<MyCustomMiddleware2>();
        var app = builder.Build();
        //First Middleware
        app.Use(async (HttpContext context, RequestDelegate next) =>
        {
            await context.Response.WriteAsync("Hello from the first middleware!");
            await next(context);
            await context.Response.WriteAsync("Bye From First Middleware");
        });
        //custom Middleware 1
        app.UseMiddleware<MyCustomMiddleware>();
        //custom Middleware 2
        app.UseMiddleware<MyCustomMiddleware2>();
        //Second Middleware
        app.Use(async (context, next) =>
        {
            await context.Response.WriteAsync("Hello from the second middleware!");
            await next(context);
        });
        //Terminal Middleware
        app.Run(async (context) =>
        {
            await context.Response.WriteAsync("Hello from the terminal middleware!");
        });
        app.Run();
    }
}
