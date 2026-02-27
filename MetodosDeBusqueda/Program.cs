using System.Data;

namespace MetodosDeBusqueda
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                Console.Write("Ingrese el tamaño que se desea para la lista: ");
                int n = int.Parse(Console.ReadLine());

                int[] numeros = new int[n];

                for (int i = 0; i < n; i++)
                {
                    Console.Write("Ingrese el valor en la posición " + i + ": ");
                    numeros[i] = int.Parse(Console.ReadLine());
                }
                Console.Write("Ingrese el número a buscar: ");
                int numero = int.Parse(Console.ReadLine());

                int resultadoSec = BusquedaSecuencial(numeros, numero);

                if (resultadoSec != -1)
                    Console.WriteLine(" Busqueda Secuencial: Se ha encontrado en posición " + resultadoSec);
                else
                    Console.WriteLine("Busqueda Secuencial: No se ha encontrado");

                Array.Sort(numeros);

                int resultadoBin = BusquedaBinaria(numeros, numero);

                if (resultadoBin != -1)
                    Console.WriteLine(" Busqueda Binaria: Se ha encontrado en posición " + resultadoBin);
                else
                    Console.WriteLine("Busqueda Binaria Binaria: No se ha encontrado");
            }
            static int BusquedaSecuencial(int[] arreglo, int Buscarval)
            {
                for (int i = 0; i < arreglo.Length; i++)
                {
                    if (arreglo[i] == Buscarval)
                    {
                        return i;
                    }
                }
                return -1;
            }


            static int BusquedaBinaria(int[] arreglo, int Buscarval)
            {
                int izq = 0;
                int der = arreglo.Length - 1;

                while (izq <= der)
                {
                    int med = (izq + der) / 2;

                    if (arreglo[med] == Buscarval)
                    {
                        return med;
                    }
                    else if (arreglo[med] < Buscarval)
                    {
                        izq = med + 1;
                    }
                    else
                    {
                        der = med - 1;
                    }
                }

                return -1;
            }
        }
    }
}