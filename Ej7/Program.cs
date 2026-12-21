using System;
using System.Threading;

class Cola
{
    private readonly int[] datos;     // Array que funciona como buffer circular
    private int sigEnt, sigSal, ocupados; // Índices de entrada, salida y contador
    private readonly object cerrojo = new object(); // Monitor para exclusión mutua

    public Cola(int tam)
    {
        datos = new int[tam];
    }

    public void Almacenar(int x)
    {
        lock (cerrojo)
        {
            // Si la cola está llena, el productor espera hasta que se libere un hueco
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo);

            datos[sigEnt] = x;
            sigEnt = (sigEnt + 1) % datos.Length; // Avanza de forma circular
            ocupados++;

            // (1) Despierta a los consumidores que puedan estar esperando datos
            Monitor.PulseAll(cerrojo);
        }
    }

    public int Extraer()
    {
        lock (cerrojo)
        {
            // (2) Si la cola está vacía (0 elementos), el consumidor espera
            while (ocupados == 0)
                Monitor.Wait(cerrojo);

            int x = datos[sigSal];
            // (3) Avanza el índice de salida 1 posición de forma circular
            sigSal = (sigSal + 1) % datos.Length;
            // (4) Resta 1 al contador porque se ha sacado un elemento
            ocupados--;

            // Despierta al productor por si estaba esperando a que hubiera sitio
            Monitor.PulseAll(cerrojo);
            return x;
        }
    }
}

class Ej7
{
    static void Main()
    {
        // Creamos el buffer con capacidad para 3 enteros
        Cola buffer = new Cola(3);
        long[] suma = new long[2];

        // Productor: genera los números del 0 al 19 (20 números en total)
        Thread prod = new Thread(() =>
        {
            for (int v = 0; v < 20; v++)
                buffer.Almacenar(v);
        });

        // Dos consumidores: cada uno extrae 10 números y los suma a su contador
        Thread[] cons = new Thread[2];
        for (int k = 0; k < 2; k++)
        {
            int id = k;
            cons[k] = new Thread(() =>
            {
                for (int n = 0; n < 10; n++)
                    suma[id] += buffer.Extraer();
            });
        }

        // Arrancamos productor y consumidores
        prod.Start();
        foreach (Thread c in cons)
            c.Start();

        // Esperamos a que todos terminen
        prod.Join();
        foreach (Thread c in cons)
            c.Join();

        Console.WriteLine($"Consumidor 0: {suma[0]}  Consumidor 1: {suma[1]}  Total: {suma[0] + suma[1]}");
    }
}