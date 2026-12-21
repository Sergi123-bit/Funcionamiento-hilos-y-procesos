using System;
using System.Threading;

class Contador
{
    // Campo público (no propiedad automática) para poder usar Interlocked.Increment(ref Valor)
    public int Valor;

    // Objeto privado que usaremos como cerrojo para la exclusión mutua con lock
    private readonly object cerrojo = new object();

    public void Incrementar()
    {
        // --- VERSIÓN 1: Sin protección (Condición de carrera) ---
        // Se pierden incrementos porque Valor++ no es atómico (leer, sumar, escribir).
         //Valor++;

        // --- VERSIÓN 2: Corregida con lock ---
        // Solo un hilo puede entrar en este bloque a la vez.
         lock (cerrojo) { Valor++; }

        // --- VERSIÓN 3: Corregida con Interlocked ---
        // Operación atómica a nivel de CPU sin necesidad de crear un cerrojo.
        // Interlocked.Increment(ref Valor);
    }
}

class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    static void Main()
    {
        Contador c = new Contador();
        Thread[] t = new Thread[HILOS];

        // Creamos y arrancamos 4 hilos; cada uno incrementa 100.000 veces
        for (int i = 0; i < HILOS; i++)
        {
            t[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    c.Incrementar();
            });
            t[i].Start();
        }

        // Esperamos a que los 4 hilos terminen antes de mostrar el resultado
        foreach (Thread h in t)
            h.Join();

        Console.WriteLine($"Esperado: {HILOS * VUELTAS}  Obtenido: {c.Valor}");
    }
}