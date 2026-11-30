using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class Cronometro
    {
        private const long NS_POR_MS = 1_000_000;
        private const long NS_POR_SEGUNDO = 1_000_000_000;
        private const long NS_POR_MINUTO = 60_000_000_000;

        //ejecutar accion y regresa el tiempo en nanosegundos
        public static long Medir(Action accion)
        {
            long inicio = Stopwatch.GetTimestamp();
            accion();
            long fin = Stopwatch.GetTimestamp();

            double nanosegundos = (fin - inicio) * (1_000_000_000.0 / Stopwatch.Frequency);
            return (long)nanosegundos;

        }
        //Convierte nanosegundos totales a minutos, segundos, milisegundos y nanosegundos
        public static string Formatear(long nanosegundos)
        {
            long minutos = nanosegundos / NS_POR_MINUTO;
            nanosegundos %= NS_POR_MINUTO;

            long segundos = nanosegundos / NS_POR_SEGUNDO;
            nanosegundos %= NS_POR_SEGUNDO;

            long milisegundos = nanosegundos / NS_POR_MS;
            nanosegundos %= NS_POR_MS;

            return $"{minutos} minutos, {segundos} segundos, {milisegundos} milisegundos, {nanosegundos} nanosegundos";

        }
          

    }
}
