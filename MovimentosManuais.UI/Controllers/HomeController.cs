using Microsoft.AspNetCore.Mvc;
using MovimentosManuais.BLL.Interfaces;
using MovimentosManuais.CrossCutting.Entities;
using MovimentosManuais.UI.ViewModels;
using System.Linq;

namespace MovimentosManuais.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMovimentoManualService _service;

        public HomeController(IMovimentoManualService service)
        {
            _service = service;
        }

        public IActionResult Index()
        {
            var vm = new MovimentoManualViewModel();

            vm.Produtos =
                _service.ListarProdutos().ToList();

            vm.Movimentos =
                _service.ListarMovimentos().ToList();

            vm.Cosifs =
                Enumerable.Empty<ProdutoCosif>().ToList();

            return View(vm);
        }

        [HttpPost]
        public IActionResult Inserir(
            MovimentoManualViewModel vm)
        {
            var movimento = new MovimentoManual
            {
                DatMes = vm.DatMes,
                DatAno = vm.DatAno,
                CodProduto = vm.CodProduto,
                CodCosif = vm.CodCosif,
                ValValor = vm.ValValor,
                DesDescricao = vm.DesDescricao,
                CodUsuario = "TESTE"
            };

            _service.InserirMovimento(movimento);

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult CarregarCosif(
            string codProduto)
        {
            var lista =
                _service
                .ListarCosif(codProduto)
                .ToList();

            return PartialView(
                "_CosifOptions",
                lista);
        }
    }
}
