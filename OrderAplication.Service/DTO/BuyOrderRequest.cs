

using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;

namespace OrderAplication.Entities.DTO
{
    public class BuyOrderRequest
    {
        [Required]
        public string StockSymbol { get; set; } = string.Empty;

        [Required]
        public string StockName { get; set; } = string.Empty;

        public DateTime DateAndTimeOfOrder { get; set; }

        [Range(1, 100000)]
        public int Quantity { get; set; }
    }
}
