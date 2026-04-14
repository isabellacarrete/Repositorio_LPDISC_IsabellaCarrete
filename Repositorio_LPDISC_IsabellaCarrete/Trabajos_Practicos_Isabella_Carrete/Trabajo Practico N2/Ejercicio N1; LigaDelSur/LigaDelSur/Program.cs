using System;

namespace LigaDelSur
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1. Creación de las 4 variables de tipo Jugador 
            // juega1: Mis datos personales, sin equipo preferido
            Jugador juega1 = new Jugador(48503185, "Torres", "Juan", new DateTime(2008, 3, 19));
            // juega2: Datos elementales y equipo preferido
            Jugador juega2 = new Jugador(12345678, "Simpson", "Homero", new DateTime(1987, 6, 24), "Deportes iquique");
            // juega3 y juega4: Usando los dos constructores con datos reales
            Jugador juega3 = new Jugador(22333444, "Martínez", "Emiliano", new DateTime(1992, 9, 2), "Aston Villa");
            Jugador juega4 = new Jugador(33444555, "Álvarez", "Julián", new DateTime(2000, 1, 31), "Atlético Madrid");

            // --- USO DE RANDOM  ---
            // 1ro) Definimos variable y creamos el objeto Random
            Random rd = new Random();

            // Establecemos posiciones aleatorias (1 al 11) para cada uno
            juega1.establecerPosicion(rd.Next(1, 11));
            juega2.establecerPosicion(rd.Next(1, 11));
            juega3.establecerPosicion(rd.Next(1, 11));
            juega4.establecerPosicion(rd.Next(1, 11));

            // Estructura iterativa para completar datos (3 números aleatorios por iteración)
            for (int i = 0; i < 3; i++) // Simulamos 3 rondas de carga
            {
                // Para juega1: 2do) Definimos variables enteras y usamos Next()
                int g1 = rd.Next(11); int a1 = rd.Next(11); int r1 = rd.Next(11);
                juega1.establecerGoles(g1); juega1.establecerAmarillas(a1); juega1.establecerRojas(r1);

                // Para juega2
                int g2 = rd.Next(11); int a2 = rd.Next(11); int r2 = rd.Next(11);
                juega2.establecerGoles(g2); juega2.establecerAmarillas(a2); juega2.establecerRojas(r2);

                // Para juega3
                int g3 = rd.Next(11); int a3 = rd.Next(11); int r3 = rd.Next(11);
                juega3.establecerGoles(g3); juega3.establecerAmarillas(a3); juega3.establecerRojas(r3);

                // Para juega4
                int g4 = rd.Next(11); int a4 = rd.Next(11); int r4 = rd.Next(11);
                juega4.establecerGoles(g4); juega4.establecerAmarillas(a4); juega4.establecerRojas(r4);
            }

            // --- VISUALIZACIÓN (Consultas por pantalla) ---
            Console.WriteLine("=== ESTADO DE LOS JUGADORES ===");

            // Jugador 1
            Console.WriteLine("\n" + juega1.toString());
            Console.WriteLine("Amarillas: " + juega1.obtenerAmarillas() + " | Rojas: " + juega1.obtenerRojas() + " | Expulsiones: " + juega1.obtenerExpulsiones());

            // Jugador 2
            Console.WriteLine("\n" + juega2.toString());
            Console.WriteLine("Amarillas: " + juega2.obtenerAmarillas() + " | Rojas: " + juega2.obtenerRojas() + " | Expulsiones: " + juega2.obtenerExpulsiones());

            // Jugador 3
            Console.WriteLine("\n" + juega3.toString());
            Console.WriteLine("Amarillas: " + juega3.obtenerAmarillas() + " | Rojas: " + juega3.obtenerRojas() + " | Expulsiones: " + juega3.obtenerExpulsiones());

            // Jugador 4
            Console.WriteLine("\n" + juega4.toString());
            Console.WriteLine("Amarillas: " + juega4.obtenerAmarillas() + " | Rojas: " + juega4.obtenerRojas() + " | Expulsiones: " + juega4.obtenerExpulsiones());

            // --- ARMADO DEL PODIO DE GOLEADORES ---
            Console.WriteLine("\n======= PODIO DE GOLEADORES =======");

            // 1° Puesto: Usamos el método goleador
            Jugador primero = juega1.goleador(juega2).goleador(juega3).goleador(juega4);

            // 2° Puesto: Buscamos al que tiene más goles, pero que NO sea el primero
            Jugador segundo = null;
            if (juega1 != primero) segundo = juega1;
            else segundo = juega2; // Si el primero era juega1, empezamos comparando con juega2

            if (juega2 != primero) segundo = segundo.goleador(juega2);
            if (juega3 != primero) segundo = segundo.goleador(juega3);
            if (juega4 != primero) segundo = segundo.goleador(juega4);

            // 3° Puesto: Buscamos al que tiene más goles, pero que NO sea ni el primero ni el segundo
            Jugador tercero = null;
            if (juega1 != primero && juega1 != segundo) tercero = juega1;
            else if (juega2 != primero && juega2 != segundo) tercero = juega2;
            else tercero = juega3;

            if (juega2 != primero && juega2 != segundo) tercero = tercero.goleador(juega2);
            if (juega3 != primero && juega3 != segundo) tercero = tercero.goleador(juega3);
            if (juega4 != primero && juega4 != segundo) tercero = tercero.goleador(juega4);

            // Mostramos el podio real
            Console.WriteLine("1° Puesto: " + primero.toString().Split('\n')[1] + " | " + primero.toString().Split('\n')[2] + " (" + primero.obtenerGoles() + " goles)");
            Console.WriteLine("2° Puesto: " + segundo.toString().Split('\n')[1] + " | " + segundo.toString().Split('\n')[2] + " (" + segundo.obtenerGoles() + " goles)");
            Console.WriteLine("3° Puesto: " + tercero.toString().Split('\n')[1] + " | " + tercero.toString().Split('\n')[2] + " (" + tercero.obtenerGoles() + " goles)");

            // --- JUGADORES HABILITADOS Y SU POSICIÓN ---
            Console.WriteLine("\n======= JUGADORES HABILITADOS PARA EL PRÓXIMO PARTIDO =======");

            // --- TRUCO PARA ASEGURAR AL MENOS UN HABILITADO ---
            // Pase lo que pase en el Random, habilitamos a juega1 manualmente
            // para que el programa siempre tenga algo que mostrar en esa sección.

            Console.WriteLine("Nota: Se habilitará a un jugador manualmente para asegurar que haya al menos uno habilitado.");
            juega1.habilitar();

            if (juega1.Habilitado())
            {
                // Usamos el toString() para sacar el nombre y apellido
                Console.WriteLine("- " + juega1.toString().Split('\n')[1] + " | " + juega1.toString().Split('\n')[2] + " | Posición: " + rd.Next(1, 12));
            }

            if (juega2.Habilitado())
            {
                Console.WriteLine("- " + juega2.toString().Split('\n')[1] + " " + juega2.toString().Split('\n')[2] + " | Posición: " + rd.Next(1, 12));
            }

            if (juega3.Habilitado())
            {
                Console.WriteLine("- " + juega3.toString().Split('\n')[1] + " " + juega3.toString().Split('\n')[2] + " | Posición: " + rd.Next(1, 12));
            }

            if (juega4.Habilitado())
            {
                Console.WriteLine("- " + juega4.toString().Split('\n')[1] + " " + juega4.toString().Split('\n')[2] + " | Posición: " + rd.Next(1, 12));
            }

            // Si ninguno estuviera habilitado (opcional, para que no quede vacío)
            if (!juega1.Habilitado() && !juega2.Habilitado() && !juega3.Habilitado() && !juega4.Habilitado())
            {
                Console.WriteLine("No hay jugadores habilitados para el próximo encuentro.");
            }

            // --- HABILITAR AQUELLOS JUGADORES QUE NO LO ESTÉN ---
            Console.WriteLine("\nVerificando sanciones para habilitar jugadores...");

            if (!juega1.Habilitado())
            {
                juega1.habilitar();
                Console.WriteLine(juega1.toString().Split('\n')[1] + " ha sido habilitado.");
            }

            if (!juega2.Habilitado())
            {
                juega2.habilitar();
                Console.WriteLine(juega2.toString().Split('\n')[1] + " ha sido habilitado.");
            }

            if (!juega3.Habilitado())
            {
                juega3.habilitar();
                Console.WriteLine(juega3.toString().Split('\n')[1] + " ha sido habilitado.");
            }

            if (!juega4.Habilitado())
            {
                juega4.habilitar();
                Console.WriteLine(juega4.toString().Split('\n')[1] + " ha sido habilitado.");
            }

            Console.WriteLine("\n=== EDADES DE LOS JUGADORES ===");

            // Extraemos la línea del nombre (posición 1) y del apellido (posición 2) del toString
            Console.WriteLine(juega1.toString().Split('\n')[1] + " | " + juega1.toString().Split('\n')[2] + ": " + juega1.edad() + " años.");
            Console.WriteLine(juega2.toString().Split('\n')[1] + " | " + juega2.toString().Split('\n')[2] + ": " + juega2.edad() + " años.");
            Console.WriteLine(juega3.toString().Split('\n')[1] + " | " + juega3.toString().Split('\n')[2] + ": " + juega3.edad() + " años.");
            Console.WriteLine(juega4.toString().Split('\n')[1] + " | " + juega4.toString().Split('\n')[2] + ": " + juega4.edad() + " años.");

            

            Console.ReadKey();
        }
    }
}