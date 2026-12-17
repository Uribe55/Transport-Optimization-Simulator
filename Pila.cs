using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public class Pila
    {
        NodoPila cima, nuevo;

        public Pila()
        {
            cima = null;
            nuevo = null;
        }

        public void CrearNodo(int numero)
        {
            nuevo = new NodoPila();
            nuevo.Numero = numero;
            nuevo.Direccion = null;
        }

        public void Apilar(int numero)
        {
            CrearNodo(numero);
            nuevo.Direccion = cima;
            cima = nuevo;
        }

        public NodoPila Desapilar()
        {
            if (PilaVacia())
                return null;

            NodoPila aux = cima;
            cima = cima.Direccion;
            aux.Direccion = null;
            return aux;
        }

        public NodoPila DevolverCima()
        {
            return cima;
        }

        public bool PilaVacia()
        {
            return cima == null;
        }
    }
}
