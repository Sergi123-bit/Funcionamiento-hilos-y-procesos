using System;
using System.Threading;

class Ej4
{
    static void Main()
    {
        // Creamos un hilo cuya tarea será simplemente dormir 500 milisegundos
        Thread t = new Thread(() => Thread.Sleep(500));

        // (1) El hilo se ha creado, pero todavía no se ha llamado a Start()
        Console.WriteLine($"(1) Antes de Start(): {t.ThreadState}");

        // Lanzamos el hilo
        t.Start();

        // (2) Justo después de arrancar, el hilo está en ejecución (o listo para ejecutarse)
        Console.WriteLine($"(2) Justo después de Start(): {t.ThreadState}");

        // Main duerme 100 ms para darle tiempo al hilo 't' a ejecutar su Thread.Sleep(500)
        Thread.Sleep(100);

        // (3) Como 't' está dormido durante 500 ms, ahora mismo está en pausa
        Console.WriteLine($"(3) Tras Sleep(100) en Main: {t.ThreadState}");

        // Main espera aquí a que 't' termine sus 500 ms de sueño y finalice
        t.Join();

        // (4) Una vez que Join() termina, el hilo ya ha acabado su método
        Console.WriteLine($"(4) Tras Join(): {t.ThreadState}");

        // (5) Comprobamos si el hilo sigue "vivo" (solo es True en Running o WaitSleepJoin)
        Console.WriteLine($"(5) IsAlive: {t.IsAlive}");
    }
}