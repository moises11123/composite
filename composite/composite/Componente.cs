using System.Collections.Generic;

namespace CompositeComputadora
{
    public abstract class Componente
    {
        protected string _nombre;

        public Componente(string nombre)
        {
            _nombre = nombre;
        }

        public string Nombre => _nombre;

        public abstract void AgregarHijo(Componente c);
        public abstract IList<Componente> ObtenerHijos();
        public abstract double ObtenerPrecio();
        public abstract void Mostrar(int nivel);
    }
}