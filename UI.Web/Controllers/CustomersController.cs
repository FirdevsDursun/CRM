using Core.Abstracts.IServices;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace UI.Web.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomerService Service;
     
        public CustomersController(ICustomerService service)
        {
            this.Service = service;
        }
        public async Task<IActionResult> Index()
        {
            return View(await Service.GetAllAsync(User));
        }
    }
}
