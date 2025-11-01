using Microsoft.EntityFrameworkCore;
using testecsharp.Entidades;
namespace testecsharp.Context

{
    public class AgendaContext : DbContext
    {
        public AgendaContext(DbContextOptions<AgendaContext> options) : base(options)
        {

        }

        public DbSet<Contato> contatoSet { get; set; }
    }
}
