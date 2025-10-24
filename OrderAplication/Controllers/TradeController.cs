using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderAplication.Entities.DTO;
using OrderAplication.Service.Interfaces;

namespace OrderAplication.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class TradeController : ControllerBase
    {
        private readonly IFinnhubService _finnhubService;
        private readonly IStocksService _stocksService;

        public TradeController(IFinnhubService finnhubService, IStocksService stocksService)
        {
            _finnhubService = finnhubService;
            _stocksService = stocksService;
        }

        [HttpGet("company-profile/{stockSymbol}")]
        public async Task<IActionResult> GetCompanyProfile(string stockSymbol)
        {
            var profile = await _finnhubService.GetCompanyProfile(stockSymbol);

            if (profile == null)
            {
                return NotFound($"Company profile for symbol '{stockSymbol}' not found.");
            }

            return Ok(profile);
        }

        [HttpGet("stock-quote/{stockSymbol}")]
        public async Task<IActionResult> GetStockByQuote(string stockSymbol)
        {
            var profile = await _finnhubService.GetStockPriceQuote(stockSymbol);

            if (profile == null)
            {
                return NotFound($"Stock quote for symbol '{stockSymbol}' not found.");
            }

            return Ok(profile);
        }

        [HttpPost("buy")]
        public async Task<IActionResult> CreateBuyOrder([FromBody] BuyOrderRequest buyOrderRequest)
        {
            var response = await _stocksService.CreateBuyOrder(buyOrderRequest);

            if (response == null)
            {
                return BadRequest("Failed to create buy order.");
            }

            return Ok(response);
        }

        [HttpPost("sell")]
        public async Task<IActionResult> CreateSellOrder([FromBody] SellOrderRequest sellOrderRequest)
        {
            var response = await _stocksService.CreateSellOrder(sellOrderRequest);
            if (response == null)
            {
                return BadRequest("Failed to create sell order.");
            }
            return Ok(response);
        }

        [HttpGet("buy-orders")]
        public async Task<IActionResult> GetBuyOrders()
        {
            var buyOrders = await _stocksService.GetBuyOrders();
            if (buyOrders == null)
                return NotFound("No buy orders found.");
            return Ok(buyOrders);
        }

        [HttpGet("sell-orders")]
        public async Task<IActionResult> GetSellOrders()
        {
            var sellOrders = await _stocksService.GetSellOrders();
            if (sellOrders == null)
                return NotFound("No sell orders found.");
            return Ok(sellOrders);
        }
    }
}
