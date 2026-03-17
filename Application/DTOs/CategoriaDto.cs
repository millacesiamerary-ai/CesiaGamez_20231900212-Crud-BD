namespace CesiaGamez_20231900212.Application.DTOs
{
    public class CategoriaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }

    public class CreateCategoriaDto
    {
        public string Nombre { get; set; } = string.Empty;
    }
}
