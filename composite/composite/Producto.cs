using System;
using System.Collections.Generic;

namespace CompositeComputadora
{
    public class Producto : Componente
    {
        private double _precio;
        private string _tipo;

        public Producto(string nombre, double precio, string tipo) : base(nombre)
        {
            _precio = precio;
            _tipo = tipo;
        }

        public override void AgregarHijo(Componente c) { }

        public override IList<Componente> ObtenerHijos() { return null; }

        public override double ObtenerPrecio() { return _precio; }

        public override void Mostrar(int nivel)
        {
            Console.WriteLine(new string('-', nivel) +
                $" {Nombre} | Tipo: {_tipo} | Precio: ${_precio}");
        }
    }
}