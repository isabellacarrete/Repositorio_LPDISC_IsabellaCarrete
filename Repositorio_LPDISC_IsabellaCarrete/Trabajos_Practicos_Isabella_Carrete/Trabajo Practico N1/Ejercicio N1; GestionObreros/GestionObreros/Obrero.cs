using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionObreros
{
    internal class Obrero
    {
        //atributos de instancia
        private int legajo;
        private int cantHoras;
        private float valorHora;

        //constructor 1, se utiliza para cargar un obrero sólo con el legajo
        public Obrero(int legajo)
        {
            this.legajo = legajo;
        }

        //constructor 2, se utiliza para cargar un obreo con legajo, cantHoras y valorHora
        public Obrero(int legajo, int cantHoras, float valorHora) { 
            this.legajo = legajo;
            this.cantHoras = cantHoras;
            this.valorHora = valorHora;
        }

        //comandos
        public void establecerCantHoras(int ch)
        {
            this.cantHoras = ch;
        }
        public void establecerValorHora(float s) 
        { 
            this.valorHora = s;
        }

        //consultas para mostrar los datos individualmente
        public int obtenerLegajo() { return legajo; }
        public int obtenerCantHoras() { return cantHoras; }
        public float obtenerValorHora() { return valorHora; }
        public float obtenerSalario() {  return cantHoras * valorHora; }
        
        //consulta para mostrar todos los datos juntos
        public string toString()
        {
            return "Legajo Nro: " + legajo +
                   " – Horas trabajadas: " + cantHoras +
                   " – Valor hora: $ " + valorHora +
                   " – Salario: $ " + obtenerSalario();
        }
    }
}
