namespace MiddlewareLearnings;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var app = builder.Build();
        //First Middleware
        app.Use(async (HttpContext context, RequestDelegate next) =>
        {
            await context.Response.WriteAsync("Hello from the first middleware!");
            await next(context);
        });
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
