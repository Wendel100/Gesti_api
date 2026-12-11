using Gesti_api.Model;
using Gesti_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gesti_api.Controller
{
    [ApiController]
    [Route("api/equipamento")]
    public class EquipamentoController : ControllerBase
    {
         private readonly IEquipamentoService _service;

        public EquipamentoController(IEquipamentoService service)
        {
            _service = service;
        }

 
    }
}