using Microsoft.AspNetCore.Mvc;

namespace MyFirstASPNETBlankProjectFun.Controllers
{
    public class HomeController : Controller    //NameController has to match the folder in Views
    {
        public IActionResult Index()        //the method name here has to match the fileName in Views
        {
            return View("Index");/*If no file is put in the paren. of View then
                            it would default to the name of the method
                            in this case. But here since we have Index it would
                            default to Index everytime*/
        }

        public IActionResult FanMail()      //the method name here has to match the fileName in Views
        {
            return View(); /*If no file is put in the paren. of View then
                            it would default to the name of the method
                            in this case ==> FanMail*/
        }
    }
}
