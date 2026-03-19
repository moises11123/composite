using System;
using System.Collections.Generic;

namespace CompositeComputadora
{
    public class Paquete : Componente
    {
        private List<Componente> _hijos = new List<Componente>();

        public Paquete(string nombre) : base(nombre) { }

        public override void AgregarHijo(Componente c)
        {
            _hijos.Add(c);
        }

        public override IList<Componente> ObtenerHijos()
        {
            return _hijos;
        }

        public override double ObtenerPrecio()
        {
            double total = 0;

            foreach (var item in _hijos)
            {
                total += item.ObtenerPrecio();
            }

            return total;
        }

        public override void Mostrar(int nivel)
        {
            Console.WriteLine(new string('-', nivel) + " " + Nombre);

            foreach (var item in _hijos)
            {
                item.Mostrar(nivel + 2);
            }
        }
    }
}