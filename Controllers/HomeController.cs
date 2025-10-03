using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using AzureTableMvcDemo.Models;
using AzureTableMvcDemo.Services;

namespace AzureTableMvcDemo.Controllers
{
    public class HomeController : Controller
    {
        private readonly AzureTableService _tableService;

        public HomeController(AzureTableService tableService)
        {
            _tableService = tableService;
        }

        public async Task<IActionResult> Index()
        {
            await _tableService.EnsureTableAsync();
            var products = await _tableService.GetProductsAsync("default");
            return View(products);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(string name, int quantity, double price)
        {
            var product = new ProductEntity
            {
                PartitionKey = "default",
                RowKey = Guid.NewGuid().ToString(),
                Name = name,
                Quantity = quantity,
                Price = price
            };

            await _tableService.InsertOrUpdateProductAsync(product);
            return RedirectToAction(nameof(Index));
        }
    }
}
