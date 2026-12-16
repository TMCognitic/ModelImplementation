using CqsSample.Api.Infrastructure;
using CqsSample.Domain.Entities;
using CqsSample.Domain.Queries;
using CqsSample.Domain.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tools.Patterns.Results;

namespace CqsSample.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArtisteController : ControllerBase
    {
        private readonly IArtisteRepository _artisteRepository;

        public ArtisteController(IArtisteRepository artisteRepository)
        {
            _artisteRepository = artisteRepository;
        }

        [HttpGet]
        public IActionResult Get()
        {
            Result<IEnumerable<Artiste>> result = _artisteRepository.Handle(new GetArtistesQuery());

            return this.FromResult(result);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            Result<Artiste> result = _artisteRepository.Handle(new GetArtisteByIdQuery(id));

            return this.FromResult(result);
        }
    }
}
