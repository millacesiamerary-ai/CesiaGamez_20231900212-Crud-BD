using CesiaGamez_20231900212.Application.DTOs;
using CesiaGamez_20231900212.Domain.Entities;
using CesiaGamez_20231900212.Domain.Interfaces;

namespace CesiaGamez_20231900212.Application.Services
{
    public class ProductoAppService
    {
        private readonly IProductoRepository _repository;
        private readonly ProductoDomainService _domainService;

        public ProductoAppService(IProductoRepository repository, ProductoDomainService domainService)
        {
            _repository = repository;
            _domainService = domainService;
        }

        public async Task<IEnumerable<ProductoDto>> GetAllAsync()
        {
            var productos = await _repository.GetAllAsync();
            return productos.Select(p => new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                CategoriaId = p.CategoriaId,
                CategoriaNombre = p.Categoria?.Nombre,
                Activo = p.Activo
            });
        }

        public async Task<ProductoDto?> GetByIdAsync(int id)
        {
            var producto = await _repository.GetByIdAsync(id);
            if (producto == null) return null;

            return new ProductoDto
            {
                Id = producto.Id,
                Nombre = producto.Nombre,
                Descripcion = producto.Descripcion,
                CategoriaId = producto.CategoriaId,
                CategoriaNombre = producto.Categoria?.Nombre,
                Activo = producto.Activo
            };
        }

        public async Task<ProductoDto> CreateAsync(CreateProductoDto dto)
        {
            _domainService.ValidarNombre(dto.Nombre);
            _domainService.ValidarDescripcion(dto.Descripcion);
            await _domainService.ValidarCategoriaExisteAsync(dto.CategoriaId);

            var producto = new Producto
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CategoriaId = dto.CategoriaId,
                Activo = true
            };

            var created = await _repository.AddAsync(producto);
            return new ProductoDto
            {
                Id = created.Id,
                Nombre = created.Nombre,
                Descripcion = created.Descripcion,
                CategoriaId = created.CategoriaId,
                Activo = created.Activo
            };
        }

        public async Task<ProductoDto?> UpdateAsync(int id, UpdateProductoDto dto)
        {
            _domainService.ValidarNombre(dto.Nombre);
            _domainService.ValidarDescripcion(dto.Descripcion);
            await _domainService.ValidarCategoriaExisteAsync(dto.CategoriaId);

            var producto = new Producto
            {
                Id = id,
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                CategoriaId = dto.CategoriaId,
                Activo = dto.Activo
            };

            var updated = await _repository.UpdateAsync(producto);
            if (updated == null) return null;

            return new ProductoDto
            {
                Id = updated.Id,
                Nombre = updated.Nombre,
                Descripcion = updated.Descripcion,
                CategoriaId = updated.CategoriaId,
                Activo = updated.Activo
            };
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }
    }
}
