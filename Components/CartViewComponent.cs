using Microsoft.AspNetCore.Mvc;

namespace _7._3.Components
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
