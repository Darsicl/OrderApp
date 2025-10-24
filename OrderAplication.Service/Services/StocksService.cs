using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using OrderAplication.Date.MSSQL;
using OrderAplication.Entities.DTO;
using OrderAplication.Entities.Models;
using OrderAplication.Service.Interfaces;
using System.Data;
using System.Text.Json;

namespace OrderAplication.Service.Services
{
    public class StocksService : IStocksService
    {
        private readonly StockMarketDbContext _stockMarketDbContext;
        private readonly IFinnhubService _finnhubService;
        public StocksService(StockMarketDbContext stockMarketDbContext, IFinnhubService finnhubService)
        {
            _stockMarketDbContext = stockMarketDbContext;
            _finnhubService = finnhubService;
        }
        public async Task<BuyOrderResponse> CreateBuyOrder(BuyOrderRequest? buyOrderRequest)
        {
            if (buyOrderRequest == null)
                throw new ArgumentNullException(nameof(buyOrderRequest));

            if (string.IsNullOrWhiteSpace(buyOrderRequest.StockSymbol))
                throw new ArgumentException("Stock symbol cannot be null or empty.");

            if (buyOrderRequest.Quantity < 1 || buyOrderRequest.Quantity > 100000)
                throw new ArgumentException("Quantity should be between 1 and 100000");

            var quote = await _finnhubService.GetStockPriceQuote(buyOrderRequest.StockSymbol);

            if (quote == null || !quote.TryGetValue("c", out var currentPriceObj))
                throw new Exception("Unable to retrieve stock price quote.");

            double currentPrice = 0;

            if (currentPriceObj is JsonElement element)
            {
                if (element.ValueKind == JsonValueKind.Number)
                    currentPrice = element.GetDouble();
                else if (element.ValueKind == JsonValueKind.String && double.TryParse(element.GetString(), out var parsed))
                    currentPrice = parsed;
                else
                    throw new Exception("Invalid price format.");
            }
            else
            {
                currentPrice = Convert.ToDouble(currentPriceObj);
            }

            var buyOrder = new BuyOrder
            {
                BuyOrderId = Guid.NewGuid(),
                StockSymbol = buyOrderRequest.StockSymbol,
                StockName = buyOrderRequest.StockName,
                Price = currentPrice,
                Quantity = buyOrderRequest.Quantity,
                DateAndTimeOfOrder = DateTime.Now
            };

            _stockMarketDbContext.BuyOrders.Add(buyOrder);
            await _stockMarketDbContext.SaveChangesAsync();

            var response = new BuyOrderResponse
            {
                BuyOrderId = buyOrder.BuyOrderId,
                StockSymbol = buyOrder.StockSymbol,
                StockName = buyOrder.StockName,
                Price = buyOrder.Price,
                Quantity = buyOrder.Quantity,
                DateAndTimeOfOrder = buyOrder.DateAndTimeOfOrder,
                TradeAmount = buyOrder.Price * buyOrder.Quantity
            };

            return response;

        }

        public async Task<SellOrderResponse> CreateSellOrder(SellOrderRequest? sellOrderRequest)
        {
            if (sellOrderRequest == null)
                throw new ArgumentNullException(nameof(sellOrderRequest));

            if (string.IsNullOrWhiteSpace(sellOrderRequest.StockSymbol))
                throw new ArgumentException("Stock symbol cannot be null or empty.");
            
            if (sellOrderRequest.Quantity < 1 || sellOrderRequest.Quantity > 100000)
                throw new ArgumentException("Quantity should be between 1 and 100000");

            var quote = await _finnhubService.GetStockPriceQuote(sellOrderRequest.StockSymbol);

            if (quote == null || !quote.TryGetValue("c", out var currentPriceObj))
                throw new Exception("Unable to retrieve stock price quote.");

            double currentPrice = 0;

            if (currentPriceObj is JsonElement element)
            {
                if (element.ValueKind == JsonValueKind.Number)
                    currentPrice = element.GetDouble();
                else if (element.ValueKind == JsonValueKind.String && double.TryParse(element.GetString(), out var parsed))
                    currentPrice = parsed;
                else
                    throw new Exception("Invalid price format.");
            }
            else
            {
                currentPrice = Convert.ToDouble(currentPriceObj);
            }

            var sellOrder = new SellOrder
            {
                SellOrderID = Guid.NewGuid(),
                StockSymbol = sellOrderRequest.StockSymbol,
                StockName = sellOrderRequest.StockName,
                Price = currentPrice,
                Quantity = sellOrderRequest.Quantity,
                DateAndTimeOfOrder = DateTime.Now
            };

            _stockMarketDbContext.SellOrders.Add(sellOrder);
            await _stockMarketDbContext.SaveChangesAsync();

            var response = new SellOrderResponse
            {
                SellOrderId = sellOrder.SellOrderID,
                StockSymbol = sellOrder.StockSymbol,
                StockName = sellOrder.StockName,
                Price = sellOrder.Price,
                Quantity = sellOrder.Quantity,
                DateAndTimeOfOrder = sellOrder.DateAndTimeOfOrder,
                TradeAmount = sellOrder.Price * sellOrder.Quantity
            };

            return response;
        }

        public async Task<List<BuyOrderResponse>> GetBuyOrders()
        {
            return await _stockMarketDbContext.BuyOrders
                .Select(b => new BuyOrderResponse
                {
                    BuyOrderId = b.BuyOrderId,
                    StockSymbol = b.StockSymbol,
                    StockName = b.StockName,
                    DateAndTimeOfOrder = b.DateAndTimeOfOrder,
                    Quantity = b.Quantity,
                    Price = b.Price,
                    TradeAmount = (double)b.Price * b.Quantity
                })
                .ToListAsync();
        }

        public async Task<List<SellOrderResponse>> GetSellOrders()
        {
            return await _stockMarketDbContext.SellOrders
                .Select(s => new SellOrderResponse
                {
                    SellOrderId = s.SellOrderID,
                    StockSymbol = s.StockSymbol,
                    StockName = s.StockName,
                    DateAndTimeOfOrder = s.DateAndTimeOfOrder,
                    Quantity = s.Quantity,
                    Price = s.Price,
                    TradeAmount = (double)s.Price * (double)(int)s.Quantity
                })
                .ToListAsync();
        }
    }
}
