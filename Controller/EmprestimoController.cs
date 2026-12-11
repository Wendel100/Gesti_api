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
               [HttpGet("todos")]
            public IActionResult TodosEmprestimos()
        {
            var emprestimo = _service.GetEmprestimo();
            
            return Ok(emprestimo);
        }
        [HttpPost("addemprestimo")]
        public IActionResult NovoEmprestimo(Emprestimos emprestimo)
        {
               _service.AddEmprestimo(emprestimo);
               return Ok(emprestimo);
            }
        [HttpDelete("delete/{emprestimos}")]
        public IActionResult DeletarEmprestimo(Emprestimos emprestimos)
        {
            var delete = _service.DeleteEmprestimo(emprestimos);
            return Ok(delete);
        }
            }
        }