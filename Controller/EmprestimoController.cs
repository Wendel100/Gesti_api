using Gesti_api.Model;
using Gesti_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gesti_api.Controller
{
    [ApiController]
    [Route("api/emprestimo")]
    public class EmprestimoController : ControllerBase
    {
 private readonly IEmprestimoService _service;

        public EmprestimoController(IEmprestimoService service)
        {
            _service = service;
        }

        [HttpGet("buscarEquip/{id}")]
        public IActionResult UsuarioEquip(int id)
        {
            List<Usuario> userEquip = _service.BuscarEquip(id);
            return Ok(userEquip);
        }

    }
}