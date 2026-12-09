using Microsoft.AspNetCore.Mvc;
using PetShopRods.Domain.Entities;

namespace PetShopRods.Controllers
{
    public class TesteController : Controller
    {
        // GET: TesteController
        public string Index(int id)
        {
            return "Index do " + id.ToString();
        }

        public JsonResult UmaAction(int id, string nome)
        {
            var produto = new Produto()
            {
                Id = id,
                Nome = nome,
                Ativo = true,
                Valor = 150,
                CriadoEm = DateTime.Now
            };
            return Json(produto);
        }

        [HttpPost]
        [ActionName("Produto")]
        public JsonResult SegundaAction([FromBody] Produto p)
        {
            return Json(p);
        }

    }
}
