using System;
using System.Collections.Generic;
using System.Diagnostics;

class Grafo
{
    private Dictionary<string, Dictionary<string, double>> conexiones;

    public Grafo()
    {
        conexiones = new Dictionary<string, Dictionary<string, double>>();
    }

    public void AgregarUbicacion(string ubicacion)
    {
        if (String.IsNullOrWhiteSpace(ubicacion))
            throw new ArgumentException("El nombre de la ubicacion no puede estar vacio.");

        if (!conexiones.ContainsKey(ubicacion))
            conexiones[ubicacion] = new Dictionary<string, double>();
    }

    public void AgregarConexion(string origen, string destino, double distancia)
    {
        if (distancia < 0)
            throw new ArgumentException("Dijkstra requiere distancias no negativas.");
        if (origen == destino)
            throw new ArgumentException("No se permiten conexiones de una ubicacion consigo misma.");

        AgregarUbicacion(origen);
        AgregarUbicacion(destino);

        conexiones[origen][destino] = distancia;
        conexiones[destino][origen] = distancia;
    }

    public Dictionary<string, Dictionary<string, double>> ObtenerConexiones()
    {
        return conexiones;
    }

    public List<string> ObtenerUbicaciones()
    {
        return new List<string>(conexiones.Keys);
    }

    public int ContarConexiones()
    {
        int total = 0;
        foreach (var vecinos in conexiones.Values)
            total += vecinos.Count;
        return total / 2; // El grafo es no dirigido: cada arista se guarda dos veces.
    }
}

class ResultadoRuta
{
    public List<string> Ruta { get; private set; }
    public double Distancia { get; private set; }

    public ResultadoRuta(List<string> ruta, double distancia)
    {
        Ruta = ruta;
        Distancia = distancia;
    }
}

class Dijkstra
{
    // Implementacion con seleccion lineal del vertice no visitado mas cercano.
    public static Dictionary<string, double> CalcularDistancias(Grafo grafo, string origen)
    {
        var conexiones = grafo.ObtenerConexiones();
        if (!conexiones.ContainsKey(origen))
            throw new ArgumentException("El origen no existe en el grafo.");

        Dictionary<string, double> distancias = new Dictionary<string, double>();
        HashSet<string> visitados = new HashSet<string>();

        foreach (string ubicacion in conexiones.Keys)
            distancias[ubicacion] = double.PositiveInfinity;

        distancias[origen] = 0;

        while (visitados.Count < conexiones.Count)
        {
            string actual = null;
            double menorDistancia = double.PositiveInfinity;

            foreach (string ubicacion in conexiones.Keys)
            {
                if (!visitados.Contains(ubicacion) && distancias[ubicacion] < menorDistancia)
                {
                    menorDistancia = distancias[ubicacion];
                    actual = ubicacion;
                }
            }

            if (actual == null)
                break; // Los vertices restantes no son alcanzables desde el origen.

            visitados.Add(actual);

            foreach (var vecino in conexiones[actual])
            {
                string siguiente = vecino.Key;
                if (visitados.Contains(siguiente))
                    continue;

                double nuevaDistancia = distancias[actual] + vecino.Value;
                if (nuevaDistancia < distancias[siguiente])
                    distancias[siguiente] = nuevaDistancia;
            }
        }

        return distancias;
    }

    public static ResultadoRuta CalcularRuta(Grafo grafo, string origen, string destino)
    {
        var conexiones = grafo.ObtenerConexiones();
        if (!conexiones.ContainsKey(origen) || !conexiones.ContainsKey(destino))
            throw new ArgumentException("El origen o el destino no existe en el grafo.");

        Dictionary<string, double> distancias = new Dictionary<string, double>();
        Dictionary<string, string> anteriores = new Dictionary<string, string>();
        HashSet<string> visitados = new HashSet<string>();

        foreach (string ubicacion in conexiones.Keys)
            distancias[ubicacion] = double.PositiveInfinity;
        distancias[origen] = 0;

        while (visitados.Count < conexiones.Count)
        {
            string actual = null;
            double menorDistancia = double.PositiveInfinity;

            foreach (string ubicacion in conexiones.Keys)
            {
                if (!visitados.Contains(ubicacion) && distancias[ubicacion] < menorDistancia)
                {
                    menorDistancia = distancias[ubicacion];
                    actual = ubicacion;
                }
            }

            if (actual == null)
                break;

            visitados.Add(actual);
            if (actual == destino)
                break;

            foreach (var vecino in conexiones[actual])
            {
                string siguiente = vecino.Key;
                if (visitados.Contains(siguiente))
                    continue;

                double nuevaDistancia = distancias[actual] + vecino.Value;
                if (nuevaDistancia < distancias[siguiente])
                {
                    distancias[siguiente] = nuevaDistancia;
                    anteriores[siguiente] = actual;
                }
            }
        }

        if (double.IsPositiveInfinity(distancias[destino]))
            return new ResultadoRuta(new List<string>(), double.PositiveInfinity);

        List<string> ruta = new List<string>();
        string actualRuta = destino;
        while (actualRuta != origen)
        {
            ruta.Insert(0, actualRuta);
            if (!anteriores.ContainsKey(actualRuta))
                return new ResultadoRuta(new List<string>(), double.PositiveInfinity);
            actualRuta = anteriores[actualRuta];
        }
        ruta.Insert(0, origen);

        return new ResultadoRuta(ruta, distancias[destino]);
    }
}

