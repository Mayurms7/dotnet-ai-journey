namespace MiddlewareLearnings.CustomMiddleware;

public class MyCustomMiddleware2 : IMiddleware
{
    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        await context.Response.WriteAsync("Hello from the custom middleware2!-start");
        await next(context);
        await context.Response.WriteAsync("Bye from the custom-middleware2! End ");
    }
}
