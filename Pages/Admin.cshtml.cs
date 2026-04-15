using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Main.Controllers;

namespace Main.Pages
{
    public class AdminModel : PageModel
    {
        public List<ShopController.PurchaseRequest> Requests { get; set; }
        public List<ShopController.PurchaseCode> Codes { get; set; }

        public void OnGet()
        {
            Requests = ShopController.pendingRequests;
            Codes = ShopController.activeCodes;
        }

        public IActionResult OnPostApprove(int id)
        {
            var req = ShopController.pendingRequests
                .FirstOrDefault(r => r.Id == id);

            if (req != null && !req.Approved)
            {
                req.Approved = true;

                var code = $"{req.Credits}-{new Random().Next(100000, 999999)}";

                ShopController.activeCodes.Add(new ShopController.PurchaseCode
                {
                    Code = code,
                    Credits = req.Credits,
                    Expiry = DateTime.UtcNow.AddMinutes(30)
                });
            }

            return RedirectToPage();
        }

        public IActionResult OnPostReject(int id)
        {
            var req = ShopController.pendingRequests
                .FirstOrDefault(r => r.Id == id);

            if (req != null)
            {
                ShopController.pendingRequests.Remove(req);
            }

            return RedirectToPage();
        }

    }
}
