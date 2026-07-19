using System.Diagnostics;

namespace ParqueDiversiones
{
    /// <summary>
    /// Sistema de simulación de cola de espera para atracciones de parque de diversiones.
    /// Implementación de estructura de datos COLA (FIFO - First In, First Out)
    /// </summary>
    class Program
    {
        private static Cola<Persona> colaGeneral = new Cola<Persona>();
        private static List<Persona> historialAtendidos = new List<Persona>();
        private static int contadorTickets = 0;
        private static Stopwatch cronometro = new Stopwatch();

        static void Main(string[] args)
        {
            Console.Clear();
            MostrarEncabezado();

            cronometro.Start();

            EscenarioBasico();
            SimularVentaAsientos();
            MostrarReporteria();

            cronometro.Stop();
            MostrarAnalisisTiempo();

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey(true);
        }

        static void MostrarEncabezado()
        {
            Console.WriteLine("╔══════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║     SISTEMA DE COLA DE ESPERA - PARQUE DE DIVERSIONES          ║");
            Console.WriteLine("║     Asignación de 30 asientos en orden de llegada              ║");
            Console.WriteLine("║     Estructura de Datos: COLA (FIFO)                           ║");
            Console.WriteLine("╚══════════════════════════════════════════════════════════════════╝");
            Console.WriteLine();
        }

        static void EscenarioBasico()
        {
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");
            Console.WriteLine("  ESCENARIO 1: Demostración de Operaciones de Cola");
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");

            Persona persona1 = new Persona("1712345678", "María García", 25);
            Persona persona2 = new Persona("0923456789", "Carlos López", 30);
            Persona persona3 = new Persona("1834567890", "Ana Martínez", 22);
            Persona persona4 = new Persona("0945678901", "Pedro Sánchez", 28);

            Console.WriteLine("\n[Operación ENCOLAR] Agregando personas a la cola...");
            EncolarPersona(persona1);
            EncolarPersona(persona2);
            EncolarPersona(persona3);
            EncolarPersona(persona4);

            Console.WriteLine($"\n→ Personas en cola: {colaGeneral.Tamano}");
            Console.WriteLine($"→ Primera persona en cola: {colaGeneral.VerInicio()}");
            Console.WriteLine($"→ Última persona en cola: {colaGeneral.VerFinal()}");

            MostrarColaActual();

            Console.WriteLine("\n[Operación DESENCOLAR] Atendiendo a la primera persona...");
            Persona atendido = colaGeneral.Desencolar();
            historialAtendidos.Add(atendido);
            Console.WriteLine($"✓ Atendido: {atendido.Nombre}");

            Console.WriteLine($"\n→ Personas restantes en cola: {colaGeneral.Tamano}");
            MostrarColaActual();

            Console.WriteLine("\nPresione cualquier tecla para continuar con el Escenario 2...");
            Console.ReadKey(true);
        }

        static void SimularVentaAsientos()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");
            Console.WriteLine("  ESCENARIO 2: Simulación de Venta de 30 Asientos");
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");

            colaGeneral = new Cola<Persona>();
            historialAtendidos = new List<Persona>();
            contadorTickets = 0;

            Console.WriteLine("\n[SIMULACIÓN] Personas llegando al parque de diversiones...");
            Console.WriteLine("─────────────────────────────────────────────────────────────────");

            string[] nombres = {
                "Luis Rodríguez", "Carmen Torres", "Jorge Ruiz", "Sofia Castro", "Diego Flores",
                "Valentina Herrera", "Andrés Morales", "Gabriela Vargas", "Fernando Ramos", "Lucía Mendoza",
                "Ricardo Peña", "Patricia Jiménez", "Manuel Ortega", "Claudia Guzmán", "Francisco Silva",
                "Isabel Delgado", "Alberto Navarro", "Beatriz Romero", "Raúl Fuentes", "Diana Aguilar",
                "Eugenio Mendoza", "Florencia Soto", "Gustavo Zamora", "Helena Ibáñez", "Ignacio Vega",
                "Julia Wright", "Kevin Chávez", "Laura Bermúdez", "Mario Espinoza", "Natalia Rojas",
                "Óscar Medina", "Paula Ríos", "Quique León", "Rita Wolff", "Sergio Prado"
            };

