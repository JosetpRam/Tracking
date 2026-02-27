using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tracking.Model
{
    public class Producto
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }
    }
    //Este nos funciona para crear un producto de la lista, que es la que se encarga de manejar la lógica de negocio y la persistencia de los  datos
}
