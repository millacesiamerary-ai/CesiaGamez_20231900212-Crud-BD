using CesiaGamez_20231900212.Domain.Interfaces;

namespace CesiaGamez_20231900212.Application.Services
{
    public class ProductoDomainService
    {
        private readonly ICategoriaRepository _categoriaRepository;

        public ProductoDomainService(ICategoriaRepository categoriaRepository)
        {
            _categoriaRepository = categoriaRepository;
        }

        public void ValidarNombre(string nombre)
        {
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto no puede estar vacío.");

            if (nombre.Length > 150)
                throw new ArgumentException("El nombre del producto no puede exceder 150 caracteres.");
        }

        public void ValidarDescripcion(string descripcion)
        {
            if (descripcion.Length > 500)
                throw new ArgumentException("La descripción no puede exceder 500 caracteres.");
        }

        public async Task ValidarCategoriaExisteAsync(int categoriaId)
        {
            var categoria = await _categoriaRepository.GetByIdAsync(categoriaId);
            if (categoria == null)
                throw new ArgumentException($"No existe una categoría con Id {categoriaId}.");

            if (!categoria.Activo)
                throw new ArgumentException("No se puede asignar una categoría inactiva al producto.");
        }
    }
}
