using Gesti_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gesti_api.Controller
{
    [ApiController]
    [Route("api/equipamentoDisponivel")]
    public class EquipamentoDisponivelController : ControllerBase
    {
         private readonly IEquipamentoDisponivel _service;

        public EquipamentoDisponivelController(IEquipamentoDisponivel service)
        {
            _service = service;
        }

        [HttpGet("buscarEquip/{id}")]
        public IActionResult BuscaEquip(int id)
        {
            var userEquip = _service.BuscarEquip(id);
            return Ok(userEquip);
        }
        [HttpGet("todos")]
        public IActionResult TodosEquipamentosDisp()
        {
            var equip = _service.TodosEquipDisp();
            return Ok(equip);
        }
    }
}