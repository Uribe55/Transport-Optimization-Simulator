namespace ListaSimple
{
    class NodoLista
    {
        int numero;
        NodoLista siguienteDerecha;
        NodoLista siguienteAbajo;
        int asignado;
        public NodoLista()
        {
            numero = 0;
            siguienteDerecha = null;
            siguienteAbajo = null;
            asignado = 0;
        }
        public int Numero { get => numero; set => numero = value; }
        public int Asignado { get => asignado; set => asignado = value; }
        internal NodoLista SiguienteDerecha { get => siguienteDerecha; set => siguienteDerecha = value; }
        internal NodoLista SiguienteAbajo { get => siguienteAbajo; set => siguienteAbajo = value; }
    }
}

