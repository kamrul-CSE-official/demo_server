using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace OneDashboard.Controllers
{
    public class HomeController : Controller
    {
        private readonly EndpointDataSource _endpointDataSource;
        private readonly string _connectionString;

        public HomeController(EndpointDataSource endpointDataSource, IConfiguration configuration)
        {
            _endpointDataSource = endpointDataSource;
            _connectionString = configuration.GetConnectionString("DatabaseConnection")
                ?? throw new ArgumentNullException(nameof(configuration), "DatabaseConnection string is null.");
        }

        public IActionResult Index()
        {
            var builder = new SqlConnectionStringBuilder(_connectionString);
            var dataSource = builder.DataSource;

            ViewBag.DataSource = dataSource;

            return View();
        }

        public IActionResult AllRoute()
        {
            var groupedRoutes = _endpointDataSource.Endpoints
                .OfType<RouteEndpoint>()
                .Where(e => e.RoutePattern?.RawText != null && e.RoutePattern.RawText.StartsWith("api"))
                .Select(static e => new
                {
                    RoutePattern = e.RoutePattern.RawText,
                    Controller = e.RoutePattern.RawText.Split('/', StringSplitOptions.RemoveEmptyEntries).ElementAtOrDefault(1),
                    HttpMethods = e.Metadata.OfType<HttpMethodMetadata>().FirstOrDefault()?.HttpMethods
                })
                .GroupBy(x => x.Controller)
                .ToDictionary(g => g.Key ?? "Unknown", g => g.ToList());

            return View(groupedRoutes);
        }
    }
}
