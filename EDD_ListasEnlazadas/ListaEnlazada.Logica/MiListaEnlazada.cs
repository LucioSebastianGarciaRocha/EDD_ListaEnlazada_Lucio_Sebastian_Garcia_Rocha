using ListasEnlazadas.Logica;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace ListaEnlazada.Logica
{
    public class MiListaEnlazada
    {
        //campos 
        private Nodo? _inicio;
        private Nodo? _fin;
        private int _cantidad;


        //Constructor
        public MiListaEnlazada()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        //Propiedades
        public bool EstaVacia => _cantidad == 0;
        public int Cantidad => _cantidad;

        //---Gestion de datos---

        //Metodo Agregar: inserta al final de la lista
        public void Agregar(int numero)
        {
            Nodo nuevo = new Nodo(numero);
            if (_inicio == null)
            {
                _inicio = nuevo;
            }
            else
            {
                _fin!.Siguiente = nuevo;
            }
            _fin = nuevo;
            _cantidad++;
        }
        //Metodo Insertar: posicion especifica (0 = inicio)
        public void Insertar(int numero, int posicion)
        {
            if (posicion < 0 || posicion > _cantidad)
            {
                throw new ArgumentException($"La posicion debe estar entre 0 y {_cantidad}");
            }
            if (posicion == _cantidad)
            {
                Agregar(numero);
                return;
            }
            Nodo nuevo = new Nodo(numero);
            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo anterior = ObtenerNodo(posicion - 1);
                nuevo.Siguiente = anterior.Siguiente;
                anterior.Siguiente = nuevo;
            }
            _cantidad++;
        }

        //Metodo Eliminar
        public void Eliminar(int posicion)
        {
            if (EstaVacia)
            {
                throw new InvalidOperationException("La lista esta vacia");
            }
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new ArgumentException($"La posicion debe estar entre 0 y {_cantidad - 1}");
            }

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;
                if (_inicio == null)
                {
                    _fin = null;
                }
            }
            else
            {
                Nodo anterior = ObtenerNodo(posicion - 1);
                anterior.Siguiente = anterior.Siguiente!.Siguiente;
                if (anterior.Siguiente == null)
                {
                    _fin = anterior;
                }
            }
            _cantidad--;

        }
        //Metodo eliminar por valor(elimina la primera aparicion)
        public bool EliminarPorValor(int valor)
        {
            Nodo? anterior = null;
            Nodo? actual = _inicio;

            while (actual != null && actual.Dato != valor)
            {
                anterior = actual;
                actual = actual.Siguiente;
            }

            if (actual == null)
            {
                return false;
            }
            if (anterior == null)
            {
                _inicio = actual.Siguiente;
            }
            else
            {
                anterior.Siguiente = actual.Siguiente;
            }

            if (actual == _fin)
            {
                _fin = anterior;
            }
            _cantidad--;
            return true;
        }
        //Metodo cambiar: modifica el valor de una posicion
        public void Cambiar(int posicion, int nuevoValor)
        {
            if (posicion < 0 || posicion >= _cantidad)
            {
                throw new ArgumentException($"La posicion debe estar entre 0 y {_cantidad - 1}");
            }
            ObtenerNodo(posicion).Dato = nuevoValor;
        }
        //Metodo Llenar: agregar cantidad de numeros aletorios entre minimo y maximo 
        public void Llenar(int cantidad, int minimo, int maximo)
        {
            Random aleatorio = new Random();
            for (int i = 0; i < cantidad; i++)
            {
                Agregar(aleatorio.Next(minimo, maximo + 1));
            }
        }

        //Metodo ToString: 10, 20, 30
        public override string ToString()
        {
            if (EstaVacia)
            {
                return "La lista esta vacia";
            }
            StringBuilder cadena = new StringBuilder();
            for (Nodo? actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                cadena.Append(actual.Dato);
                if (actual.Siguiente != null)
                {
                    cadena.Append(" -> ");
                }
            }
            return cadena.ToString();
        }

        //obtener Nodo(Metodo auxiliar)
        private Nodo ObtenerNodo(int posicion)
        {
            Nodo actual = _inicio!;
            for (int i = 0; i < posicion; i++)
            {
                actual = actual.Siguiente!;
            }
            return actual;
        }
        //----analisis numerico---

        //Metodo Par
        public static bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }
        //Metodo EsPrimo 
        public static bool EsPrimo(int numero)
        {
            if (numero < 2)
            {
                return false;
            }
            if (numero == 2)
            {
                return true;
            }
            if (EsPar(numero))
            {
                return false;
            }

            for (int i = 3; (long)i * i <= numero; i += 2)
            {
                if (numero % i == 0)
                {
                    return false;
                }
            }
            return true;
        }
        //Obtener pares
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            for (Nodo? actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                if (EsPar(actual.Dato))
                {
                    pares.Agregar(actual.Dato);
                }
            }
            return pares;
        }

        //Obtener primos
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            for (Nodo? actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                if (EsPrimo(actual.Dato))
                {
                    primos.Agregar(actual.Dato);
                }
            }
            return primos;
        }

        //----Busqueda---

        //busqueda secuencial
        public int BusquedaSecuencial(int valor)
        {
            int posicion = 0;
            for (Nodo? actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                if (actual.Dato == valor)
                {
                    return posicion;
                }
                posicion++;
            }
            return -1;
        }

        //busqueda secuencia mejorada
        public int BusquedaSecuencialMejorada(int valor, out int comparaciones)
        {
            comparaciones = 0;
            int posicion = 0;
            for (Nodo? actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                comparaciones++;
                if (actual.Dato == valor)

                {
                    return posicion;
                }
                posicion++;
            }
            return -1;
        }
        //Buscar todos
        public MiListaEnlazada BuscarTodos(int valor)
        {
            MiListaEnlazada posiciones = new MiListaEnlazada();
            int posicion = 0;
            for (Nodo? actual = _inicio; actual != null; actual = actual.Siguiente)
            {
                if (actual.Dato == valor)
                {
                    posiciones.Agregar(posicion);
                }
                posicion++;
            }
            return posiciones;
        }

        //---Ordenamiento (menos a mayor)

        //Burbuja: compara nodos vecinos;

        public void OrdenamientoBurbuja()
        {
            if (_cantidad < 2)
            {
                return;
            }
            Nodo? limite = null;
            bool huboCambio;
            do
            {
                huboCambio = false;
                Nodo actual = _inicio!;
                while (actual.Siguiente != limite)
                {
                    Nodo siguiente = actual.Siguiente!;
                    if (actual.Dato > siguiente.Dato)
                    {
                        Intercambiar(actual, siguiente);
                        huboCambio = true;
                    }
                    actual = siguiente;
                }
                limite = actual;
            } while (huboCambio);
        }

        //Seleccion: busca el menor y lo coloca al inicio
        public void OdernamientoSeleccion()
        {
            for (Nodo? i = _inicio; i != null && i.Siguiente != null; i =i.Siguiente)
            {
                Nodo minimo = i;
                for (Nodo? j = i.Siguiente; j != null; j =j.Siguiente)
                {
                    if (j.Dato < minimo.Dato)
                    {
                        minimo = j;
                    }
                }
                if (minimo != i)
                {
                    Intercambiar(i, minimo);
                }
            }
        }
        //Insercion
        public void OdernamientoIsercion()
        {
            if (_cantidad < 2)
            {
                return;
            }

            Nodo? ordenada = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                Nodo? siguiente = actual.Siguiente;

                if (ordenada == null || actual.Dato < ordenada.Dato)
                {
                    // va al inicio de la lista ordenada
                    actual.Siguiente = ordenada;
                    ordenada = actual;
                }
                else
                {
                    // busca el nodo después del cual debe ir
                    Nodo posicion = ordenada;
                    while (posicion.Siguiente != null && posicion.Siguiente.Dato <= actual.Dato)
                    {
                        posicion = posicion.Siguiente;
                    }
                    actual.Siguiente = posicion.Siguiente;
                    posicion.Siguiente = actual;
                }
                actual = siguiente;
            }

            _inicio = ordenada;

            // se recalcula el último nodo
            _fin = _inicio;
            while (_fin!.Siguiente != null)
            {
                _fin = _fin.Siguiente;
            }
        }
        //Intermcabia los datos
        private void Intercambiar(Nodo a, Nodo b)
        {
            int aux = a.Dato;
            a.Dato = b.Dato;
            b.Dato = aux;
        }
    }
}


