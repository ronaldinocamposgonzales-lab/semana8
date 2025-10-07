using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {

        static void Main(string[] args)
        {
            int opcion;
            do
            { 
                Console.Clear();
                Console.WriteLine("1.sumar");
                Console.WriteLine("2.restar");
                Console.WriteLine("3.multiplicar");
                Console.WriteLine("4.dividir");
                Console.WriteLine("0.salir");
                opcion = int.Parse(Console.ReadLine());
                if (opcion==1)
                {
                    sumar();
                }
                else if (opcion==2)
                {
                    Console.WriteLine("ingrese n° 1");
                    int n1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingresen° 2");
                    int n2 = int.Parse(Console.ReadLine());
                    restar(n1,n2);
                }
                else if (opcion== 3)
                {
                    Console.WriteLine("ingrese n° 1");
                    int n1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingresen° 2");
                    int n2 = int.Parse(Console.ReadLine());
                    float r = multiplicacion(n1, n2);// r = 20
                    Console.WriteLine("la multiplicacion es: " + r);
                }
                else if (opcion==4)
                {
                    Console.WriteLine("ingrese n° 1");
                    int n1 = int.Parse(Console.ReadLine());
                    Console.WriteLine("ingresen° 2");
                    int n2 = int.Parse(Console.ReadLine());
                    float r = dividir(n1, n2);
                    Console.WriteLine("la division es : + r");
                }
                    Console.ReadKey();//esperar teclado
            }while (opcion!=0);//0!=0 (false)
        }

        static void sumar()
        {
            Console.WriteLine("ingrese n° 1");
            int n1 = int.Parse(Console.ReadLine());
            Console.WriteLine("ingresen° 2");
            int n2 = int.Parse(Console.ReadLine());

            Console.WriteLine("la suma es: "+(n1+n2));
        }
        static void restar(int numero1, int numero2)
        {
           Console.WriteLine("la resta es : " + (numero1 - numero2));
        }
        static float multiplicacion(float n1, float n2)
        {
            float resultado = n1 * n2;
            return resultado;
        }
        static float dividir(float n1, float n2)
        {
            float resultado =n1 / n2;
            return resultado;
        }
    }
}
