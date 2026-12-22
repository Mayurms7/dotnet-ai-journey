using Microsoft.AspNetCore.Mvc;

namespace ControllersLearning.Controllers;

public class HomeController 
{
   [Route("/")]
   public string Index()
   {
        return "Hello from HomePage!";
   }

    [Route("/about-us")]
    public string About()
    {
        return "Hello from AboutPage!";
    }

    [Route("/contact-us")]
    public string Contact()
    {
        return "Hello from ContactPage!";
    }
}
