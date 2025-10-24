

using System.ComponentModel.DataAnnotations;

namespace OrderAplication.Entities.DTO
{
    public class SellOrderRequest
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