            for (int i = 0; i < nombres.Length; i++)
            {
                string cedula = $"{1800000000 + i}";
                int edad = 18 + (i % 50);
                Persona persona = new Persona(cedula, nombres[i], edad);
                EncolarPersona(persona);

                if (i < 30)
                {
                    Console.WriteLine($"  ✓ {nombres[i]} recibió boleto #{contadorTickets} y se unió a la cola");
                }
                else
                {
                    Console.WriteLine($"  ✗ {nombres[i]} NO recibió lugar (asientos agotados)");
                }
            }

            Console.WriteLine($"\n─────────────────────────────────────────────────────────────────");
            Console.WriteLine($" Resumen de venta de asientos:");
            Console.WriteLine($"   → Asientos vendidos: 30");
            Console.WriteLine($"   → Personas en cola sin asiento: {colaGeneral.Tamano}");
            Console.WriteLine($"   → Total personas que llegaron: {nombres.Length}");
            Console.WriteLine($"\n→ Estado de la cola: {(colaGeneral.Tamano >= 30 ? "COMPLETA - Todos los asientos vendidos" : "DISPONIBLE")}");

            Console.WriteLine("\nPresione cualquier tecla para ver la reportería...");
            Console.ReadKey(true);
        }

        static void MostrarReporteria()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");
            Console.WriteLine("  ESCENARIO 3: Funcionalidades de Reportería");
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");