class FloydWarshall
{
    public static double[,] Calcular(Grafo grafo)
    {
        List<string> ubicaciones = grafo.ObtenerUbicaciones();
        var conexiones = grafo.ObtenerConexiones();
        int n = ubicaciones.Count;
        double[,] distancias = new double[n, n];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                distancias[i, j] = (i == j) ? 0 : double.PositiveInfinity;

        for (int i = 0; i < n; i++)
        {
            foreach (var vecino in conexiones[ubicaciones[i]])
            {
                int j = ubicaciones.IndexOf(vecino.Key);
                distancias[i, j] = vecino.Value;
            }
        }

        // k es el posible vertice intermedio.
        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                if (double.IsPositiveInfinity(distancias[i, k]))
                    continue;

                for (int j = 0; j < n; j++)
                {
                    if (double.IsPositiveInfinity(distancias[k, j]))
                        continue;

                    double alternativa = distancias[i, k] + distancias[k, j];
                    if (alternativa < distancias[i, j])
                        distancias[i, j] = alternativa;
                }
            }
        }

        return distancias;
    }
}

class GeneradorGrafos
{
    // Genera un grafo no dirigido, conexo y con pesos positivos reproducibles.
    public static Grafo Generar(int cantidad, int semilla)
    {
        Grafo grafo = new Grafo();
        Random aleatorio = new Random(semilla);

        for (int i = 0; i < cantidad; i++)
            grafo.AgregarUbicacion("L" + i);

        // Una cadena garantiza que todos los vertices sean alcanzables.
        for (int i = 0; i < cantidad - 1; i++)
            grafo.AgregarConexion("L" + i, "L" + (i + 1), aleatorio.Next(1, 21));

        // Conexiones adicionales para aumentar la densidad.
        int adicionales = cantidad * 3;
        for (int i = 0; i < adicionales; i++)
        {
            int a = aleatorio.Next(0, cantidad);
            int b = aleatorio.Next(0, cantidad);
            if (a == b)
                continue;

            double peso = aleatorio.Next(1, 21);
            var conexiones = grafo.ObtenerConexiones();
            if (!conexiones["L" + a].ContainsKey("L" + b))
                grafo.AgregarConexion("L" + a, "L" + b, peso);
        }

        return grafo;
    }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("==============================================");
        Console.WriteLine("                 ROUTESMART");
        Console.WriteLine("          OPTIMIZADOR DE RUTAS");
        Console.WriteLine("==============================================");

        Demostracion();
        EjecutarCasosEspeciales();

        Console.WriteLine("\n========== PRUEBAS EXPERIMENTALES ==========");
        int[] tamanos = { 10, 50, 100 };
        foreach (int cantidad in tamanos)
            EjecutarPrueba(cantidad);

