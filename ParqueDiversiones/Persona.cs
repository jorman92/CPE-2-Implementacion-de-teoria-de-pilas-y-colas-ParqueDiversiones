namespace ParqueDiversiones
{
    /// <summary>
    /// Representa una persona en la cola de espera del parque.
    /// </summary>
    public class Persona
    {
        public string Cedula { get; set; }
        public string Nombre { get; set; }
        public int Edad { get; set; }
        public DateTime HoraLlegada { get; set; }
        public int NumeroTicket { get; set; }

        public Persona(string cedula, string nombre, int edad)
        {
            Cedula = cedula;
            Nombre = nombre;
            Edad = edad;
            HoraLlegada = DateTime.Now;
        }

        public override string ToString()
        {
            return $"[{NumeroTicket}] {Nombre} (C.I: {Cedula}, {Edad} años) - Llegada: {HoraLlegada:HH:mm:ss}";
        }
    }
}