using System;
using System.Threading;

class Cuenta
{
    private int saldo;
    // Objeto privado que usaremos como cerrojo (monitor) para proteger el saldo
    private readonly object cerrojo = new object();

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    // Propiedad segura: bloqueamos el cerrojo también al leer el saldo
    public int Saldo
    {
        get
        {
            lock (cerrojo)
            {
                return saldo;
            }
        }
    }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"Ingreso de {cantidad}€. Saldo actual: {saldo}€");

            // Avisa a todos los hilos que estén esperando en Monitor.Wait
            // de que el saldo ha cambiado y vuelvan a comprobar si ya pueden retirar
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            // Mientras no haya saldo suficiente, liberamos el cerrojo y esperamos
            while (saldo < cantidad)
            {
                Console.WriteLine($"Saldo insuficiente ({saldo}€) para retirar {cantidad}€. Esperando...");
                Monitor.Wait(cerrojo);
            }

            saldo -= cantidad;
            Console.WriteLine($"Retirada de {cantidad}€. Saldo actual: {saldo}€");
        }
    }
}

class Ej6
{
    static void Main()
    {
        // Prueba de la Parte B: cuenta con saldo inicial 0
        Cuenta c = new Cuenta(0);

        // Hilo que intenta retirar 50€ (se quedará esperando hasta que haya saldo)
        Thread ret = new Thread(() => c.Retirar(50));

        // Hilo que hace 5 ingresos de 10€ cada uno, esperando 100 ms entre ellos
        Thread ing = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                Thread.Sleep(100);
                c.Ingresar(10);
            }
        });

        ret.Start();
        ing.Start();

        ret.Join();
        ing.Join();

        Console.WriteLine($"Saldo final: {c.Saldo}€ (esperado 0€)");
    }
}
