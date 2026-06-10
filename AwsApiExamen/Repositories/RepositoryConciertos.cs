using AwsApiExamen.Data;
using AwsApiExamen.Models;
using Microsoft.EntityFrameworkCore;

namespace AwsApiExamen.Repositories
{
    public class RepositoryConciertos
    {
        private ConciertosContext context;

        public RepositoryConciertos(ConciertosContext context)
        {
            this.context = context;
        }

        public async Task<List<Evento>> GetEventosAsync()
        {
            return await this.context.Eventos.ToListAsync();
        }

        public async Task<List<Categoria>> GetCategoriasAsync()
        {
            return await this.context.Categorias.ToListAsync();
        }

        public async Task<List<Evento>> GetEventosCategoriaAsync(int idCategoria)
        {
            return await this.context.Eventos.Where(z => z.IdCategoria == idCategoria).ToListAsync();
        }
    }
}
