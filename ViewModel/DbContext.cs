using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tracking.Model;

namespace Tracking.ViewModel
{
    public class DbContext : IDisponible
    {
        public DbSet<Producto> Productos { get; set; }

        public DbContext(DbSet<Producto> productos)
        {
            Productos = productos;
        }

        public DbContext()
        {
        }
        //En este casoel DbContext es una clase que simula el comportamiento de un contexto de base de datos en memoria y se utiliza para manejar los productos y cualquier otro tipo de datos que se quiera gestionar en el proyecto
    }
}
