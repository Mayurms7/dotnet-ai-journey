using Microsoft.AspNetCore.Mvc;

namespace ControllersLearning.Controllers;

public class HomeController 
{
    [Route("hello")]
   public string HelloMethod()
    {
        return "Hello from HomeController!";
    } 
}
