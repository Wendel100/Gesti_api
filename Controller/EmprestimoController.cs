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
        [HttpPost("addEquipamento")]
        public IActionResult AdcionarItem(Equipamentos equipamento)
        {
            _service.AddPorItem(equipamento);
            return RedirectToAction("ListaItem", equipamento);
        }

        [HttpPost]
        public IActionResult NovoEmprestimo(Emprestimo emprestimo)
        {
            if (emprestimo == null)
            {
                TempData["MensagemErro"] = "❌ Dados inválidos para o empréstimo.";
                return RedirectToAction("ListaEmprestimo");
            }

            try
            {
                var equipamento = _repository.GetEquipamentoPorSerie(emprestimo.Serie);

                if (equipamento == null)
                {
                    TempData["MensagemErro"] = "❌ Equipamento não encontrado para esse número de série.";
                    return RedirectToAction("ListaEmprestimo");
                }

                if (equipamento.Ativo)
                {
                    TempData["MensagemErro"] = $"⚠️ O equipamento '{equipamento.Modelo}' (Série: {equipamento.Serie}) já está emprestado!";
                    return RedirectToAction("ListaEmprestimo");
                }

                equipamento.Ativo = true;
                _repository.UpdateEquipamento(equipamento);

                emprestimo.EquipamentoId = equipamento.Id;
                emprestimo.Ativo = true;
                emprestimo.DataEmprestimo = DateTime.Now;

                _repository.AddEmprestimo(emprestimo);

                TempData["MensagemSucesso"] = "✅ Empréstimo cadastrado e equipamento marcado como ativo!";
                return RedirectToAction("ListaEmprestimo");
            }
            catch (Exception ex)
            {
                TempData["MensagemErro"] = $"❌ Erro ao cadastrar empréstimo: {ex.Message}";
                return RedirectToAction("ListaEmprestimo");
            }
        }

    }
}