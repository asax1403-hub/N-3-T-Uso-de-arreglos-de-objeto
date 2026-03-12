using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N_3_T_Uso_de_arreglos_de_objeto.Clases
{
    /// <summary>
    /// ASA
    /// 11/03/2026
    /// Esta clase representa un vehículo estacionado en el sistema y calcula el tiempo de estacionamiento y el costo
    /// </summary>
    internal class Vehiculoestacionado
    {
        public string Placa;
        public string NombreCliente;
        public int LugarAsignado;
        public DateTime HoraEntrada;

        public Vehiculoestacionado(string placa, string nombreCliente, int lugarAsignado, DateTime horaEntrada)
        {
            Placa = placa;
            NombreCliente = nombreCliente;
            LugarAsignado = lugarAsignado;
            HoraEntrada = horaEntrada;
        }

        public double CalcularTiempo()
        {
            TimeSpan tiempo = DateTime.Now - HoraEntrada;
            return tiempo.TotalHours;
        }

        public decimal CalcularCosto(decimal tarifaPorHora)
        {
            double horas = CalcularTiempo();
            int horasCobrar = (int)Math.Ceiling(horas);

            decimal costo = horasCobrar * tarifaPorHora;
            return costo;
        }
    }
}
