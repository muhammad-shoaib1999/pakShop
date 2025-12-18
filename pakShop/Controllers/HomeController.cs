using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using pakShop.Models;
using System.Diagnostics;
using System.Threading.Tasks;

namespace pakShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly PakShopContext db;
        public HomeController(ILogger<HomeController> logger, PakShopContext context)
        {
            _logger = logger;
            db = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }


        public IActionResult Login()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Login(User data)
        {
            var UserInfo = db.Users.Where(x => x.UEmail == data.UEmail  &&  x.UPassword == data.UPassword).FirstOrDefault();

            if(UserInfo == null)
            {
                TempData["fail"] = "Login Failed Email is not valid";
                return View(data);
            }
            else
            {
                //HttpContext.Session.SetString("email" , UserInfo.UEmail);
                HttpContext.Session.SetInt32("id" , UserInfo.UId);

                TempData["success"] = "Login Successfully";
                return RedirectToAction("Index");
            }          
        }


        public IActionResult Profile()
        {
            int? userId = HttpContext.Session.GetInt32("id");
            var UserInfo = db.Users.FirstOrDefault(x => x.UId == userId);
            
            if (HttpContext.Session.GetInt32("id") == null ||  UserInfo ==null)
            {
                TempData["error"] = "Login Required";
                return RedirectToAction("Login");
            }
            return View(UserInfo);
        }


        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["Logout"] = "Logout Successfull";
            return RedirectToAction("Login");
        }



        public IActionResult Signup()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Signup(User data)
        {
            if (ModelState.IsValid)
            {
                await db.Users.AddAsync(data);
                await db.SaveChangesAsync();

                TempData["AccountCreated"] = "Account Created 	successfully...!";
                return RedirectToAction("Login");

            }

            return View(data);
        }



        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
