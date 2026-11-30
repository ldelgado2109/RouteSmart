
using System;
using System.Collections.Generic;

class Grafo
{
    // Cada ubicación contiene sus vecinos y las distancias
    private Dictionary<string, Dictionary<string, double>> conexiones;

    public Grafo()
    {
        conexiones = new Dictionary<string, Dictionary<string, double>>();
    }

    // Agregar una ubicación
    public void AgregarUbicacion(string ubicacion)
    {
        if (!conexiones.ContainsKey(ubicacion))
        {
            conexiones[ubicacion] = new Dictionary<string, double>();
        }
    }

    // Agregar una conexión no dirigida
    public void AgregarConexion(string origen, string destino, double distancia)
    {
        if (distancia < 0)
            throw new ArgumentException("La distancia no puede ser negativa.");

        AgregarUbicacion(origen);
        AgregarUbicacion(destino);

        conexiones[origen][destino] = distancia;
        conexiones[destino][origen] = distancia;
    }

    // Obtener las conexiones del grafo
    public Dictionary<string, Dictionary<string, double>> ObtenerConexiones()
    {
        return conexiones;
    }
}

class ResultadoRuta
{
    public List<string> Ruta { get; set; }
    public double Distancia { get; set; }

    public ResultadoRuta(List<string> ruta, double distancia)
    {
        Ruta = ruta;
        Distancia = distancia;
    }
}

class Dijkstra
{
    public static ResultadoRuta CalcularRuta(
        Grafo grafo, string origen, string destino)
    {
        var conexiones = grafo.ObtenerConexiones();

        if (!conexiones.ContainsKey(origen) ||
            !conexiones.ContainsKey(destino))
        {
            throw new ArgumentException("La ubicación no existe.");
        }

        // Distancias mínimas conocidas
        Dictionary<string, double> distancias =
            new Dictionary<string, double>();

        // Ubicación anterior para reconstruir la ruta
        Dictionary<string, string> anteriores =
            new Dictionary<string, string>();

        // Cola de prioridad: procesa primero la menor distancia
        List<KeyValuePair<string, double>> pendientes =
           new List<KeyValuePair<string, double>>();

        // Inicializar las distancias
        foreach (var ubicacion in conexiones.Keys)
        {
            distancias[ubicacion] = double.PositiveInfinity;
        }

        distancias[origen] = 0;
        pendientes.Add(
            new KeyValuePair<string, double>(origen, 0));
        // Algoritmo Dijkstra
        while (pendientes.Count > 0)
        {
            // Buscar la ubicación con menor distancia
            int indiceMenor = 0;

            for (int i = 1; i < pendientes.Count; i++)
            {
                if (pendientes[i].Value < pendientes[indiceMenor].Value)
                {
                    indiceMenor = i;
                }
            }

            // Obtener y retirar la ubicación seleccionada
            string actual = pendientes[indiceMenor].Key;
            double prioridad = pendientes[indiceMenor].Value;

            pendientes.RemoveAt(indiceMenor);
            // Ignorar entradas antiguas de la cola
            if (prioridad > distancias[actual])
                continue;

            // Si llegamos al destino, terminamos
            if (actual == destino)
                break;

            // Revisar los vecinos
            foreach (var vecino in conexiones[actual])
            {
                string siguiente = vecino.Key;
                double distancia = vecino.Value;

                double nuevaDistancia =
                    distancias[actual] + distancia;

                // Comprobar si encontramos un camino mejor
                if (nuevaDistancia < distancias[siguiente])
                {
                    distancias[siguiente] = nuevaDistancia;
                    anteriores[siguiente] = actual;

                    pendientes.Add(
       new KeyValuePair<string, double>(
           siguiente, nuevaDistancia));
                }
            }
        }

        // Comprobar si existe una ruta
        if (double.IsPositiveInfinity(distancias[destino]))
        {
            return new ResultadoRuta(
                new List<string>(), double.PositiveInfinity);
        }

        // Reconstruir la ruta
        List<string> ruta = new List<string>();
        string ubicacionActual = destino;

        while (ubicacionActual != origen)
        {
            ruta.Insert(0, ubicacionActual);

            if (!anteriores.TryGetValue(
                ubicacionActual, out string anterior))
            {
                return new ResultadoRuta(
                    new List<string>(), double.PositiveInfinity);
            }

            ubicacionActual = anterior;
        }

        ruta.Insert(0, origen);

        return new ResultadoRuta(
            ruta, distancias[destino]);
    }
}

class Program
{
    static void Main()
    {
        Grafo mapa = new Grafo();

        // Crear conexiones y asignar distancias
        mapa.AgregarConexion("A", "B", 4);
        mapa.AgregarConexion("A", "C", 2);
        mapa.AgregarConexion("B", "C", 1);
        mapa.AgregarConexion("B", "D", 5);
        mapa.AgregarConexion("C", "D", 8);
        mapa.AgregarConexion("C", "E", 10);
        mapa.AgregarConexion("D", "E", 2);
        mapa.AgregarConexion("D", "F", 6);
        mapa.AgregarConexion("E", "F", 3);

        Console.WriteLine("================================");
        Console.WriteLine("       ROUTESMART");
        Console.WriteLine("  OPTIMIZADOR DE RUTAS");
        Console.WriteLine("================================");

        // PRUEBA 1
        Console.WriteLine("\nPRUEBA 1: De A hasta F");

        ResultadoRuta resultado1 =
            Dijkstra.CalcularRuta(mapa, "A", "F");

        MostrarResultado(resultado1);

        // PRUEBA 2
        Console.WriteLine("\nPRUEBA 2: De A hasta D");

        ResultadoRuta resultado2 =
            Dijkstra.CalcularRuta(mapa, "A", "D");

        MostrarResultado(resultado2);
    }

    static void MostrarResultado(ResultadoRuta resultado)
    {
        if (resultado.Ruta.Count == 0)
        {
            Console.WriteLine("No existe una ruta disponible.");
            return;
        }

        Console.WriteLine(
            "Ruta encontrada: " +
            string.Join(" -> ", resultado.Ruta));

        Console.WriteLine(
            "Distancia total: " +
            resultado.Distancia + " km");
    }
}
