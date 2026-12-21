using System;
using System.Threading; // Importa las clases necesarias para trabajar con hilos (Thread)

class Saludo
{
    // Campo privado y de solo lectura que guarda el nombre de la persona
    private readonly string nombre;

    // Constructor: recibe el nombre y lo asigna al campo de la clase
    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    // Método que ejecutará el hilo de forma concurrente
    public void Run()
    {
        // Bucle que se repite 3 veces (del 1 al 3)
        for (int i = 1; i <= 3; i++)
        {
            // Imprime el nombre y el número de vuelta actual
            Console.WriteLine($"{nombre}: {i}");

            // Pausa el hilo actual durante 100 milisegundos, cediendo la CPU a otros hilos
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        // Creamos dos objetos Saludo independientes (uno para Ana y otro para Beto)
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");

        // Creamos dos hilos (Thread) y le indicamos a cada uno qué método debe ejecutar
        Thread t1 = new Thread(a.Run);
        Thread t2 = new Thread(b.Run);

        // Arrancamos los dos hilos para que trabajen a la vez (de forma concurrente)
        t1.Start();
        t2.Start();

        // Main espera aquí a que t1 y t2 terminen su ejecución antes de seguir adelante
        t1.Join();
        t2.Join();

        // Gracias a los Join() anteriores, este mensaje siempre saldrá el último
        Console.WriteLine("Fin de Main");
    }
}