using System;
using System.IO;        // Necesario para leer archivos (opcional)
using System.Threading; // Necesario para usar Thread y Monitor

// 1. Representa los datos de una transferencia.
//    (Cuando enviemos un 'null' por el buffer, significará "fin de trabajo".)
class Transaccion
{
    public int Origen { get; }    // Índice de la cuenta de la que sale el dinero (0..4)
    public int Destino { get; }   // Índice de la cuenta que recibe el dinero (0..4)
    public int Cantidad { get; }  // Cantidad a transferir en euros

    // Constructor: inicializa los datos de la transferencia
    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
    }
}

// 2. Representa una cuenta bancaria individual
class CuentaBancaria
{
    // Saldo actual de la cuenta (solo modificable mediante Ingreso y Reintegro)
    public int Saldo { get; private set; }

    public CuentaBancaria(int saldoInicial)
    {
        Saldo = saldoInicial;
    }

    // Suma dinero a la cuenta
    public void Ingreso(int cant)
    {
        Saldo += cant;
    }

    // Resta dinero de la cuenta
    public void Reintegro(int cant)
    {
        Saldo -= cant;
    }
}

// 3. Gestiona todas las cuentas y asegura que las transferencias sean indivisibles
class Banco
{
    private readonly CuentaBancaria[] cuentas;       // Array con las 5 cuentas
    private readonly object cerrojo = new object();  // Cerrojo único para todo el banco

    public int Aplicadas { get; private set; }       // Contador de transferencias exitosas
    public int Rechazadas { get; private set; }      // Contador de transferencias sin saldo

    // Constructor: crea 'numCuentas' cuentas, todas con 'saldoInicial' euros
    public Banco(int numCuentas, int saldoInicial)
    {
        cuentas = new CuentaBancaria[numCuentas];
        for (int i = 0; i < numCuentas; i++)
            cuentas[i] = new CuentaBancaria(saldoInicial);
    }

    // Realiza la transferencia de forma atómica (indivisible) gracias al lock
    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            // Comprobamos si la cuenta de origen tiene suficiente saldo
            if (cuentas[t.Origen].Saldo >= t.Cantidad)
            {
                cuentas[t.Origen].Reintegro(t.Cantidad); // Saca dinero de origen
                cuentas[t.Destino].Ingreso(t.Cantidad);  // Mete dinero en destino
                Aplicadas++;                             // Suma 1 a las aplicadas
            }
            else
            {
                // Si no hay saldo suficiente, no tocamos las cuentas y la contamos como rechazada
                Rechazadas++;
            }
        }
    }

    // Muestra el saldo final de cada cuenta y comprueba que la suma siga siendo 5000€
    public void MostrarSaldos()
    {
        lock (cerrojo)
        {
            int total = 0;
            for (int i = 0; i < cuentas.Length; i++)
            {
                Console.WriteLine($"Cuenta {i}: {cuentas[i].Saldo}€");
                total += cuentas[i].Saldo;
            }
            Console.WriteLine($"Suma total de saldos: {total}€ (esperado 5000€)");
            Console.WriteLine($"Transferencias aplicadas: {Aplicadas} | rechazadas: {Rechazadas} | total: {Aplicadas + Rechazadas}");
        }
    }
}

// 4. Cola circular monitorizada (productor-consumidor) reutilizada del Ej7
class BufferTransacciones
{
    private readonly Transaccion?[] datos;          // Array circular (admite null para la señal de fin)
    private int sigEnt;                             // Próxima posición libre donde escribir
    private int sigSal;                             // Próxima posición de donde leer
    private int ocupados;                           // Cuántas transacciones hay ahora en el buffer
    private readonly object cerrojo = new object(); // Monitor para exclusión mutua y Wait/PulseAll

    public BufferTransacciones(int tam)
    {
        datos = new Transaccion?[tam];
    }

    // Método que usa el Lector (productor) para meter una transferencia en la cola
    public void Almacenar(Transaccion? t)
    {
        lock (cerrojo)
        {
            // Si el buffer está lleno, el lector espera hasta que un trabajador saque algo
            while (ocupados == datos.Length)
                Monitor.Wait(cerrojo);

            datos[sigEnt] = t;                      // Guardamos la transferencia
            sigEnt = (sigEnt + 1) % datos.Length;   // Avanzamos el índice circularmente
            ocupados++;                             // Hay un elemento más en la cola

            // Avisamos a los trabajadores que puedan estar dormidos esperando datos
            Monitor.PulseAll(cerrojo);
        }
    }

