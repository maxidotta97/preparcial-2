using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Xml;

namespace preparcial_2
{
    internal class Program
    {
        //como usuario necesito ingresar los datos de lo que se va a reparar y el precio
        //como usuario quiero saber el porcentaje de compras con tarjetas
        //como usuario quiero saber estadisticas de los servicios dados
        static int opcionMenu = 0;
        static int totalRecaudado = 0;
        static int totalCamionetas = 0;
        static int mayorRecaudado = 0;
        static int pagoTarjeta = 0;
        static int serviciosRealizados = 0;
        static void Main(string[] args)
        {
            #region 
            bool salir = true;
            #endregion
            while (salir)
            {
                switch (MenuRetorno())
                {
                    
                    case 1:
                        SelecionarVeiculo();

                        totalRecaudado += MontoTotal();

                        PagoConTarjeta();

                        serviciosRealizados++;

                        break;

                    case 2:
                        Estadisticas();
                        break;

                    case 3:
                        Console.WriteLine("salir");
                        salir = false;
                        break;
                    default:
                        Console.WriteLine("");
                        break;
                }
            }
        }
        static int MenuRetorno()
        {
            Console.WriteLine("(1) Cargar servicios.\n(2) Ver estadisticas.\n(3) Salir");

            return Opcion();

        }
        static int Opcion()
        {
            Console.Write("ingrese la opcion: ");
            while (!int.TryParse(Console.ReadLine(), out opcionMenu) || opcionMenu < 0 || opcionMenu > 3)
            {
                Console.WriteLine("la opcion es invalida. por favor volver a ingresar");
            }
            
            Console.Clear();
            return opcionMenu;
        }
        static int MontoTotal()
        {
            int monto = 0;
            Console.Write("ingrese el monto: $");
            while (!int.TryParse(Console.ReadLine(), out monto) || monto < 0)
            {
                Console.WriteLine("el monto ingresado no es valido");
                Console.Write("ingrese el monto: $");
            }
            Console.WriteLine("monto registrado correctamente");
            Console.ReadKey();
            Console.Clear();
            if (monto > mayorRecaudado)
            {
                mayorRecaudado = monto;
            }
            return monto;

        }
        static void SelecionarVeiculo()
        {
            Console.WriteLine("1-Auto 2-Camioneta 3-Moto ");

            if (Opcion() == 2)
            {
                totalCamionetas++;
            }
            Console.WriteLine("se agrego un vehiculo correctamente");
            Console.ReadKey();
            Console.Clear();
        }
        static void PagoConTarjeta()
        {
            Console.WriteLine("El pago se realizo con tarjeta?");
            Console.WriteLine("(1) SI / (2) NO");
            if (Opcion() == 1)
            {
                pagoTarjeta++;
            }
            Console.WriteLine("la opcion fue cargada correctamente");
            Console.ReadKey();
            Console.Clear();
        }
        static double CalcularPorcentaje()
        {
            double porcentaje = 0;
            porcentaje = (double)pagoTarjeta * 100 / serviciosRealizados;
            return porcentaje;
        }
        static void Estadisticas()
        {
            Console.WriteLine("******************************");
            Console.WriteLine("******** ESTADISTICAS ********");
            Console.WriteLine("******************************");
            Console.WriteLine($"\nCantidad total de camionetas atendidas: {totalCamionetas}");
            Console.WriteLine($"Monto total recaudado: ${totalRecaudado}");
            Console.WriteLine($"El servicio de mayor costo registrado: ${mayorRecaudado}");
            Console.WriteLine($"Porcentaje de servicios pagados con tarjeta: %{CalcularPorcentaje()}");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
