namespace CesiaGamez_20231900212.Domain.Entities
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public int CategoriaId { get; set; }
        public bool Activo { get; set; } = true;
        public Categoria? Categoria { get; set; }
    }
}
