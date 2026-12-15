using System;
using System.Windows.Forms;
using NAudio.Wave;

namespace PROYECTO_REPRODUCTOR.Servicios
{
    public sealed class MotorAudioNAudio : IMotorAudio
    {
        private IWavePlayer salida;
        private AudioFileReader lector;
        private AgregadorSenal agregador;
        private readonly Timer temporizador;

        public bool DetencionManual { get; set; }

        public event EventHandler ReproduccionDetenida;
        public event EventHandler<Exception> ErrorReproduccion;
        public event EventHandler PosicionActualizada;
        public event EventHandler<float> NivelMuestraCalculado;
        public event EventHandler<float[]> FrecuenciasCalculadas;
        public event EventHandler<float[]> FormaOndaCalculada;

        public bool EstaReproduciendo =>
            salida != null &&
            salida.PlaybackState == PlaybackState.Playing;

        public bool EstaPausado =>
            salida != null &&
            salida.PlaybackState == PlaybackState.Paused;

        public TimeSpan TiempoActual =>
            lector != null ? lector.CurrentTime : TimeSpan.Zero;

        public TimeSpan TiempoTotal =>
            lector != null ? lector.TotalTime : TimeSpan.Zero;

        public float Volumen
        {
            get { return lector != null ? lector.Volume : 1f; }
            set
            {
                if (lector != null)
                {
                    lector.Volume =
                        Math.Max(0f, Math.Min(1f, value));
                }
            }
        }

        public MotorAudioNAudio()
        {
            temporizador = new Timer { Interval = 200 };

            temporizador.Tick += (sender, e) =>
                PosicionActualizada?.Invoke(
                    this,
                    EventArgs.Empty);
        }

        public void Abrir(string rutaArchivo)
        {
            if (string.IsNullOrWhiteSpace(rutaArchivo))
                throw new ArgumentException(
                    "La ruta del archivo no puede estar vacía.",
                    nameof(rutaArchivo));

            LiberarAudio();

            lector = new AudioFileReader(rutaArchivo);
            agregador = new AgregadorSenal(
                lector.ToSampleProvider());

            agregador.NivelMuestraCalculado +=
                Agregador_NivelMuestraCalculado;

            agregador.FrecuenciasCalculadas +=
                Agregador_FrecuenciasCalculadas;

            agregador.FormaOndaCalculada +=
                Agregador_FormaOndaCalculada;

            salida = new WaveOutEvent();
            salida.Init(agregador);
            salida.PlaybackStopped +=
                Salida_ReproduccionDetenida;

            temporizador.Start();
        }

        public void Reproducir()
        {
            if (salida != null)
                salida.Play();
        }

        public void Pausar()
        {
            if (EstaReproduciendo)
                salida.Pause();
        }

        public void Detener()
        {
            if (salida == null)
                return;

            DetencionManual = true;
            salida.Stop();

            if (lector != null)
                lector.Position = 0;
        }

        public void Buscar(TimeSpan posicion)
        {
            if (lector == null)
                return;

            TimeSpan limite = posicion;

            if (limite < TimeSpan.Zero)
                limite = TimeSpan.Zero;

            if (limite > lector.TotalTime)
                limite = lector.TotalTime;

            lector.CurrentTime = limite;
        }

        private void Agregador_NivelMuestraCalculado(
            object sender,
            float nivel)
        {
            NivelMuestraCalculado?.Invoke(this, nivel);
        }

        private void Agregador_FrecuenciasCalculadas(
            object sender,
            float[] frecuencias)
        {
            FrecuenciasCalculadas?.Invoke(
                this,
                frecuencias);
        }

        private void Agregador_FormaOndaCalculada(
            object sender,
            float[] formaOnda)
        {
            FormaOndaCalculada?.Invoke(
                this,
                formaOnda);
        }

        private void Salida_ReproduccionDetenida(
            object sender,
            StoppedEventArgs e)
        {
            if (e.Exception != null)
            {
                ErrorReproduccion?.Invoke(this, e.Exception);
                DetencionManual = false;
                return;
            }

            if (DetencionManual)
            {
                DetencionManual = false;
                return;
            }

            ReproduccionDetenida?.Invoke(
                this,
                EventArgs.Empty);
        }

        private void LiberarAudio()
        {
            temporizador.Stop();

            if (salida != null)
            {
                salida.PlaybackStopped -=
                    Salida_ReproduccionDetenida;

                salida.Stop();
                salida.Dispose();
                salida = null;
            }

            if (agregador != null)
            {
                agregador.NivelMuestraCalculado -=
                    Agregador_NivelMuestraCalculado;

                agregador.FrecuenciasCalculadas -=
                    Agregador_FrecuenciasCalculadas;

                agregador.FormaOndaCalculada -=
                    Agregador_FormaOndaCalculada;

                agregador = null;
            }

            lector?.Dispose();
            lector = null;
        }

        public void Dispose()
        {
            LiberarAudio();
            temporizador.Dispose();
        }
    }
}
