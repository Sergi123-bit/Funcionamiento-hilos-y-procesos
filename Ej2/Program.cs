using System;
using System.Threading; // Necesario para trabajar con hilos (Thread)

class Ej2
{
    static void Main()
    {
        // Creamos dos hilos que ejecutarán EL MISMO método (ImprimirNumeros).
        // A cada hilo le asignamos un nombre distinto con la propiedad Name.
        Thread pares = new Thread(ImprimirNumeros) { Name = "pares" };
        Thread impares = new Thread(ImprimirNumeros) { Name = "impares" };

        // Arrancamos los dos hilos para que trabajen de forma concurrente
        pares.Start();
        impares.Start();

        // Main espera a que terminen ambos hilos antes de continuar
        pares.Join();
        impares.Join();

        // Esto solo se imprimirá cuando los dos hilos hayan acabado
        Console.WriteLine("Fin");
    }

    // Método común que comparten ambos hilos (no se duplica el código)
    static void ImprimirNumeros()
    {
        // Comprobamos el nombre del hilo que está ejecutando este método ahora mismo
        // para decidir dónde empieza y dónde termina su bucle
        int inicio = Thread.CurrentThread.Name == "pares" ? 0 : 1;
        int limite = Thread.CurrentThread.Name == "pares" ? 10 : 9;

        // Recorremos de 2 en 2 (0, 2, 4... para pares | 1, 3, 5... para impares)
        for (int i = inicio; i <= limite; i += 2)
        {
            // Imprimimos el nombre del hilo actual y el número
            Console.WriteLine($"{Thread.CurrentThread.Name}: {i}");

            // Pausamos el hilo actual 100 milisegundos (cede el turno a otros hilos)
            Thread.Sleep(100);
        }
    }
}