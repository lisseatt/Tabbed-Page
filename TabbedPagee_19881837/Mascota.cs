using System;
using System.Collections.Generic;
using System.Text;

namespace TabbedPagee_19881837
{
    public class Mascota
    {
        public string Nombre { get; set; } = default!;
        public string Tipo { get; set; } = default!;
        public string ImagenUrl { get; set; } = default!;
    }
    public static class MascotaData
    {
        public static List<Mascota> ListaMascotas { get; set; } = new List<Mascota>
        {
            new Mascota { Nombre = "Firulais", Tipo = "Perro Juguetón", ImagenUrl = "dotnet_bot.png" },
            new Mascota { Nombre = "Michi", Tipo = "Gato Dormilón", ImagenUrl = "dotnet_bot.png" },
            new Mascota { Nombre = "Paco", Tipo = "Loro Hablador", ImagenUrl = "dotnet_bot.png" }
        };
    }
}
