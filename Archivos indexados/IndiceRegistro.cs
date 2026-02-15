namespace Archivos_indexados
{
    [Serializable]
    public class IndiceRegistro
    {
        public int Clave { get; set; }
        public long Posicion { get; set; }

        public IndiceRegistro() { }

        public IndiceRegistro(int clave, long posicion)
        {
            Clave = clave;
            Posicion = posicion;
        }

        public override string ToString()
        {
            return $"{Clave}|{Posicion}";
        }

        public static IndiceRegistro FromString(string linea)
        {
            var partes = linea.Split('|');
            if (partes.Length == 2)
            {
                return new IndiceRegistro
                {
                    Clave = int.Parse(partes[0]),
                    Posicion = long.Parse(partes[1])
                };
            }
            return new IndiceRegistro();
        }
    }
}
