using AwsApiExamen.Repositories;
using AwsApiExamen.Models;
using Microsoft.AspNetCore.Mvc;

namespace AwsApiExamen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConciertosController : ControllerBase
    {
        private RepositoryConciertos repo;

        public ConciertosController(RepositoryConciertos repo)
        {
            this.repo = repo;
        }

        // GET /api/conciertos/eventos
        [HttpGet("eventos")]
        public async Task<ActionResult<List<Evento>>> GetEventos()
        {
            return await this.repo.GetEventosAsync();
        }

        // GET /api/conciertos/categorias
        [HttpGet("categorias")]
        public async Task<ActionResult<List<Categoria>>> GetCategorias()
        {
            return await this.repo.GetCategoriasAsync();
        }

        // GET /api/conciertos/eventos/categoria/2
        [HttpGet("eventos/categoria/{idcategoria}")]
        public async Task<ActionResult<List<Evento>>> GetEventosCategoria(int idcategoria)
        {
            return await this.repo.GetEventosCategoriaAsync(idcategoria);
        }
    }
}