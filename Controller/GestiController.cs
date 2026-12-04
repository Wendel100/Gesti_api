using Gesti_api.Model;
using Gesti_api.Services;
using Microsoft.AspNetCore.Mvc;

namespace Gesti_api.Controller
{
    [ApiController]
    [Route("api/gesti")]
    public class GestiController : ControllerBase
    {
        private readonly IGestiService _service;

        public GestiController(IGestiService service)
        {
            _service = service;
        }
           [HttpGet("user/{id}")]
        public IActionResult GetId(int id)
        {
            var user = _service.ListPorId(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        // [HttpGet("name/{name}")]
        // public IActionResult GetName(string name)
        // {
        //     var products = _product.ListByName(name);
        //     return Ok(products);
        // }

        [HttpGet("all")]
        public IActionResult GetAll()
        {
            List<Usuario> users = _service.GetAll();
            return Ok(users);
        }

        [HttpPost("add")]
        public IActionResult ToAdd([FromBody] Usuario users)
        {
            _service.Add(users);
            return Ok($" Usuario adicionado com sucesso: {users.Nome}");
        }

        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok($"Usuario apagado: {id}");
        }

        // [HttpPut("update")]
        // public IActionResult ToUpdate([FromBody] Product product)
        // {
        //     _product.Update(product);
        //     return Ok($"Produto atualizado: {product.Id}");
        // }
    }
}