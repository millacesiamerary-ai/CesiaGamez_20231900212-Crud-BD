# CesiaGamez_20231900212

**Autor:** Cesia Gamez  
**Número de Cuenta:** 20231900212  
**Tecnología:** ASP.NET Core 8 Web API + SQL Server + Entity Framework Core

---

## Estructura del Proyecto

```
CesiaGamez_20231900212/
├── Domain/
│   ├── Entities/
│   │   ├── Categoria.cs
│   │   └── Producto.cs
│   └── Interfaces/
│       ├── ICategoriaRepository.cs
│       └── IProductoRepository.cs
├── Infrastructure/
│   ├── Data/
│   │   └── AppDbContext.cs
│   └── Repositories/
│       ├── CategoriaRepository.cs
│       └── ProductoRepository.cs
├── Application/
│   ├── DTOs/
│   │   ├── CategoriaDto.cs
│   │   └── ProductoDto.cs
│   └── Services/
│       ├── CategoriaAppService.cs      ← Application Service
│       ├── ProductoAppService.cs       ← Application Service
│       ├── CategoriaDomainService.cs   ← Domain Service (validaciones)
│       └── ProductoDomainService.cs    ← Domain Service (validaciones)
├── API/
│   └── Controllers/
│       ├── CategoriasController.cs
│       └── ProductosController.cs
├── Program.cs
├── appsettings.json
└── database_script.sql
```

## Endpoints

### Categorías
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | /api/categorias | Obtener todas las categorías |
| POST   | /api/categorias | Crear nueva categoría |

### Productos
| Método | Ruta | Descripción |
|--------|------|-------------|
| GET    | /api/productos | Obtener todos los productos |
| GET    | /api/productos/{id} | Obtener producto por ID |
| POST   | /api/productos | Crear nuevo producto |
| PUT    | /api/productos/{id} | Actualizar producto |
| DELETE | /api/productos/{id} | Eliminar producto |

## Cómo ejecutar

1. Ejecutar `database_script.sql` en SQL Server Management Studio
2. Verificar la cadena de conexión en `appsettings.json`
3. Restaurar paquetes NuGet: `dotnet restore`
4. Ejecutar: `dotnet run`
5. Abrir Swagger en: `https://localhost:{puerto}/swagger`