            int opcion;
            do
            {
                Console.WriteLine("\n┌──────────────────────────────────────┐");
                Console.WriteLine("│         MENÚ DE REPORTERÍA          │");
                Console.WriteLine("├──────────────────────────────────────┤");
                Console.WriteLine("│  1. Ver cola de espera actual       │");
                Console.WriteLine("│  2. Ver historial de atendidos       │");
                Console.WriteLine("│  3. Ver primer y último de cola     │");
                Console.WriteLine("│  4. Simular atención (desencolar)   │");
                Console.WriteLine("│  5. Reporte completo                │");
                Console.WriteLine("│  6. Salir de reportería              │");
                Console.WriteLine("└──────────────────────────────────────┘");
                Console.Write("\n  Seleccione una opción: ");

                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1: MostrarColaActual(); break;
                        case 2: MostrarHistorial(); break;
                        case 3: VerExtremosCola(); break;
                        case 4: AtenderSiguiente(); break;
                        case 5: MostrarReporteCompleto(); break;
                        case 6: Console.WriteLine("\nSaliendo de reportería..."); break;
                        default: Console.WriteLine("\n✗ Opción no válida."); break;
                    }
                }

                if (opcion != 6 && opcion >= 1 && opcion <= 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey(true);
                }
            } while (opcion != 6);
        }

        static void EncolarPersona(Persona persona)
        {
            if (colaGeneral.Tamano < 30)
            {
                contadorTickets++;
                persona.NumeroTicket = contadorTickets;
                colaGeneral.Encolar(persona);
            }
        }

        static void MostrarColaActual()
        {
            Console.WriteLine($"\n╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║              COLA DE ESPERA ACTUAL                           ║");
            Console.WriteLine($"║              ({colaGeneral.Tamano} personas en espera)                      ║");
            Console.WriteLine($"╚═══════════════════════════════════════════════════════════════╝");

            if (colaGeneral.EstaVacia())
            {
                Console.WriteLine("   [Cola vacía]");
                return;
            }

            List<Persona> cola = colaGeneral.ObtenerTodos();
            for (int i = 0; i < cola.Count; i++)
            {
                Console.WriteLine($"   {i + 1,2}. {cola[i]}");
            }
        }

        static void MostrarHistorial()
        {
            Console.WriteLine($"\n╔═══════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║              HISTORIAL DE ATENDIDOS                          ║");
            Console.WriteLine($"║              ({historialAtendidos.Count} personas atendidas)                    ║");
            Console.WriteLine($"╚═══════════════════════════════════════════════════════════════╝");

            if (historialAtendidos.Count == 0)
            {
                Console.WriteLine("   [Sin personas atendidas aún]");
                return;
            }

            for (int i = 0; i < historialAtendidos.Count; i++)
            {
                Console.WriteLine($"   {i + 1,2}. {historialAtendidos[i]}");
            }
        }

        static void VerExtremosCola()
        {
            Console.WriteLine("\n── Extremos de la Cola ──");
            if (colaGeneral.EstaVacia())
            {
                Console.WriteLine("   [Cola vacía]");
                return;
            }

            Persona primero = colaGeneral.VerInicio();
            Persona ultimo = colaGeneral.VerFinal()!;
            Console.WriteLine($"\n   📍 PRIMERO en cola (será atendido):");
            Console.WriteLine($"      {primero}");
            Console.WriteLine($"\n   📍 ÚLTIMO en cola:");
            Console.WriteLine($"      {ultimo}");
        }

        static void AtenderSiguiente()
        {
            Console.WriteLine("\n── Atendiendo a la siguiente persona ──");
            if (colaGeneral.EstaVacia())
            {
                Console.WriteLine("   [No hay personas en espera]");
                return;
            }

            Persona atendido = colaGeneral.Desencolar();
            historialAtendidos.Add(atendido);
            Console.WriteLine($"   ✓ ATENDIDO: {atendido}");
            Console.WriteLine($"\n   → Personas restantes en cola: {colaGeneral.Tamano}");
            Console.WriteLine($"   → Total atendidos: {historialAtendidos.Count}");
        }

        static void MostrarReporteCompleto()
        {
            Console.WriteLine("\n╔═══════════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    REPORTE COMPLETO DEL SISTEMA               ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════════════════╣");
            Console.WriteLine("║  Atracción: Montaña Rusa 'El Express'                          ║");
            Console.WriteLine("║  Capacidad de asientos: 30                                     ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║  ESTADÍSTICAS DE COLA:                                         ║");
            Console.WriteLine($"║    • Personas en espera: {colaGeneral.Tamano,4}                                  ║");
            Console.WriteLine($"║    • Personas atendidas: {historialAtendidos.Count,4}                               ║");
            Console.WriteLine($"║    • Total tickets emitidos: {contadorTickets,4}                               ║");
            Console.WriteLine("╠═══════════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║  ESTADO: {(colaGeneral.Tamano >= 30 ? "COMPLETO - Todos los asientos vendidos" : "DISPONIBLE"),-57}║"
            );
            Console.WriteLine("╚═══════════════════════════════════════════════════════════════════╝");
        }

        static void MostrarAnalisisTiempo()
        {
            Console.Clear();
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");
            Console.WriteLine("  ANÁLISIS DE TIEMPO DE EJECUCIÓN");
            Console.WriteLine("═══════════════════════════════════════════════════════════════════");

            Console.WriteLine($"\n  ⏱ Tiempo total de ejecución: {cronometro.Elapsed.TotalMilliseconds:F2} ms");

            Console.WriteLine("\n  COMPLEJIDAD ALGORÍTMICA DE LA ESTRUCTURA COLA:");
            Console.WriteLine("  ┌────────────────────┬──────────────┬─────────────────────┐");
            Console.WriteLine("  │ Operación          │ Complejidad  │ Descripción         │");
            Console.WriteLine("  ├────────────────────┼──────────────┼─────────────────────┤");
            Console.WriteLine("  │ Encolar (push)     │    O(1)      │ Agrega al final     │");
            Console.WriteLine("  │ Desencolar (pop)   │    O(n)      │ Elimina del inicio  │");
            Console.WriteLine("  │ Ver frente         │    O(1)      │ Consulta primero    │");
            Console.WriteLine("  │ Ver cola completa  │    O(n)      │ Recorre todos       │");
            Console.WriteLine("  └────────────────────┴──────────────┴─────────────────────┘");

            Console.WriteLine("\n  ✅ JUSTIFICACIÓN DEL USO DE COLA:");
            Console.WriteLine("     • Garantiza atención en orden de llegada (FIFO)");
            Console.WriteLine("     • Tiempo O(1) para agregar personas");
            Console.WriteLine("     • Implementación simple e intuitiva");
            Console.WriteLine("     • Ideal para simular líneas de espera reales");
        }
    }
}
