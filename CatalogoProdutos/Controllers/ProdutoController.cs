using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace CatalogoProdutos.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            List<string> produtos = new List<string> { "Teclado", "Mouse", "Monitor", "Fone", "Tapete" };
            List<double> precos = new List<double> { 120.50, 45.00, 899.90, 75.00, 30.00 };

            ViewBag.Produtos = produtos;
            ViewBag.Precos = precos;

            return View();
        }
    }
}
