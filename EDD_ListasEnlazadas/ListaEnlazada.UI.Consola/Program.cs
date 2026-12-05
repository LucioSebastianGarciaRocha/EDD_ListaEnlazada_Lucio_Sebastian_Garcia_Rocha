using System.Runtime.CompilerServices;
using ListaEnlazada.Logica;

internal class Program
{
    // Para listas grandes (500,000+ registros) se pide confirmación antes de imprimirlas
    private static readonly MiListaEnlazada _lista = new MiListaEnlazada();
    private const int LIMITEMOSTRAR = 1000;
    private static void Main(string[] args)
    {

        int opcion;

        do
        {
            MostrarMenu();
            if (!LeerEntero("Elige una opcion: ", out opcion))
            {
                opcion = -1;
            }
            Console.WriteLine();
            switch (opcion)
            {
                case 1: Agregar(); break;
                case 2: Insertar(); break;
                case 3: Eliminar(); break;
                case 4: Cambiar(); break;
                case 5: MostrarLista("Lista", _lista); break;
                case 6: LlenarAleatoriamente(); break;
                case 7: ObtenerPares(); break;
                case 8: ObtenerPrimos(); break;
                case 9: BusquedaSecuencial(); break;
                case 10: BusquedaMejorada(); break;
                case 11: BuscarTodos(); break;
                case 12: OrdenarBurbuja(); break;
                case 13: OrdenarSeleccion(); break;
                case 14: OrdenarInsercion(); break;
                case 15:
                    Console.WriteLine("Hasta luego. ");
                    break;
                default:
                    Console.WriteLine("Opcion invalida. Elige un numero del 1 al 15");
                    break;
            }
            if (opcion != 15)
            {
                Console.WriteLine("\nPresione una tecla para continuar...");
                Console.ReadKey(true);
            }
        } while (opcion != 15);
    }
    private static void MostrarMenu()
    {
        Console.Clear();
        Console.WriteLine("---Lista Enlazada---\n");
        Console.WriteLine("Menu de opciones");
        Console.WriteLine("1. Agregar");
        Console.WriteLine("2. Insertar");
        Console.WriteLine("3. Eliminar");
        Console.WriteLine("4. Cambiar");
        Console.WriteLine("5. Mostrar Lista");
        Console.WriteLine("6. Llenar Aleatoriamente");
        Console.WriteLine("7. Obtener Pares");
        Console.WriteLine("8. Obtener Primos");
        Console.WriteLine("9. Busqueda Secuencial");
        Console.WriteLine("10. Busqueda Mejorada");
        Console.WriteLine("11. Buscar Todos");
        Console.WriteLine("12. Ordenamiento Burbuja");
        Console.WriteLine("13. Ordenamiento Seleccion");
        Console.WriteLine("14. Ordenamiento Insercion");
        Console.WriteLine("15. Salir\n");
        Console.WriteLine($"[Elementos en la lista: {_lista.Cantidad}]\n");

    }

    //---gestion de datos---
    private static void Agregar()
    {
        if (LeerEntero("Escribe un numero entero: ", out int numero))
        {
            _lista.Agregar(numero);
            Console.WriteLine($"Se agrego {numero} al final de la lista");
        }
    }

