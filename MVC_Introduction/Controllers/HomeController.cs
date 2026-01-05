using Microsoft.AspNetCore.Mvc;
using MVC_Introduction.Data;
using MVC_Introduction.Models;

namespace MVC_Introduction.Controllers
{
    public class HomeController : Controller
    {
        /*
        public string Index()
        {
            return "anasayfa";
        }
        
        public string About()
        {
            return "hakkimizda";
        }

        public string Contact() 
        {
            return "iletisim";
        }
        */

        public IActionResult Index()
        {
            List<string> list = new List<string> {
            "data 1", "data 2", "data 3"};

            //model transfer 

            return View(list);
        }

        //get
        public IActionResult Contact()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Contact(ContactModel contactModel)
        {
            ContactData.contacts.Add(contactModel);
            return View();
        }

        public IActionResult About()
        {
            return View();
        }

        

    }
}
