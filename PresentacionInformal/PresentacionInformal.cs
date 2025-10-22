using System.Text.Json;

namespace PresentacionInformal;

public class PresentacionInformal : IPresentacion
{
    public void Presentar(string json)
    {
        Empleado empleado = JsonSerializer.Deserialize<Empleado>(json)!;

        
        Console.WriteLine($@"
        <div class='presentacion'>
          <p>Hola, soy <strong>{empleado.Nombre}</strong>, el sobreviviente del sector <em>{empleado.Puesto}</em>, 
          y mi talento oculto es fingir que entiendo los requerimientos del cliente.</p>
        </div>
        ");
    }
}
