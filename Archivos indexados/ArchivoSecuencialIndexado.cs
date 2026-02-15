namespace Archivos_indexados
{
    public class ArchivoSecuencialIndexado
    {
        private string rutaArchivoDatos = "";
        private string rutaArchivoIndice = "";
        private List<IndiceRegistro> indices = new List<IndiceRegistro>();
        private List<Registro> registros = new List<Registro>();

        public List<IndiceRegistro> Indices => indices;
        public List<Registro> Registros => registros;
        public string RutaArchivo => rutaArchivoDatos;

        public void CrearNuevo(string rutaBase)
        {
            rutaArchivoDatos = rutaBase + ".dat";
            rutaArchivoIndice = rutaBase + ".idx";
            indices.Clear();
            registros.Clear();

            File.WriteAllText(rutaArchivoDatos, "");
            File.WriteAllText(rutaArchivoIndice, "");
        }

        public void Abrir(string rutaBase)
        {
            rutaArchivoDatos = rutaBase + ".dat";
            rutaArchivoIndice = rutaBase + ".idx";
            indices.Clear();
            registros.Clear();

            if (!File.Exists(rutaArchivoDatos) || !File.Exists(rutaArchivoIndice))
            {
                throw new FileNotFoundException("Los archivos de datos o índice no existen.");
            }

            CargarIndice();
            CargarDatos();
        }

        private void CargarIndice()
        {
            if (File.Exists(rutaArchivoIndice))
            {
                var lineas = File.ReadAllLines(rutaArchivoIndice);
                foreach (var linea in lineas)
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                    {
                        indices.Add(IndiceRegistro.FromString(linea));
                    }
                }
            }
        }

        private void CargarDatos()
        {
            if (File.Exists(rutaArchivoDatos))
            {
                var lineas = File.ReadAllLines(rutaArchivoDatos);
                foreach (var linea in lineas)
                {
                    if (!string.IsNullOrWhiteSpace(linea))
                    {
                        registros.Add(Registro.FromString(linea));
                    }
                }
            }
        }

        public void Guardar()
        {
            if (string.IsNullOrEmpty(rutaArchivoDatos))
                return;

            using (StreamWriter swDatos = new StreamWriter(rutaArchivoDatos, false))
            {
                long posicion = 0;
                indices.Clear();

                foreach (var registro in registros.OrderBy(r => r.Id))
                {
                    string lineaDato = registro.ToString();
                    
                    indices.Add(new IndiceRegistro(registro.Id, posicion));
                    
                    swDatos.WriteLine(lineaDato);
                    posicion += lineaDato.Length + Environment.NewLine.Length;
                }
            }

            using (StreamWriter swIndice = new StreamWriter(rutaArchivoIndice, false))
            {
                foreach (var indice in indices.OrderBy(i => i.Clave))
                {
                    swIndice.WriteLine(indice.ToString());
                }
            }
        }

        public void Insertar(Registro registro)
        {
            if (registros.Any(r => r.Id == registro.Id))
            {
                throw new InvalidOperationException($"Ya existe un registro con el ID {registro.Id}");
            }

            registros.Add(registro);
            Guardar();
        }

        public void Modificar(int id, Registro nuevoRegistro)
        {
            var registro = registros.FirstOrDefault(r => r.Id == id);
            if (registro == null)
            {
                throw new InvalidOperationException($"No se encontró el registro con ID {id}");
            }

            registro.Nombre = nuevoRegistro.Nombre;
            registro.Apellido = nuevoRegistro.Apellido;
            registro.Edad = nuevoRegistro.Edad;
            registro.Ciudad = nuevoRegistro.Ciudad;
            registro.Activo = nuevoRegistro.Activo;

            Guardar();
        }

        public void Eliminar(int id)
        {
            var registro = registros.FirstOrDefault(r => r.Id == id);
            if (registro == null)
            {
                throw new InvalidOperationException($"No se encontró el registro con ID {id}");
            }

            registros.Remove(registro);
            Guardar();
        }

        public Registro? Buscar(int id)
        {
            var indice = indices.FirstOrDefault(i => i.Clave == id);
            if (indice == null)
                return null;

            return registros.FirstOrDefault(r => r.Id == id);
        }

        public List<Registro> BuscarPorNombre(string nombre)
        {
            return registros.Where(r => r.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    }
}
