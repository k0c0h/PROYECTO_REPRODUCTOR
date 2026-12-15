using System;
using System.IO;

namespace PROYECTO_REPRODUCTOR.Modelos
{
    public sealed class Cancion
    {
        public string RutaArchivo { get; }
        public string Titulo { get; }
        public string Artista { get; set; }
        public TimeSpan Duracion { get; set; }

        public Cancion(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException(
                    "La ruta del archivo no puede estar vacía.",
                    nameof(rutaArchivo));

            RutaArchivo = rutaArchivo;
            Titulo = Path.GetFileNameWithoutExtension(rutaArchivo);
            Artista = "Archivo local";
        }

        public override string ToString()
        {
            return string.IsNullOrWhiteSpace(Artista)
                ? Titulo
                : Titulo + " - " + Artista;
        }
    }
}
