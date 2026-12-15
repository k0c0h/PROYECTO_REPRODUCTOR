using System;

namespace PROYECTO_REPRODUCTOR.Servicios
{
    public interface IMotorAudio : IDisposable
    {
        void Abrir(string rutaArchivo);
        void Reproducir();
        void Pausar();
        void Detener();
        void Buscar(TimeSpan posicion);

        float Volumen { get; set; }
        TimeSpan TiempoActual { get; }
        TimeSpan TiempoTotal { get; }
        bool EstaReproduciendo { get; }
        bool EstaPausado { get; }
        bool DetencionManual { get; set; }

        event EventHandler ReproduccionDetenida;
        event EventHandler<Exception> ErrorReproduccion;
        event EventHandler PosicionActualizada;
        event EventHandler<float> NivelMuestraCalculado;
        event EventHandler<float[]> FrecuenciasCalculadas;
        event EventHandler<float[]> FormaOndaCalculada;
    }
}
