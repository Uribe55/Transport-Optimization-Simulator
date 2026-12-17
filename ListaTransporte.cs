using ListaSimple;
using MaterialSkin.Controls;
using Metodos_de_Transportes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

    namespace WindowsFormsApp1
    {
    class Lista
    {
        NodoLista cabeza;
        NodoLista[,] nodos, nodosOferta, nodosDemanda;

        int filasCost, columCost, filasTot, columTot, filasBal, columBal;
        int[] ofertasOriginales, demandasOriginales;

        public Lista()
        {
            filasCost = 3; columCost = 3; filasTot = 4; columTot = 4; filasBal = 5; columBal = 5;
            cabeza = null;
            nodos = null;
            ofertasOriginales = new int[filasCost];
            demandasOriginales = new int[columCost];
        }

        public void Inicializar()
        {
            nodos = new NodoLista[filasTot, columTot];
            nodosOferta = new NodoLista[filasTot, columBal];
            nodosDemanda = new NodoLista[filasBal, columTot];
            for (int i = 0; i < filasTot; i++)
            {
                for (int j = 0; j < columTot; j++)
                {
                    nodos[i, j] = new NodoLista();
                }
            }
            for (int i = 0; i < filasTot; i++)
            {
                for (int j = 0; j < columTot; j++)
                {
                    if (j < columTot - 1)
                        nodos[i, j].SiguienteDerecha = nodos[i, j + 1];
                    else
                        nodos[i, j].SiguienteDerecha = null;

                    if (i < filasTot - 1)
                        nodos[i, j].SiguienteAbajo = nodos[i + 1, j];
                    else
                        nodos[i, j].SiguienteAbajo = null;
                }
            }

            for (int i = 0; i < filasTot; i++)
            {
                for (int j = 0; j < columBal; j++)
                {
                    nodosOferta[i, j] = new NodoLista();
                }
            }
            for (int i = 0; i < filasTot; i++)
            {
                for (int j = 0; j < columBal; j++)
                {
                    if (j < columBal - 1)
                        nodosOferta[i, j].SiguienteDerecha = nodosOferta[i, j + 1];
                    else
                        nodosOferta[i, j].SiguienteDerecha = null;

                    if (i < filasTot - 1)
                        nodosOferta[i, j].SiguienteAbajo = nodosOferta[i + 1, j];
                    else
                        nodosOferta[i, j].SiguienteAbajo = null;
                }
            }

            for (int i = 0; i < filasBal; i++)
            {
                for (int j = 0; j < columTot; j++)
                {
                    nodosDemanda[i, j] = new NodoLista();
                }
            }
            for (int i = 0; i < filasBal; i++)
            {
                for (int j = 0; j < columTot; j++)
                {
                    if (j < columTot - 1)
                        nodosDemanda[i, j].SiguienteDerecha = nodosDemanda[i, j + 1];
                    else
                        nodosDemanda[i, j].SiguienteDerecha = null;

                    if (i < filasBal - 1)
                        nodosDemanda[i, j].SiguienteAbajo = nodosDemanda[i + 1, j];
                    else
                        nodosDemanda[i, j].SiguienteAbajo = null;
                }
            }
            cabeza = nodos[0, 0];
        }

        public void Insertar(int fila, int columna, int num)
        {
            if (fila < 0 || fila >= filasTot || columna < 0 || columna >= columTot)
            {
                MessageBox.Show("fuera de rango...");
                return;
            }
            nodos[fila, columna].Numero = num;
        }

        public void GuardarRestriccionesOriginales(NodoLista[,] matriz, int filas, int columnas)
        {
            if (ofertasOriginales == null || ofertasOriginales.Length < filas)
                ofertasOriginales = new int[filas];
            if (demandasOriginales == null || demandasOriginales.Length < columnas)
                demandasOriginales = new int[columnas];

            for (int i = 0; i < filas; i++)
                ofertasOriginales[i] = matriz[i, columnas].Numero;

            for (int j = 0; j < columnas; j++)
                demandasOriginales[j] = matriz[filas, j].Numero;
        }

        public void ReiniciarEstados(int filas, int columnas, int tipo)
        {
            NodoLista[,] matriz = (tipo == 2) ? nodosOferta :
                                       (tipo == 3) ? nodosDemanda : nodos;
            for (int i = 0; i < filas + 1; i++)
            {
                for (int j = 0; j < columnas + 1; j++)
                {
                    NodoLista nodo = matriz[i, j];
                    if (nodo != null)
                    {
                        nodo.Asignado = 0;
                    }
                }
            }
            for (int i = 0; i < filas; i++)
                matriz[i, columnas].Numero = ofertasOriginales[i];

            for (int j = 0; j < columnas; j++)
                matriz[filas, j].Numero = demandasOriginales[j];
        }
        public NodoLista getCabeza()
        {
            return cabeza;
        }
        public bool EstaBalanceado()
        {
            int ofertatotal = 0;
            int demandatotal = 0;
            for (int i = 0; i < filasCost; i++)
            {
                ofertatotal = ofertatotal + nodos[i, columCost].Numero;
            }
            for (int j = 0; j < columCost; j++)
            {
                demandatotal = demandatotal + nodos[filasCost, j].Numero;
            }
            if (ofertatotal == demandatotal)
            {
                return true;
            }
            return false;
        }

        public (int, int) DiferenciaBalanceo()
        {
            int diferencia; int tipo = 0;
            int ofertatotal = 0;
            int demandatotal = 0;
            for (int i = 0; i < filasCost; i++)
            {
                ofertatotal = ofertatotal + nodos[i, columCost].Numero;
            }
            for (int j = 0; j < columCost; j++)
            {
                demandatotal = demandatotal + nodos[filasCost, j].Numero;
            }
            if (ofertatotal > demandatotal)
            {
                diferencia = ofertatotal - demandatotal;
                tipo = 2;
            }
            else
            {
                diferencia = demandatotal - ofertatotal;
                tipo = 3;
            }
            return (diferencia, tipo);
        }
        public bool TodosAsignados(int filas, int columnas, int tipo)
        {
            NodoLista[,] matrizActual = (tipo == 2) ? nodosOferta :
                                        (tipo == 3) ? nodosDemanda : nodos;
            for (int i = 0; i < filas; i++)
            {
                NodoLista nodoOferta = matrizActual[i, columnas];
                if (nodoOferta != null && nodoOferta.Numero > 0)
                {
                    return false;
                }
            }
            // Verificar demandas
            for (int j = 0; j < columnas; j++) // Excluir la columna de ofertas
            {
                NodoLista nodoDemanda = matrizActual[filas, j];
                if (nodoDemanda != null && nodoDemanda.Numero > 0)
                {
                    return false;
                }
            }
            return true;
        }


        public void NavegarListaXij(MaterialListBox lista)
        {
            lista.Items.Clear();

            for (int i = 0; i < filasCost; i++)
            {
                string filaTexto = "";

                for (int j = 0; j < columCost; j++)
                {
                    if (nodos[i, j].Asignado > 0)
                    {
                        filaTexto += $"X{i + 1}{j + 1} = {nodos[i, j].Asignado}\t";
                    }
                }

                if (filaTexto != "")
                    lista.AddItem(filaTexto);
            }
        }
        public void NavegarListaXij_Ofertas(MaterialListBox lista, MaterialLabel Ficticio)
        {
            lista.Items.Clear();
            int OfertanteFicticio = 0, indice = 0;

            for (int i = 0; i < filasCost; i++)
            {
                string filaTexto = "";

                for (int j = 0; j < columBal - 1; j++) 
                {
                    if (nodosOferta[i, j].Asignado > 0)
                    {
                        filaTexto += $"X{i + 1}{j + 1} = {nodosOferta[i, j].Asignado}\t";
                    }
                    if (nodosOferta[i, columCost].Asignado != 0)
                    {
                        OfertanteFicticio = nodosOferta[i, columCost].Asignado;
                        indice = i;
                    }
                }

                if (filaTexto != "")
                    lista.AddItem(filaTexto);
                
            }
            Ficticio.Text = "La distribucion entre el ofertante " + (indice+1) + " y el demandante 4 " +
                " con "+ OfertanteFicticio + " paquetes es ficticia";
        }
        public void NavegarListaXij_Demanda(MaterialListBox lista, MaterialLabel ficticia)
        {
            lista.Items.Clear();
            int demandaficticia = 0, indice = 0; 
            int ofertaCol = columTot - 1; 

            for (int i = 0; i < filasBal - 1; i++) 
            {
                string filaTexto = "";

                for (int j = 0; j < ofertaCol; j++) 
                {
                    if (nodosDemanda[i, j].Asignado > 0)
                    {
                        filaTexto += $"X{i + 1}{j + 1} = {nodosDemanda[i, j].Asignado}\t";
                    }
                    if (nodosDemanda[ofertaCol, j ].Asignado != 0)
                    {
                        demandaficticia = nodosDemanda[ofertaCol, j].Asignado;
                        indice = j;
                    }
                }

                if (filaTexto != "")
                    lista.AddItem(filaTexto);
            }
            ficticia.Text = "La distribucion entre el ofertante 4 y el demandante " + "" +
                "" + (indice+1) + " con " + demandaficticia + " paquetes es ficticia";
        }
        public void NavegarListaOferta(MaterialListBox lista)
        {
            lista.Items.Clear();

            for (int i = 0; i < filasTot; i++)
            {
                string fila = "";
                for (int j = 0; j < columBal; j++)
                {
                    fila += nodosOferta[i, j].Numero + "\t";
                }
                lista.AddItem(fila);
            }
        }
        public void NavegarListaDemanda(MaterialListBox lista)
        {
            lista.Items.Clear();

            for (int i = 0; i < filasBal; i++)
            {
                string fila = "";
                for (int j = 0; j < columTot; j++)
                {
                    fila += nodosDemanda[i, j].Numero + "\t";
                }
                lista.AddItem(fila);
            }
        }

        public void ConstruirDesbalanceoOfertas(int diferencia)
        {
            for (int i = 0; i < filasTot; i++)
            {
                for (int j = 0; j < columBal; j++)
                {
                    nodosOferta[i, j].Numero = 0;
                    nodosOferta[i, j].Asignado = 0;
                }
            }
            for (int i = 0; i < filasCost; i++)
            {
                for (int j = 0; j < columCost; j++)
                {
                    nodosOferta[i, j].Numero = nodos[i, j].Numero;
                }
            }
            int ofertaCol = columBal - 1, demandaFila = filasTot - 1;
            for (int i = 0; i < filasCost; i++)
            {
                nodosOferta[i, ofertaCol].Numero = nodos[i, columCost].Numero; // Ofertas
            }
            for (int j = 0; j < columCost; j++)
            {
                nodosOferta[demandaFila, j].Numero = nodos[filasCost, j].Numero; // Demandas
            }
            nodosOferta[filasCost, columCost].Numero = diferencia;
        }
        public void ConstruirDesbalanceoDemanda(int diferencia)
        {
            for (int i = 0; i < filasBal; i++)
            {
                for (int j = 0; j < columTot; j++)
                {
                    nodosDemanda[i, j].Numero = 0;
                    nodosDemanda[i, j].Asignado = 0;
                }
            }
            for (int i = 0; i < filasCost; i++)
            {
                for (int j = 0; j < columCost; j++)
                {
                    nodosDemanda[i, j].Numero = nodos[i, j].Numero;
                }
            }
            int ofertaCol = columTot - 1;
            int demandaFila = filasBal - 1;
            for (int i = 0; i < filasCost; i++)
            {
                nodosDemanda[i, ofertaCol].Numero = nodos[i, columCost].Numero; // Ofertas
            }
            for (int j = 0; j < columCost; j++)
            {
                nodosDemanda[demandaFila, j].Numero = nodos[filasCost, j].Numero; // Demandas
            }
            nodosDemanda[filasCost, columCost].Numero = diferencia;
        }
        private void CalcularPenalizaciones(int[] penFila, int[] penColumna, int filas, int columnas, NodoLista[,] matriz)
        {

            for (int i = 0; i < penFila.Length; i++) penFila[i] = 0;
            for (int j = 0; j < penColumna.Length; j++) penColumna[j] = 0;
            for (int i = 0; i < filas; i++)
            {
                if (matriz[i, columnas].Numero == 0) // Si oferta es 0, fila eliminada
                {
                    penFila[i] = -1;
                    continue;
                }
                int min1 = int.MaxValue, min2 = int.MaxValue;
                for (int j = 0; j < columnas; j++)
                {
                    if (matriz[filas, j].Numero == 0) continue; // Si demanda es 0, columna eliminada

                    int costo = matriz[i, j].Numero;
                    if (costo < min1)
                    {
                        min2 = min1;
                        min1 = costo;
                    }
                    else if (costo < min2)
                    {
                        min2 = costo;
                    }
                }
                if (min2 == int.MaxValue)
                    penFila[i] = 0; // Solo había un costo válido
                else if (min1 == int.MaxValue)
                    penFila[i] = 0; // No había costos válidos
                else
                    penFila[i] = min2 - min1;
            }
            for (int j = 0; j < columnas; j++)
            {
                if (matriz[filas, j].Numero == 0) // Si demanda es 0, columna eliminada
                {
                    penColumna[j] = -1;
                    continue;
                }

                int min1 = int.MaxValue, min2 = int.MaxValue;
                for (int i = 0; i < filas; i++)
                {
                    if (matriz[i, columnas].Numero == 0) continue; // Si oferta es 0, fila eliminada

                    int costo = matriz[i, j].Numero;
                    if (costo < min1)
                    {
                        min2 = min1;
                        min1 = costo;
                    }
                    else if (costo < min2)
                    {
                        min2 = costo;
                    }
                }

                if (min2 == int.MaxValue)
                    penColumna[j] = 0;
                else if (min1 == int.MaxValue)
                    penColumna[j] = 0;
                else
                    penColumna[j] = min2 - min1;
            }
        }
        public int MetodoVogel(int filas, int columnas, int tipo)
        {
            NodoLista[,] matrizActual = (tipo == 2) ? nodosOferta :
                                       (tipo == 3) ? nodosDemanda : nodos;

            int filasBalance, columnasBalance, filaoferta, coldemanda;

            if (tipo == 1)  
            {
                filasBalance = filasCost;   
                columnasBalance = columCost; 
                filaoferta = filasCost;     
                coldemanda = columCost;
            }
            else if (tipo == 2) 
            {
                filasBalance = filasTot - 1;  
                columnasBalance = columBal - 1;
                filaoferta = filasTot - 1;
                coldemanda = columBal - 1;
            }
            else 
            {
                filasBalance = filasBal - 1; 
                columnasBalance = columTot - 1; 
                filaoferta = filasBal - 1;     
                coldemanda = columTot - 1;
            }


            GuardarRestriccionesOriginales(matrizActual, filasBalance, columnasBalance);
            ReiniciarEstados(filasBalance, columnasBalance, tipo);
            int zFinal = 0;
            int maxIter = 1000;
            int iter = 0;

            while (!TodosAsignados(filasBalance, columnasBalance, tipo))
            {
                iter++;
                if (iter > maxIter)
                    throw new Exception("Se alcanzó el límite de iteraciones. Revisa los datos.");


                int[] penFila = new int[filasBalance];
                int[] penColumna = new int[columnasBalance];

                CalcularPenalizaciones(penFila, penColumna, filasBalance, columnasBalance, matrizActual);

                int maxPenalizacion = -1;
                int maxI = -1, maxJ = -1;
                bool esFila = false;
                for (int ii = 0; ii < filasBalance; ii++)
                {
                    if (penFila[ii] > maxPenalizacion && penFila[ii] >= 0)
                    {
                        maxPenalizacion = penFila[ii];
                        maxI = ii;
                        maxJ = -1;
                        esFila = true;
                    }
                }
                for (int jj = 0; jj < columnasBalance; jj++)
                {
                    if (penColumna[jj] > maxPenalizacion && penColumna[jj] >= 0)
                    {
                        maxPenalizacion = penColumna[jj];
                        maxI = -1;
                        maxJ = jj;
                        esFila = false;
                    }
                }

                int iAsignar = -1, jAsignar = -1;
                int minCostoLocal = int.MaxValue;

                if (maxPenalizacion <= 0)
                {
                    for (int i = 0; i < filasBalance; i++)
                    {
                        if (matrizActual[i, coldemanda].Numero == 0) continue;
                        for (int j = 0; j < columnasBalance; j++)
                        {
                            if (matrizActual[filaoferta, j].Numero == 0) continue;
                            int costo = matrizActual[i,j].Numero;
                            if (costo < minCostoLocal)
                            {
                                minCostoLocal = costo;
                                iAsignar = i;
                                jAsignar = j;
                            }
                        }
                    }
                }
                else if (esFila)
                { 
                    for (int j = 0; j < columnasBalance; j++)
                    {
                        if (matrizActual[filaoferta, j].Numero == 0) continue;
                        int costo = matrizActual[maxI, j].Numero;
                        if (costo < minCostoLocal)
                        {
                            minCostoLocal = costo;
                            iAsignar = maxI;
                            jAsignar = j;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < filasBalance; i++)
                    {
                        if (matrizActual[i, coldemanda].Numero == 0) continue;
                        int costo = matrizActual[i, maxJ].Numero;
                        if (costo < minCostoLocal)
                        {
                            minCostoLocal = costo;
                            iAsignar = i;
                            jAsignar = maxJ;
                        }
                    }
                }

                if (iAsignar == -1 || jAsignar == -1)
                    throw new Exception("No se encontró una celda válida.");

                NodoLista nodoCosto = matrizActual[iAsignar, jAsignar];
                NodoLista nodoOferta = matrizActual[iAsignar, coldemanda];
                NodoLista nodoDemanda = matrizActual[filaoferta, jAsignar];
               
                int asignacion = Math.Min(nodoOferta.Numero, nodoDemanda.Numero);

                nodoCosto.Asignado = asignacion;
                zFinal = zFinal + asignacion * nodoCosto.Numero;

                nodoOferta.Numero = nodoOferta.Numero - asignacion;
                nodoDemanda.Numero = nodoDemanda.Numero - asignacion;
            }

            return zFinal;
        }
        public int MetodoEsquinaNoroeste(int filas, int columnas)
        {
            GuardarRestriccionesOriginales(nodos, filas, columnas);
            ReiniciarEstados(filas, columnas, 1);
            int z = 0;
            int i = 0;
            int j = 0;
            while (i < filas && j < columnas)
            {
                NodoLista nodoCosto = nodos[i, j];
                NodoLista nodoOferta = nodos[i, columnas];
                NodoLista nodoDemanda = nodos[filas, j];
                int oferta = nodoOferta.Numero;
                int demanda = nodoDemanda.Numero;
                if (oferta == 0)
                {
                    i++;
                    continue;
                }
                if (demanda == 0)
                {
                    j++;
                    continue;
                }
                int asignacion = Math.Min(oferta, demanda);

                nodoCosto.Asignado = asignacion;
                z = z + asignacion * nodoCosto.Numero;

                nodoOferta.Numero = nodoOferta.Numero - asignacion;
                nodoDemanda.Numero = nodoDemanda.Numero - asignacion;
                if (nodoOferta.Numero == nodoDemanda.Numero) i++;
                else
                {
                    if (nodoOferta.Numero == 0) i++;
                    if (nodoDemanda.Numero == 0) j++;
                }
            }

            return z;
        }
        public int MetodoEsquinaNoroeste_Ofertas(int filas, int columnas)
        {
            GuardarRestriccionesOriginales(nodosOferta, filas, columnas);
            ReiniciarEstados(filas, columnas, 2);
            int z = 0;
            int i = 0, j = 0;
            int totalColumnas = columBal; // +1 para la columna ficticia
            int ofertaCol = totalColumnas - 1; // índice de la columna de ofertas en nodosOferta
            int demandaFila = filasTot - 1;

            while (i < filas && j < ofertaCol)
            {
                NodoLista nodoCosto = nodosOferta[i, j];
                NodoLista nodoOferta = nodosOferta[i, ofertaCol]; // Última columna (ofertas)
                NodoLista nodoDemanda = nodosOferta[demandaFila, j]; // Última fila (demandas)

                int oferta = nodoOferta.Numero;
                int demanda = nodoDemanda.Numero;

                if (oferta == 0) { i++; continue; }
                if (demanda == 0) { j++; continue; }

                int asignacion = Math.Min(oferta, demanda);

                nodoCosto.Asignado = asignacion;
                z = z + asignacion * nodoCosto.Numero;

                nodoOferta.Numero = nodoOferta.Numero - asignacion;
                nodoDemanda.Numero = nodoDemanda.Numero - asignacion;
                if (nodoOferta.Numero == nodoDemanda.Numero) i++;
                else
                {
                    if (nodoOferta.Numero == 0) i++;
                    if (nodoDemanda.Numero == 0) j++;
                }
            }

            return z;
        }
        public int MetodoEsquinaNoroeste_Demanda(int filas, int columnas)
        {
            GuardarRestriccionesOriginales(nodosDemanda, filas, columnas);
            ReiniciarEstados(filas, columnas, 3);
            int z = 0;
            int i = 0, j = 0;
            int totalFilas = filasBal;           // filas en nodosDemanda
            int ofertaCol = columTot - 1;   // última columna en nodosDemanda (ofertas)
            int demandaFila = totalFilas - 1;

            while (i < demandaFila && j < columnas)
            {
                NodoLista nodoCosto = nodosDemanda[i, j];
                NodoLista nodoOferta = nodosDemanda[i, ofertaCol]; // Última columna (ofertas)
                NodoLista nodoDemanda = nodosDemanda[demandaFila, j]; // Última fila (demandas)

                int oferta = nodoOferta.Numero;
                int demanda = nodoDemanda.Numero;

                if (oferta == 0) { i++; continue; }
                if (demanda == 0) { j++; continue; }

                int asignacion = Math.Min(oferta, demanda);

                nodoCosto.Asignado = asignacion;
                z = z + asignacion * nodoCosto.Numero;

                nodoOferta.Numero = nodoOferta.Numero - asignacion;
                nodoDemanda.Numero = nodoDemanda.Numero - asignacion;
                if (nodoDemanda.Numero == nodoOferta.Numero) i++;
                else
                {
                    if (nodoOferta.Numero == 0) i++;
                    if (nodoDemanda.Numero == 0) j++;
                }
            }

            return z;
        }
        public void NavegarListaDemanda(DataGridView dgv, int numColum)
        {
            dgv.Rows.Clear();
            for (int i = 0; i < filasBal; i++)
            {
                object[] valores = new object[numColum];
                for (int j = 0; j < columTot && j < numColum; j++)
                {
                    valores[j] = nodosDemanda[i, j].Numero;
                }
                dgv.Rows.Add(valores);
            }
        }
        public void NavegarListaXijBalanceada(ListBox lista, int tipo)
        {
            lista.Items.Clear();

            if (tipo == 2) // Más ofertas
            {
                for (int i = 0; i < filasCost; i++)
                {
                    string filatexto = "";
                    for (int j = 0; j < columBal - 1; j++) // Excluir columna de ofertas
                    {
                        if (nodosOferta[i, j].Asignado != 0)
                        {
                            filatexto = filatexto + "X" + (i + 1) + (j + 1) + "=" + nodosOferta[i, j].Asignado.ToString() + "\t";
                        }
                    }
                    lista.Items.Add(filatexto);
                }
            }
            else if (tipo == 3) // Más demandas
            {
                for (int i = 0; i < filasBal - 1; i++) // Excluir fila de demandas
                {
                    string filatexto = "";
                    for (int j = 0; j < columCost; j++)
                    {
                        if (nodosDemanda[i, j].Asignado != 0)
                        {
                            filatexto = filatexto + "X" + (i + 1) + (j + 1) + "=" + nodosDemanda[i, j].Asignado.ToString() + "\t";
                        }
                    }
                    lista.Items.Add(filatexto);
                }
            }
        }
        public void InsertarOfertasDemandas(Cola colaOferta, Cola colaDemanda)
        {
            // OFERTAS → columna 3
            NodoRungeKutta oferta = colaOferta?.Dev_FrenteRungeKutta();
            for (int fila = 0; fila < 3; fila++)
            {
                if (oferta != null)
                {
                    nodos[fila, 3].Numero = oferta.Num;
                    oferta = oferta.Direccion;
                }
            }

            // DEMANDAS → fila 3
            NodoRungeKutta demanda = colaDemanda?.Dev_FrenteRungeKutta();
            for (int col = 0; col < 3; col++)
            {
                if (demanda != null)
                {
                    nodos[3, col].Numero = demanda.Num;
                    demanda = demanda.Direccion;
                }
            }
        }

        public bool MatrizValida(int filas, int columnas)
        {
            // Revisar ofertas
            for (int i = 0; i < filas; i++)
            {
                if (nodos[i, columnas].Numero <= 0)
                    return false;
            }

            // Revisar demandas
            for (int j = 0; j < columnas; j++)
            {
                if (nodos[filas, j].Numero <= 0)
                    return false;
            }

            return true;
        }
        public string MostrarMatrizNodos()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("=== MATRIZ nodos[,] ===");

            for (int i = 0; i < 4; i++) // 0..3 porque tienes 3x3 + fila/col oferta-demanda
            {
                for (int j = 0; j < 4; j++)
                {
                    sb.Append($"{nodos[i, j].Numero}\t");
                }
                sb.AppendLine();
            }

            return sb.ToString();
        }

    }
}
