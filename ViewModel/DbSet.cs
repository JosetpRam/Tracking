namespace Tracking.ViewModel
{
    public class DbSet<T>
    {
        private List<T> _data;
        public DbSet()
        {
            _data = new List<T>();
        }
        public void Add(T item)
        {
            _data.Add(item);
        }
        public List<T> ToList()
        {
            return _data;
        }
    }

    //aqui se define la clase DbSet<T> que es una clase que simula el comportamiento de un conjunto de datos en memoria y esta clase se utiliza en el DbContext para manejar los productos y cualquier otro tipo de datos que se quiera gestionar el proyecto
}
