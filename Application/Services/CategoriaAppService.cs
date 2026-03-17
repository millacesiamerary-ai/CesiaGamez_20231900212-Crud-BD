using CesiaGamez_20231900212.Application.DTOs;
using CesiaGamez_20231900212.Domain.Entities;
using CesiaGamez_20231900212.Domain.Interfaces;

namespace CesiaGamez_20231900212.Application.Services
{
    public class CategoriaAppService
    {
        private readonly ICategoriaRepository _repository;
        private readonly CategoriaDomainService _domainService;

        public CategoriaAppService(ICategoriaRepository repository, CategoriaDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
        {
            var categorias = await _repository.GetAllAsync();
            return categorias.Select(c => new CategoriaDto
            {
                Id = c.Id,
                Nombre = c.Nombre,
                Activo = c.Activo
            });
        }

        public async Task<CategoriaDto> CreateAsync(CreateCategoriaDto dto)
        {
            _domainService.ValidarNombre(dto.Nombre);

            var categoria = new Categoria
            {
                Nombre = dto.Nombre,
                Activo = true
            };

            var created = await _repository.AddAsync(categoria);
            return new CategoriaDto
            {
                Id = created.Id,
                Nombre = created.Nombre,
                Activo = created.Activo
            };
        }
    }
}
