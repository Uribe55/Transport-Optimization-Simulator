using Metodos_de_Transportes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    class Runge_Kutta
    {
        Cola resultadosOferta;
        Cola resultadosDemanda;

        public Runge_Kutta()
        {
            resultadosOferta = new Cola();
            resultadosDemanda = new Cola();
        }
        private double Funcion1(double t, double Ot, double alpha, double beta)
        {
            return -alpha * Ot + beta * t;
        }
        private double Funcion2(double t, double Dt, double gamma, double delta)
        {
            return gamma * t - delta * Dt;
        }

        public (Cola, Cola) RK4(double a, double b, double y0D, double y0O, int N, double alpha,
            double beta, double gamma, double delta)
        {
            double h = (b - a) / N;
            double t = a;
            double wD = y0D;
            double wO = y0O;
            Cola resultadosOferta = new Cola();
            Cola resultadosDemanda = new Cola();

            for (int i = 1; i <= N; i++)
            {
                t = a + (i - 1) * h;

                double k1O = h * Funcion1(t, wO, alpha, beta);
                double k2O = h * Funcion1(t + h / 2, wO + k1O / 2, alpha, beta);
                double k3O = h * Funcion1(t + h / 2, wO + k2O / 2, alpha, beta);
                double k4O = h * Funcion1(t + h, wO + k3O, alpha, beta);
                wO = wO + (k1O + 2 * k2O + 2 * k3O + k4O) / 6.0;
                resultadosOferta.EncolarRungeKutta((int)Math.Round(wO));

                double k1D = h * Funcion2(t, wD, gamma, delta);
                double k2D = h * Funcion2(t + h / 2, wD + k1D / 2, gamma, delta);
                double k3D = h * Funcion2(t + h / 2, wD + k2D / 2, gamma, delta);
                double k4D = h * Funcion2(t + h, wD + k3D, gamma, delta);
                wD = wD + (k1D + 2 * k2D + 2 * k3D + k4D) / 6.0;
                resultadosDemanda.EncolarRungeKutta((int)Math.Round(wD));
            }
            return (resultadosOferta, resultadosDemanda);
        }

    }
}
