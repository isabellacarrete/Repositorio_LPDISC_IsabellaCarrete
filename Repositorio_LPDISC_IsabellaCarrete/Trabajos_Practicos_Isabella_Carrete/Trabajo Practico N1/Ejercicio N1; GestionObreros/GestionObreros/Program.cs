using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionObreros
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Le pedimos al usuario que ingrese los datos y posteriormente los convertimos
            Console.Write("Ingrese el legajo del obrero: ");
            int legajo = int.Parse(Console.ReadLine());

            Console.Write("Ingrese cantidad de horas: ");
            int cantHoras = int.Parse(Console.ReadLine());

            Console.Write("Ingrese valor por hora: ");
            float valorHora = float.Parse(Console.ReadLine());

            //Creamos el objeto, ligado a la variable "emp1" con los datos del usuario
            Obrero emp1 = new Obrero(legajo, cantHoras, valorHora);

            //Al utilizar float, cuando ingreso el nro tengo que poner "f", porque sino lo toma como double

            //Creamos el objeto, ligado a la variable "emp2" con los datos requeridos
            Obrero emp2 = new Obrero(111);
            emp2.establecerCantHoras(40);
            emp2.establecerValorHora(480f);

            //Cremos el objeto, ligado a la variable "emp3" con los datos requeridos
            //DISCLAIMER!! En la actividad, está mal especificado el legajo
            Obrero emp3 = new Obrero(222);
            emp3.establecerCantHoras(20);
            emp3.establecerValorHora(960f);

            Console.WriteLine("\n--- Datos de los obreros ---");
            Console.WriteLine(emp1.toString());
            Console.WriteLine(emp2.toString());
            Console.WriteLine(emp3.toString());

            if (emp1.obtenerSalario() == emp2.obtenerSalario()) 
            { 
                Console.WriteLine("\nemp1 y emp2 tienen el mismo salario"); 
            }
            else 
            { 
                Console.WriteLine("\nemp1 y emp2 NO tienen el mismo salario"); 
            }

            if (emp2.obtenerSalario() == emp3.obtenerSalario())
            {
                Console.WriteLine("\nemp2 y emp3 tienen el mismo salario");
            }
            else
            {
                Console.WriteLine("\nemp2 y emp3 NO tienen el mismo salario");
            }
        }
    }
}
