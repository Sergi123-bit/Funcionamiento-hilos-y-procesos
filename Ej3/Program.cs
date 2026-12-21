using System;
using System.Threading;

class Sumador
{
    private readonly int[] datos;     // Referencia al array completo (1..1000)
    private readonly int ini, fin;    // Tramo asignado a este hilo: [ini, fin)
    public long Resultado { get; private set; } // Aquí guardará su suma parcial

    // Constructor: guarda el array y los límites del tramo que le toca sumar
    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    // Tarea que ejecutará el hilo: suma desde datos[ini] hasta datos[fin - 1]
    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++)
        {
            suma += datos[i];
        }
        Resultado = suma; // Guardamos el resultado parcial
    }
}

class Ej3
{
    static void Main()
    {
        // 1. Creamos el array con los valores del 1 al 1000
        int[] datos = new int[1000];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = i + 1;

        // 2. Configuramos 4 hilos y el tamaño de cada tramo (1000 / 4 = 250)
        int numHilos = 4;
        int tramo = datos.Length / numHilos;
        Sumador[] sumadores = new Sumador[numHilos];
        Thread[] hilos = new Thread[numHilos];

        // 3. Creamos y arrancamos cada hilo con su tramo correspondiente
        for (int i = 0; i < numHilos; i++)
        {
            int ini = i * tramo;
            // El último hilo llega hasta el final del array por si no fuera división exacta
            int fin = (i == numHilos - 1) ? datos.Length : ini + tramo;

            sumadores[i] = new Sumador(datos, ini, fin);
            hilos[i] = new Thread(sumadores[i].Run);
            hilos[i].Start(); // Lanza el hilo a sumar en paralelo
        }

        // 4. Esperamos a que los 4 hilos terminen antes de leer sus resultados
        foreach (Thread h in hilos)
            h.Join();

        // 5. Sumamos los 4 resultados parciales
        long total = 0;
        foreach (Sumador s in sumadores)
            total += s.Resultado;

        Console.WriteLine($"Total: {total} (esperado 500500)");
    }
}
