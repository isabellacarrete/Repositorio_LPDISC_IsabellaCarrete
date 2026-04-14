using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LigaDelSur
{
    internal class Jugador
    {
        //atributos de instancia
        private int dni, posicion, goles, amarillas, rojas, expulsiones;
        private string nombre, apellido, equipo;
        private DateTime fechaNac;
        private bool habilitado;

        //contructores
        public Jugador(int dni, string apellido, string nombre, DateTime fechaNac)
        {
            this.dni = dni;
            this.apellido = apellido;
            this.nombre = nombre;
            this.fechaNac = fechaNac;
            habilitado = true;
        }

        public Jugador(int dni, string apellido, string nombre, DateTime fechaNac, String equipo)
        {
            this.dni = dni;
            this.apellido = apellido;
            this.nombre = nombre;
            this.fechaNac = fechaNac;
            this.equipo = equipo;
            habilitado = true;
        }

        // Comandos
        public void establecerPosicion(int posicion)
        {
            this.posicion = posicion;
        }
        public void habilitar()
        {
            this.habilitado = true;
        }
        public void establecerAmarillas(int amarillas)
        {
            this.amarillas += amarillas;

            while (this.amarillas >= 4)
            {
                this.amarillas -= 4;
                establecerRojas(1);
            }
        }
        public void establecerRojas(int rojas)
        {
            for (int i = 0; i < rojas; i++)
            {
                this.rojas++;
                this.expulsiones++;
                this.habilitado = false;

                if (this.rojas % 4 == 0 && this.goles > 0)
                {
                    this.goles--;
                }
            }
        }
        public void establecerGoles(int goles)
        {
            this.goles += goles;
        }

        public int edad()
        {
            DateTime fechaActual = DateTime.Now;
            int edad = fechaActual.Year - fechaNac.Year;
            if (fechaActual.Month < fechaNac.Month || (fechaActual.Month == fechaNac.Month && fechaActual.Day < fechaNac.Day))
            {
                edad--;
            }
            return edad;
        }

        public string obtenerEquipo() { return equipo; }
        public bool Habilitado() { return habilitado; }
        public int obtenerGoles() { return goles; }
        public int obtenerAmarillas() { return amarillas; }
        public int obtenerRojas() { return rojas; }
        public int obtenerExpulsiones() { return expulsiones; }
        public Jugador goleador(Jugador otro)
        {
            if (this.goles >= otro.goles)
                return this;
            else
                return otro;
        }
        public string toString()
        {
            return "Dni: " + dni +
                "\nNombre: " + nombre +
                "\nApellido: " + apellido +
                "\nEdad: " + edad() +
                "\nEquipo: " + equipo +
                "\nPosicion: " + posicion +
                "\nGoles: " + goles;
        }
    }
}