    // Método que usan los Trabajadores (consumidores) para sacar una transferencia de la cola
    public Transaccion? Extraer()
    {
        lock (cerrojo)
        {
            // Si el buffer está vacío, el trabajador espera hasta que el lector meta algo
            while (ocupados == 0)
                Monitor.Wait(cerrojo);

            Transaccion? t = datos[sigSal];         // Sacamos la siguiente transferencia
            sigSal = (sigSal + 1) % datos.Length;   // Avanzamos el índice circularmente
            ocupados--;                             // Hay un elemento menos en la cola

            // Avisamos al lector por si estaba esperando a que hubiera un hueco libre
            Monitor.PulseAll(cerrojo);
            return t;
        }
    }
}

class Ej9
{
    const int NUM_CUENTAS = 5;
    const int SALDO_INICIAL = 1000;
    const int TOTAL_TRANSFERENCIAS = 200;
    const int NUM_TRABAJADORES = 3;

    static void Main()
    {
        // Creamos el banco (5 cuentas de 1000€) y el buffer (10 huecos)
        Banco banco = new Banco(NUM_CUENTAS, SALDO_INICIAL);
        BufferTransacciones buffer = new BufferTransacciones(10);

        // --- VERSIÓN ORIGINAL (COMENTADA): genera 200 transferencias aleatorias ---
        // Thread lector = new Thread(() =>
        // {
        //     Random rnd = new Random();
        //
        //     for (int i = 0; i < TOTAL_TRANSFERENCIAS; i++)
        //     {
        //         int origen = rnd.Next(NUM_CUENTAS); // Cuenta origen al azar (0..4)
        //         int destino;
        //         // Elegimos cuenta destino asegurándonos de que sea distinta a la de origen
        //         do
        //         {
        //             destino = rnd.Next(NUM_CUENTAS);
        //         } while (destino == origen);
        //
        //         int cantidad = rnd.Next(1, 601); // Cantidad aleatoria entre 1 y 600 euros
        //
        //         // Guardamos la transferencia en el buffer
        //         buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        //     }
        //
        //     // Cuando acaba de generar las 200, mete un 'null' por cada trabajador (3 en total)
        //     for (int i = 0; i < NUM_TRABAJADORES; i++)
        //     {
        //         buffer.Almacenar(null);
        //     }
        // });

        // --- VERSIÓN OPCIONAL (ACTIVA): lee las transferencias desde "transferencias.txt" ---
        Thread lector = new Thread(() =>
        {
            string ruta = "transferencias.txt";

            // Comprobamos si el archivo existe antes de intentar leerlo
            if (File.Exists(ruta))
            {
                // Leemos el archivo línea por línea
                foreach (string linea in File.ReadLines(ruta))
                {
                    // Ignoramos líneas vacías o espacios
                    if (string.IsNullOrWhiteSpace(linea)) continue;

                    // Separamos por comas: partes[0] = origen, partes[1] = destino, partes[2] = cantidad
                    string[] partes = linea.Split(',');
                    if (partes.Length == 3 &&
                        int.TryParse(partes[0], out int origen) &&
                        int.TryParse(partes[1], out int destino) &&
                        int.TryParse(partes[2], out int cantidad))
                    {
                        buffer.Almacenar(new Transaccion(origen, destino, cantidad));
                    }
                }
            }
            else
            {
                Console.WriteLine($"Error: No se encontró el archivo {ruta}");
            }

            // Cuando termina de leer el archivo, mete un 'null' por cada trabajador (3)
            // para avisarles de que no hay más trabajo y que terminen solos
            for (int i = 0; i < NUM_TRABAJADORES; i++)
            {
                buffer.Almacenar(null);
            }
        });

        // Array con los 3 hilos TRABAJADORES
        Thread[] trabajadores = new Thread[NUM_TRABAJADORES];
        for (int k = 0; k < NUM_TRABAJADORES; k++)
        {
            trabajadores[k] = new Thread(() =>
            {
                // Bucle infinito hasta que extraiga la señal de fin (null)
                while (true)
                {
                    Transaccion? t = buffer.Extraer();
                    if (t == null) break; // Si es null, sale del bucle y el hilo termina

                    // Ejecuta la transferencia en el banco
                    banco.Transferir(t);
                }
            });
        }

        // Arrancamos el lector y los 3 trabajadores
        lector.Start();
        foreach (Thread tr in trabajadores)
            tr.Start();

        // Main espera a que terminen todos antes de imprimir los saldos
        lector.Join();
        foreach (Thread tr in trabajadores)
            tr.Join();

        // Imprime el resultado final y comprueba las autocomprobaciones
        banco.MostrarSaldos();
    }
}