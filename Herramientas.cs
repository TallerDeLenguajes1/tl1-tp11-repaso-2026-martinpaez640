namespace Herramientas
{
    class Datos
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public float Precio { get; set; }
        public int Stock { get; set; }
        public string? Categoria { get; set; }
        public bool NecesitaRepo { get; set; }
        public float ValorTotalStock { get; set; }
    }
    class Filtrar
    {
        public string? Nombre { get; set; }
        public float ValorTotalStock { get; set; }
        public bool NecesitaRepo { get; set; }

    }
}