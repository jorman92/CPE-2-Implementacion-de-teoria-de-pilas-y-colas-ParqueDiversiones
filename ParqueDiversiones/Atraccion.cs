namespace ParqueDiversiones
{
    /// <summary>
    /// Representa una atracción del parque de diversiones.
    /// Gestiona la cola de espera y la asignación de asientos.
    /// </summary>
    public class Atraccion
    {
        public string Nombre { get; set; }
        public int CapacidadAsientos { get; set; }
        private Cola<Persona> _colaEspera;
        private List<Persona> _historialPasajeros;
        private int _ticketActual;
        private DateTime _horaApertura;

        public Atraccion(string nombre, int capacidadAsientos)
        {
            Nombre = nombre;
            CapacidadAsientos = capacidadAsientos;
            _colaEspera = new Cola<Persona>();
            _historialPasajeros = new List<Persona>();
            _ticketActual = 0;
            _horaApertura = DateTime.Now;
        }

        /// <summary>
        /// Agrega una persona a la cola de espera.
        /// </summary>
        public bool AgregarAPila(Persona persona)
        {
            try
            {
                _ticketActual++;
                persona.NumeroTicket = _ticketActual;
                _colaEspera.Encolar(persona);
                return true;
            }
            catch (InvalidOperationException)
            {
                _ticketActual--;
                return false;
            }
        }

        /// <summary>
        /// Permite que un grupo de personas suba a la atracción.
        /// </summary>
        public List<Persona> SubirAAtraccion(int cantidad)
        {
            List<Persona> pasajeros = new List<Persona>();
            int limite = Math.Min(cantidad, Math.Min(CapacidadAsientos, _colaEspera.Tamano));

            for (int i = 0; i < limite; i++)
            {
                Persona persona = _colaEspera.Desencolar();
                _historialPasajeros.Add(persona);
                pasajeros.Add(persona);
            }
            return pasajeros;
        }

        /// <summary>
        /// Retorna la cantidad de personas en espera.
        /// </summary>
        public int PersonasEnEspera => _colaEspera.Tamano;

        /// <summary>
        /// Retorna el estado actual de la cola de espera.
        /// </summary>
        public List<Persona> VerColaEspera() => _colaEspera.ObtenerTodos();

        /// <summary>
        /// Retorna el historial de personas que han subido.
        /// </summary>
        public List<Persona> VerHistorial() => new List<Persona>(_historialPasajeros);

        /// <summary>
        /// Muestra un reporte completo del estado de la atracción.
        /// </summary>
        public void MostrarReporte()
        {
            Console.WriteLine($"\n╔════════════════════════════════════════════════════════════╗");
            Console.WriteLine($"║             REPORTE DE ATRACCIÓN: {Nombre,-35} ║");
            Console.WriteLine($"╠════════════════════════════════════════════════════════════╣");
            Console.WriteLine($"║ Capacidad de asientos: {CapacidadAsientos,-37} ║");
            Console.WriteLine($"║ Personas en espera: {PersonasEnEspera,-39} ║");
            Console.WriteLine($"║ Total atendidos (historial): {_historialPasajeros.Count,-32} ║");
            Console.WriteLine($"╚════════════════════════════════════════════════════════════╝");
        }

        /// <summary>
        /// Muestra la cola de espera actual.
        /// </summary>
        public void MostrarColaEspera()
        {
            Console.WriteLine($"\n── Cola de Espera: {Nombre} ({PersonasEnEspera} personas) ──");
            if (_colaEspera.EstaVacia())
            {
                Console.WriteLine("   [Cola vacía]");
                return;
            }
            List<Persona> cola = VerColaEspera();
            for (int i = 0; i < cola.Count; i++)
            {
                Console.WriteLine($"   {i + 1}. {cola[i]}");
            }
        }

        /// <summary>
        /// Muestra el historial de pasajeros.
        /// </summary>
        public void MostrarHistorial()
        {
            Console.WriteLine($"\n── Historial de Pasajeros: {Nombre} ({_historialPasajeros.Count} personas) ──");
            if (_historialPasajeros.Count == 0)
            {
                Console.WriteLine("   [Sin pasajeros atendidos]");
                return;
            }
            for (int i = 0; i < _historialPasajeros.Count; i++)
            {
                Console.WriteLine($"   {i + 1}. {_historialPasajeros[i]}");
            }
        }

        /// <summary>
        /// Verifica si todos los asientos han sido vendidos.
        /// </summary>
        public bool AsientosCompletos => PersonasEnEspera >= 30;
    }
}