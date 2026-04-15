using Microsoft.AspNetCore.Mvc;

namespace Main.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ShopController : ControllerBase
    {
        public class PurchaseRequest
        {
            public int Id { get; set; }
            public int Credits { get; set; }
            public DateTime Time { get; set; }
            public bool Approved { get; set; } = false;
        }

        public class PurchaseCode
        {
            public string Code { get; set; } = "";
            public int Credits { get; set; }
            public DateTime Expiry { get; set; }
        }

        public static List<PurchaseRequest> pendingRequests = new();
        private static int nextId = 1;

        public static List<PurchaseCode> activeCodes = new();

        private string GenerateCode(int credits)
        {
            var rng = new Random();
            return $"{credits}-{rng.Next(100000, 999999)}";
        }

        public class CreditPurchaseRequest
        {
            public int Credits { get; set; }   // how many credits to give
        }

        public class ShopResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; } = "";
            public int Credits { get; set; }
        }

        [HttpPost("buy-credits")]
        public ActionResult<ShopResponse> BuyCredits([FromBody] CreditPurchaseRequest request)
        {
            var priceTable = new Dictionary<int, int>
    {
        {100, 10},
        {210, 20},
        {330, 30},
        {460, 40},
        {9, 1},
        {29, 3}
    };

            if (!priceTable.ContainsKey(request.Credits))
            {
                return BadRequest(new ShopResponse
                {
                    Success = false,
                    Message = "Invalid credit amount"
                });
            }

            var req = new PurchaseRequest
            {
                Id = nextId++,
                Credits = request.Credits,
                Time = DateTime.UtcNow
            };

            pendingRequests.Add(req);

            return Ok(new ShopResponse
            {
                Success = true,
                Message =
                $"Request ID: {req.Id}\n\n" +
                $"Send payment to:\n" +
                $"Bank: ECOBANK\n" +
                $"Account: 31545015490\n\n" +
                $"Then send the Request ID to WhatsApp:\n" +
                $"+237675918441\n\n" +
                $"You will receive a redeem code after confirmation."
            });
        }

        public class RedeemRequest
        {
            public string Code { get; set; } = "";
        }

        [HttpPost("redeem")]
        public ActionResult<ShopResponse> Redeem([FromBody] RedeemRequest request)
        {
            var entry = activeCodes.FirstOrDefault(c => c.Code == request.Code);

            if (entry == null)
            {
                return BadRequest(new ShopResponse
                {
                    Success = false,
                    Message = "Invalid code"
                });
            }

            if (entry.Expiry < DateTime.UtcNow)
            {
                activeCodes.Remove(entry);

                return BadRequest(new ShopResponse
                {
                    Success = false,
                    Message = "Code expired"
                });
            }

            activeCodes.Remove(entry);

            return Ok(new ShopResponse
            {
                Success = true,
                Message = $"Redeemed {entry.Credits} credits",
                Credits = entry.Credits
            });
        }
    }
}