        Console.WriteLine("\nFin de las pruebas. Presiona una tecla.");
        Console.ReadKey();
    }

    static void Demostracion()
    {
        Grafo mapa = new Grafo();
        mapa.AgregarConexion("A", "B", 4);
        mapa.AgregarConexion("A", "C", 2);
        mapa.AgregarConexion("B", "C", 1);
        mapa.AgregarConexion("B", "D", 5);
        mapa.AgregarConexion("C", "D", 8);
        mapa.AgregarConexion("C", "E", 10);
        mapa.AgregarConexion("D", "E", 2);
        mapa.AgregarConexion("D", "F", 6);
        mapa.AgregarConexion("E", "F", 3);

        Console.WriteLine("\n--- DEMOSTRACION: DIJKSTRA ---");
        ResultadoRuta ruta = Dijkstra.CalcularRuta(mapa, "A", "F");
        Console.WriteLine("Ruta A a F: " + String.Join(" -> ", ruta.Ruta));
        Console.WriteLine("Distancia: " + ruta.Distancia + " km");

        Console.WriteLine("\n--- DEMOSTRACION: FLOYD-WARSHALL ---");
        List<string> nombres = mapa.ObtenerUbicaciones();
        double[,] matriz = FloydWarshall.Calcular(mapa);
        Console.WriteLine("Distancia minima A a F: " +
            matriz[nombres.IndexOf("A"), nombres.IndexOf("F")] + " km");
    }

    static void EjecutarCasosEspeciales()
    {
        Console.WriteLine("\n--- CASOS ESPECIALES ---");

        Grafo grafo = new Grafo();
        grafo.AgregarConexion("A", "B", 5);
        grafo.AgregarUbicacion("C"); // C queda desconectada.

        ResultadoRuta misma = Dijkstra.CalcularRuta(grafo, "A", "A");
        Console.WriteLine("Origen igual a destino: " +
            (misma.Distancia == 0 ? "CORRECTO (0 km)" : "ERROR"));

        ResultadoRuta desconectada = Dijkstra.CalcularRuta(grafo, "A", "C");
        Console.WriteLine("Destino desconectado: " +
            (double.IsPositiveInfinity(desconectada.Distancia) ? "CORRECTO (sin ruta)" : "ERROR"));

        try
        {
            grafo.AgregarConexion("A", "C", -2);
            Console.WriteLine("Peso negativo: ERROR (debio rechazarse)");
        }
        catch (ArgumentException)
        {
            Console.WriteLine("Peso negativo: CORRECTO (rechazado)");
        }
    }

    static void EjecutarPrueba(int cantidad)
    {
        Grafo grafo = GeneradorGrafos.Generar(cantidad, cantidad * 10);
        List<string> ubicaciones = grafo.ObtenerUbicaciones();
        const int calentamientos = 3;
        const int repeticiones = 30;

        // Calentamiento: sus tiempos no se incluyen en el promedio.
        for (int i = 0; i < calentamientos; i++)
        {
            foreach (string origen in ubicaciones)
                Dijkstra.CalcularDistancias(grafo, origen);
            FloydWarshall.Calcular(grafo);
        }

        double totalDijkstra = 0;
        double totalFloyd = 0;

        // Comparamos ambos metodos para todos los origenes/pares.
        for (int r = 0; r < repeticiones; r++)
        {
            Stopwatch relojD = Stopwatch.StartNew();
            foreach (string origen in ubicaciones)
                Dijkstra.CalcularDistancias(grafo, origen);
            relojD.Stop();
            totalDijkstra += relojD.Elapsed.TotalMilliseconds;

            Stopwatch relojF = Stopwatch.StartNew();
            FloydWarshall.Calcular(grafo);
            relojF.Stop();
            totalFloyd += relojF.Elapsed.TotalMilliseconds;
        }

        double promedioDijkstra = totalDijkstra / repeticiones;
        double promedioFloyd = totalFloyd / repeticiones;

        // Verificacion exhaustiva de todas las parejas.
        double[,] matrizFloyd = FloydWarshall.Calcular(grafo);
        bool coinciden = true;
        foreach (string origen in ubicaciones)
        {
            Dictionary<string, double> distanciasD =
                Dijkstra.CalcularDistancias(grafo, origen);
            int fila = ubicaciones.IndexOf(origen);

            for (int j = 0; j < ubicaciones.Count; j++)
            {
                double d = distanciasD[ubicaciones[j]];
                double f = matrizFloyd[fila, j];

                if (double.IsPositiveInfinity(d) && double.IsPositiveInfinity(f))
                    continue;

                if (Math.Abs(d - f) > 0.000001)
                {
                    coinciden = false;
                    break;
                }
            }
            if (!coinciden)
                break;
        }

        Console.WriteLine("\nUbicaciones: " + cantidad +
            " | Conexiones: " + grafo.ContarConexiones());
        Console.WriteLine("Dijkstra (todos los origenes), promedio de " +
            repeticiones + ": " + promedioDijkstra.ToString("F4") + " ms");
        Console.WriteLine("Floyd-Warshall (todos los pares), promedio de " +
            repeticiones + ": " + promedioFloyd.ToString("F4") + " ms");
        Console.WriteLine("Coincidencia de todas las distancias: " +
            (coinciden ? "CORRECTA" : "ERROR"));
    }
}
