using Microsoft.AspNetCore.Mvc;

namespace ControllersLearning.Controllers;

public class HomeController : Controller
{
   [Route("/")]
   public ContentResult Index()
   {
        return new ContentResult
        {
            Content = "Hello from HomePage!",
            ContentType = "text/plain"
        };
   }

    [Route("/about-us")]
    public ContentResult About()
    {
        return new ContentResult
        {
            Content = "{\"Msg\":\"Hello from AboutPage!\"," +
            "Page\":\"About\"}",
            ContentType = "text/json"
        };
    }

    [Route("/contact-us")]
    public ContentResult Contact()
    {
        return Content("Hello from ContactPage!", "text/plain");
    }
}