    private static void Insertar()
    {
        if (!LeerEntero("Numero a insertar ", out int numero)) return;
        if (!LeerEntero($"Posicion (0 a {_lista.Cantidad}): ", out int posicion)) return;

        try
        {
            _lista.Insertar(numero, posicion);
            Console.WriteLine($"Se inserto {numero} en la posicion {posicion}.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    private static void Eliminar()
    {
        if (_lista.EstaVacia)
        {
            Console.WriteLine("La lista esta vacia ");
            return;
        }
        Console.WriteLine("1. Eliminar por posicion");
        Console.WriteLine("2. Eliminar por valor");
        if (!LeerEntero("Elige una opcion: ", out int tipo)) return;
        if (tipo == 1)
        {
            if (!LeerEntero($"Posicion (0 a {_lista.Cantidad - 1}):", out int posicion)) return;
            try
            {
                _lista.Eliminar(posicion);
                Console.WriteLine($"Se elimino el elemento de la posicion {posicion}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        else if (tipo == 2)
        {
            if (!LeerEntero("Valor a eliminar: ", out int valor)) return;
            if (_lista.EliminarPorValor(valor))
            {
                Console.WriteLine($"Se elimino la primera aparicicon de {valor}");
            }
            else
            {
                Console.WriteLine($"El valor {valor} no se encuentra en la lista");
            }
        }
        else
        {
            Console.WriteLine("Opcion invalida");
        }
    }
    private static void Cambiar()
    {
        if (_lista.EstaVacia)
        {
            Console.WriteLine("La lista esta vacia");
            return;
        }
        if (!LeerEntero($"Posicion (0a {_lista.Cantidad - 1}): ", out int posicion)) return;
        if (!LeerEntero("Nuevo valor: ", out int valor)) return;

        try
        {
            _lista.Cambiar(posicion, valor);
            Console.WriteLine($"La posicion {posicion} ahora vale {valor}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }

    }
    private static void LlenarAleatoriamente()
    {
        if (!LeerEntero("Cuantos numeros agregar: ", out int cantidad)) return;
        if (!LeerEntero("Valor minimo: ", out int minimo)) return;
        if (!LeerEntero("Valor maximo: ", out int maximo)) return;

        if (cantidad <= 0 || minimo > maximo || maximo == int.MaxValue)
        {
            Console.WriteLine("Datos no validos (cantidad > 0, minimo <= maximo");
            return;
        }

        long tiempo = Cronometro.Medir(() => _lista.Llenar(cantidad, minimo, maximo));
        Console.WriteLine($"Se agregaron {cantidad} numeros aleatorios entre {minimo}y {maximo}. Total: {_lista.Cantidad}");
        MostrarTiempo(tiempo);
    }
    //---Analisis numerico---
    private static void ObtenerPares()
    {
        if (!HayElementos()) return;

        MiListaEnlazada pares = new MiListaEnlazada();
        long tiempo = Cronometro.Medir(() => pares = _lista.ObtenerPares());

        Console.WriteLine($"Numeros pares encontrados: {pares.Cantidad}");
        MostrarTiempo(tiempo);
        MostrarLista("Pares", pares);
    }

    private static void ObtenerPrimos()
    {
        if (!HayElementos()) return;

        MiListaEnlazada primos = new MiListaEnlazada();
        long tiempo = Cronometro.Medir(() => primos = _lista.ObtenerPrimos());

        Console.WriteLine($"Numeros primos encontrados: {primos.Cantidad}");
        MostrarTiempo(tiempo);
        MostrarLista("Primos", primos);
    }
    //---Busqueda---
    private static void BusquedaSecuencial()
    {
        if (!HayElementos()) return;
        if (!LeerEntero("Valor a buscar: ", out int valor)) return;

        int posicion = -1;
        long tiempo = Cronometro.Medir(() => posicion = _lista.BusquedaSecuencial(valor));

        if (posicion >= 0)
        {
            Console.WriteLine($"El valor {valor} se encontro en la posicion {posicion}.");
        }
        else
        {
            Console.WriteLine($"El valor {valor} no se encontro en la lista.");
        }
        MostrarTiempo(tiempo);
    }

    private static void BusquedaMejorada()
    {
        if (!HayElementos()) return;
        if (!LeerEntero("Valor a buscar: ", out int valor)) return;

        int posicion = -1;
        int comparaciones = 0;
        long tiempo = Cronometro.Medir(() => posicion = _lista.BusquedaSecuencialMejorada(valor, out comparaciones));

        if (posicion >= 0)
        {
            Console.WriteLine($"El valor {valor} se encontro en la posicion {posicion}.");
        }
        else
        {
            Console.WriteLine($"El valor {valor} no se encontro en la lista.");
        }
        Console.WriteLine($"Comparaciones realizadas: {comparaciones}");
        MostrarTiempo(tiempo);
    }

    private static void BuscarTodos()
    {
        if (!HayElementos()) return;
        if (!LeerEntero("Valor a buscar: ", out int valor)) return;

        MiListaEnlazada posiciones = new MiListaEnlazada();
        long tiempo = Cronometro.Medir(() => posiciones = _lista.BuscarTodos(valor));

        if (posiciones.EstaVacia)
        {
            Console.WriteLine($"El valor {valor} no se encontro en la lista.");
        }
        else
        {
            Console.WriteLine($"El valor {valor} aparece {posiciones.Cantidad} vez/veces.");
            MostrarLista("Posiciones", posiciones);
        }
        MostrarTiempo(tiempo);
    }
    //---Ordenamiento---
    private static void OrdenarBurbuja()
    {
        Ordenar("Burbuja", _lista.OrdenamientoBurbuja);
    }

    private static void OrdenarSeleccion()
    {
        Ordenar("Seleccion", _lista.OdernamientoSeleccion);
    }

    private static void OrdenarInsercion()
    {
        Ordenar("Insercion", _lista.OdernamientoIsercion);
    }

    private static void Ordenar(string nombre, Action algoritmo)
    {
        if (!HayElementos()) return;

        if (_lista.Cantidad <= 50)
        {
            Console.WriteLine($"Antes:\n{_lista}\n");
        }
        else if (_lista.Cantidad >= 50000)
        {
            Console.WriteLine("Con tantos registros este algoritmo puede tardar varios minutos. Espera...");
        }

        long tiempo = Cronometro.Medir(algoritmo);

        Console.WriteLine($"Ordenamiento {nombre} terminado.");
        MostrarTiempo(tiempo);
        MostrarLista("Despues", _lista);
    }
    //---Auxiliares---
    private static bool HayElementos()
    {
        if (_lista.EstaVacia)
        {
            Console.WriteLine("La lista esta vacia, agregar o llena la lista");
            return false;
        }
        return true;
    }
    private static void MostrarTiempo(long nanosegundos)
    {
        Console.WriteLine($"Tiempo: {Cronometro.Formatear(nanosegundos)}");
    }

    private static void MostrarLista(string titulo, MiListaEnlazada lista)
    {
        if (lista.Cantidad > LIMITEMOSTRAR)
        {
            Console.WriteLine($"{titulo} tiene {lista.Cantidad} elementos. Mostrar todos? (s/n): ");
            string? respuesta = Console.ReadLine();
            if (respuesta == null || !respuesta.Trim().ToLower().StartsWith("s"))
            {
                return;
            }
        }
        Console.WriteLine($"\n{titulo}:\n{lista}");
    }
    private static bool LeerEntero(string mensaje, out int valor)
    {
        Console.Write(mensaje);
        if (int.TryParse(Console.ReadLine(), out valor))
        {
            return true;
        }
        Console.WriteLine("Debes escribir un numero entero");
        return false;
    }
    }

