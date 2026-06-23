using System.Reflection.Emit;
using System.Text.Json;
using Herramientas;
string cuerpo = File.ReadAllText(@"C:\Users\martin\Desktop\Nueva carpeta (3)\tl1-tp11-repaso-2026-martinpaez640\productos1.json");
List<Datos>? l = JsonSerializer.Deserialize<List<Datos>>(cuerpo);
List<Filtrar> r = new List<Filtrar>();
foreach (Datos x in l)
{
    Filtrar p = new Filtrar();
    x.ValorTotalStock = x.Stock * x.Precio;
    if (x.Stock < 3)
    {
        x.NecesitaRepo = true;
    }
    else
    {
        x.NecesitaRepo = false;
    }
    p.NecesitaRepo = x.NecesitaRepo;
    p.Nombre = x.Nombre;
    p.ValorTotalStock = x.ValorTotalStock;
    r.Add(p);
}
var opciones = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNameCaseInsensitive = true
};
string archivo = JsonSerializer.Serialize(r, opciones);
File.WriteAllText("Reporte.json",archivo);