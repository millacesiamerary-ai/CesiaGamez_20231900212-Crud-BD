using CesiaGamez_20231900212.Domain.Interfaces;

namespace CesiaGamez_20231900212.Application.Services
{
    public class CategoriaDomainService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public CategoriaDomainService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre de la categoría no puede estar vacío.");

            if (nombre.Length > 100)
                throw new ArgumentException("El nombre de la categoría no puede exceder 100 caracteres.");
        }

        public async Task ValidarExistenciaAsync(int id)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(id);
            if (categoria == null)
                throw new KeyNotFoundException($"No existe una categoría con Id {id}.");
        }
    }
}
