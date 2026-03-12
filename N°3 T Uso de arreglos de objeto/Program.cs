using N_3_T_Uso_de_arreglos_de_objeto.Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace N_3_T_Uso_de_arreglos_de_objeto
{
    /// <summary>
    /// ASA
    /// 11/03/2026
    /// Este es el sistema donde te piden los datos del lugar, registrar el coche y su precio
    /// te da el precio cuando salgas
    ///
    internal class Program
    {
        static void Main(string[] args)
        {
            Lugarestacionamiento[,] lugares = new Lugarestacionamiento[3, 4];

            lugares[0, 0] = new Lugarestacionamiento(101, "Económico", 20, false);
            lugares[0, 1] = new Lugarestacionamiento(102, "Económico", 20, false);
            lugares[0, 2] = new Lugarestacionamiento(103, "Económico", 20, false);
            lugares[0, 3] = new Lugarestacionamiento(104, "Económico", 20, false);

            lugares[1, 0] = new Lugarestacionamiento(201, "Preferencial", 35, false);
            lugares[1, 1] = new Lugarestacionamiento(202, "Preferencial", 35, false);
            lugares[1, 2] = new Lugarestacionamiento(203, "Preferencial", 35, false);
            lugares[1, 3] = new Lugarestacionamiento(204, "Preferencial", 35, false);

            lugares[2, 0] = new Lugarestacionamiento(301, "VIP", 50, false);
            lugares[2, 1] = new Lugarestacionamiento(302, "VIP", 50, false);
            lugares[2, 2] = new Lugarestacionamiento(303, "VIP", 50, false);
            lugares[2, 3] = new Lugarestacionamiento(304, "VIP", 50, false);

            Vehiculoestacionado[] vehiculos = new Vehiculoestacionado[12];

            int contadorVehiculos = 0;
            int opcion;

            do
            {
                Console.WriteLine("Sistema de estacionamiento");
                Console.WriteLine("1. Ver disponibilidad");
                Console.WriteLine("2. Registrar entrada");
                Console.WriteLine("3. Registrar salida");
                Console.WriteLine("4. Ver vehículos estacionados");
                Console.WriteLine("5. Salir");

                Console.Write("Seleccione opción: ");
                opcion = Convert.ToInt32(Console.ReadLine());

                switch (opcion)
                {
                    case 1:

                        for (int i = 0; i < 3; i++)
                        {
                            for (int j = 0; j < 4; j++)
                            {
                                lugares[i, j].MostrarInfo();
                            }
                        }

                        break;


                    case 2:

                        Console.Write("Lugar: ");
                        int lugarElegido = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Placa: ");
                        string placa = Console.ReadLine();

                        Console.Write("Cliente: ");
                        string cliente = Console.ReadLine();

                        for (int i = 0; i < 3; i++)
                        {
                            for (int j = 0; j < 4; j++)
                            {
                                if (lugares[i, j].NumeroLugar == lugarElegido && !lugares[i, j].Ocupado)
                                {
                                    for (int k = 0; k < vehiculos.Length; k++)
                                    {
                                        if (vehiculos[k] == null)
                                        {
                                            vehiculos[k] = new Vehiculoestacionado(
                                                placa,
                                                cliente,
                                                lugarElegido,
                                                DateTime.Now
                                            );

                                            lugares[i, j].Ocupado = true;
                                            contadorVehiculos++;

                                            Console.WriteLine("Vehículo registrado.");
                                            break;
                                        }
                                    }
                                }
                            }
                        }

                        break;


                    case 3:

                        Console.Write("Placa para salida: ");
                        string placaSalida = Console.ReadLine();

                        for (int i = 0; i < vehiculos.Length; i++)
                        {
                            if (vehiculos[i] != null && vehiculos[i].Placa == placaSalida)
                            {
                                int lugar = vehiculos[i].LugarAsignado;
                                decimal tarifa = 0;

                                for (int p = 0; p < 3; p++)
                                {
                                    for (int q = 0; q < 4; q++)
                                    {
                                        if (lugares[p, q].NumeroLugar == lugar)
                                        {
                                            tarifa = lugares[p, q].PrecioPorHora;
                                            lugares[p, q].Ocupado = false;
                                        }
                                    }
                                }

                                decimal costo = vehiculos[i].CalcularCosto(tarifa);

                                Console.WriteLine("Costo a pagar: $" + costo);

                                vehiculos[i] = null;
                                contadorVehiculos--;

                                break;
                            }
                        }

                        break;


                    case 4:

                        for (int i = 0; i < vehiculos.Length; i++)
                        {
                            if (vehiculos[i] != null)
                            {
                                Console.WriteLine("Placa: " + vehiculos[i].Placa);
                                Console.WriteLine("Cliente: " + vehiculos[i].NombreCliente);
                                Console.WriteLine("Lugar: " + vehiculos[i].LugarAsignado);
                                Console.WriteLine("Tiempo: " + vehiculos[i].CalcularTiempo() + " horas");
                            }
                        }

                        break;

                }

            } while (opcion != 5);
        }
    }
}
