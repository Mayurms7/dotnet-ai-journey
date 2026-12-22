using Microsoft.AspNetCore.Mvc;
using ControllersLearning.Models;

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
    [Route("/person")]
    public JsonResult Getperson()
    {
        var person = new Person
        {
            Name = "John Doe",
            Email = "john.doe@example.com",
            Age = 30
        };
        return Json(person);
    }
}
