using Microsoft.AspNetCore.Mvc;
using testecsharp.Context;
using testecsharp.Entidades;
namespace testecsharp.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class contatoController : ControllerBase
    {

        private readonly AgendaContext _context;

        public contatoController(AgendaContext context)
        {
            _context = context;
        }


        // Enviar para o banco de dados via API
        [HttpPost]
        public IActionResult Create(Contato contato)
        {
            _context.Add(contato);
            _context.SaveChanges();
            return Ok(contato);

        }
        
        // Retornar pelo ID 
        [HttpGet("{id}")]
        public IActionResult obterPorId(int id)
        {
            var contato = _context.contatoSet.Find(id);

            if (contato == null )
            {
                return NotFound();
            }
            return Ok(contato);
        }


        // Alterar por ID 
        [HttpPut("{id}")]
        public IActionResult alterarPorId(int id, Contato contato)
        {
            var contatoBanco = _context.contatoSet.Find(id);

            if ( contatoBanco == null )
            {
                return NotFound();
            }

            contatoBanco.Nome = contato.Nome;
            contatoBanco.Telefone = contato.Telefone;
            contatoBanco.ativo = contato.ativo;

            _context.contatoSet.Update(contatoBanco);
            _context.SaveChanges();

            return Ok(contatoBanco);
        }

        // Deletar por id
        [HttpDelete("{id}")]
        public IActionResult deletarPorId(int id)
        {
            var contato = _context.contatoSet.Find(id);
            
            if (contato == null )
            {
                return NotFound();
            }

            _context.contatoSet.Remove(contato);
            _context.SaveChanges();

            return NoContent();
        }

        // Obter por nome 
        [HttpGet("ObterPorNome")]
        public IActionResult obterPorNome(string nome)
        {
            var contato = _context.contatoSet.FirstOrDefault(x => x.Nome.Contains(nome));
            
            if  (contato == null)
            {
                return NotFound();
            } 

            return Ok(contato);
        }
    }
}
