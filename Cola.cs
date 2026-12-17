using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using WindowsFormsApp1;

namespace Metodos_de_Transportes
{
     public class Cola
    {
        NodoCliente nuevoC, frenteC, finalC;
        NodoRungeKutta nuevoR, frenteR, finalR;
        public Cola()
        {
            nuevoC = null; nuevoR = null; 
            frenteC = null; frenteR = null;
            finalC = null; finalR = null;
        }
        #region "Cola Cliente"
        public void CrearNodoCliente(int cod, string nom, string apat, string amat, int peso, int cant,
            DateTime fecha, int origen, int dest)
        {
            nuevoC = new NodoCliente();
            nuevoC.CodigoCliente = cod;
            nuevoC.Nombre = nom; 
            nuevoC.ApellidoPat = apat;
            nuevoC.ApellidoMat = amat;
            nuevoC.PesoEncom = peso;
            nuevoC.CantEncom = cant;
            nuevoC.FechaEnvio = fecha;
            nuevoC.Origen = origen;
            nuevoC.Destino = dest;
            nuevoC.Direccion = null;
        }
        public void EncolarCliente(int cod,string nom, string apat, string amat, int peso, int cant,
            DateTime fecha, int origen, int dest)
        {
            CrearNodoCliente(cod, nom, apat, amat, peso, cant,
            fecha, origen, dest);
            if (frenteC == null)
            {
                frenteC = nuevoC;
                finalC = nuevoC;
            }
            else
            {
                finalC.Direccion = nuevoC;
                finalC = nuevoC;
            }
        }
        public NodoCliente DesencolarCliente()
        {
            NodoCliente aux = frenteC;
            frenteC = frenteC.Direccion;
            aux.Direccion = null;
            return aux;
        }
        public NodoCliente Dev_FrenteCliente(){ return frenteC; }
        public NodoCliente Dev_FinalCliente() { return finalC; }
        public bool Cola_VaciaCliente()
        {
            if (frenteC == null)
            {
                return true;
            }
            else return false;
        }
        #endregion
        #region "Cola Rungekutta"
        public void CrearNodoRungeKutta(int num)
        {
            nuevoR = new NodoRungeKutta();
            nuevoR.Num = num;
            nuevoR.Direccion = null;
        }
        public void EncolarRungeKutta(int num)
        {
            CrearNodoRungeKutta(num);
            if (frenteR == null)
            {
                frenteR = nuevoR;
                finalR = nuevoR;
            }
            else
            {
                finalR.Direccion = nuevoR;
                finalR = nuevoR;
            }
        }
        public NodoRungeKutta DesencolarRungeKutta()
        {
            NodoRungeKutta aux = frenteR;
            frenteR = frenteR.Direccion;
            aux.Direccion = null;
            return aux;
        }
        public NodoRungeKutta Dev_FrenteRungeKutta() { return frenteR; }
        public NodoRungeKutta Dev_FinalRungeKutta() { return finalR;}
        public bool Cola_VaciaRungeKutta()
        {
            if (frenteR == null)
            {
                return true;
            }
            else return false;
        }
        public void ModificarPosicion(int pos, int nuevoValor)
        {
            NodoRungeKutta aux = frenteR;
            int i = 0;
            while (aux != null)
            {
                if (i == pos)
                {
                    aux.Num = nuevoValor;
                    return;
                }
                aux = aux.Direccion;
                i++;
            }
        }
        public Cola Clonar()
        {
            Cola nueva = new Cola();
            NodoRungeKutta aux = this.Dev_FrenteRungeKutta();

            while (aux != null)
            {
                nueva.EncolarRungeKutta(aux.Num);
                aux = aux.Direccion;
            }

            return nueva;
        }
        #endregion
    }
}
