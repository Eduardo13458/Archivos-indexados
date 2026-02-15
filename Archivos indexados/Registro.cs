namespace Archivos_indexados
{
    [Serializable]
    public class Registro
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public string Apellido { get; set; } = "";
        public int Edad { get; set; }
        public string Ciudad { get; set; } = "";
        public bool Activo { get; set; }

        public Registro() { }

        public Registro(int id, string nombre, string apellido, int edad, string ciudad, bool activo)
        {
            Id = id;
            Nombre = nombre;
            Apellido = apellido;
            Edad = edad;
            Ciudad = ciudad;
            Activo = activo;
        }

        public override string ToString()
        {
            return $"{Id}|{Nombre}|{Apellido}|{Edad}|{Ciudad}|{Activo}";
        }

        public static Registro FromString(string linea)
        {
            var partes = linea.Split('|');
            if (partes.Length == 6)
            {
                return new Registro
                {
                    Id = int.Parse(partes[0]),
                    Nombre = partes[1],
                    Apellido = partes[2],
                    Edad = int.Parse(partes[3]),
                    Ciudad = partes[4],
                    Activo = bool.Parse(partes[5])
                };
            }
            return new Registro();
        }
    }
}
