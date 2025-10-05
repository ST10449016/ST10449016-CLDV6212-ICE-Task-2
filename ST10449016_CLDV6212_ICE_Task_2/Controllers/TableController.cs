using Azure.Data.Tables;
using Microsoft.AspNetCore.Mvc;
using ST10449016_CLDV6212_ICE_Task_2.Models;

namespace ST10449016_CLDV6212_ICE_Task_2.Controllers
{
    public class TableController : Controller
    {
        private readonly string _connectionString;
        private readonly string _tableName = "CustomerTable";

        public TableController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("AzureStorage");
        }

        public IActionResult Index()
        {
            var tableClient = new TableClient(_connectionString, _tableName);
            tableClient.CreateIfNotExists();

            var entities = tableClient.Query<CustomerEntity>().ToList();
            return View(entities);
        }

        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Add(CustomerEntity entity)
        {
            var tableClient = new TableClient(_connectionString, _tableName);
            tableClient.CreateIfNotExists();
            tableClient.AddEntity(entity);

            return RedirectToAction("Index");
        }
    }
}

