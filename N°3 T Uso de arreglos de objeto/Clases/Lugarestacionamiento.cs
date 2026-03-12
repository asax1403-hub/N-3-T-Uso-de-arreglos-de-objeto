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
    /// Esta clase es el lugar de estacionamiento, con su número, tipo, precio por hora y estado de ocupación
    /// </summary>
    internal class Lugarestacionamiento
    {
        public int NumeroLugar;
        public string Tipo;
        public decimal PrecioPorHora;
        public bool Ocupado;

        public Lugarestacionamiento(int numero, string tipo, decimal precio, bool ocupado)
        {
            NumeroLugar = numero;
            Tipo = tipo;
            PrecioPorHora = precio;
            Ocupado = ocupado;
        }

        public void MostrarInfo()
        {
            Console.Write("Lugar: " + NumeroLugar);
            Console.Write(" Tipo: " + Tipo);
            Console.Write("  Precio: $" + PrecioPorHora);

            if (Ocupado)
                Console.WriteLine(" Estado: OCUPADO");
            else
                Console.WriteLine("  Estado: LIBRE");
        }
    }
}
