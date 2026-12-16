using System;
using PROYECTO_REPRODUCTOR.Modelos;
using PROYECTO_REPRODUCTOR.Servicios;
using PROYECTO_REPRODUCTOR.Vista;

namespace PROYECTO_REPRODUCTOR.Controladores
{
    public sealed class ControladorReproductor : IDisposable
    {
        private readonly IMotorAudio motor;
        private readonly ListaReproduccion lista;
        private readonly IVistaReproduccion vista;
        private bool detencionManual;
        private Cancion cancionCargada;

        public ListaReproduccion Lista => lista;
        public IMotorAudio Motor => motor;

        public event EventHandler<float[]> FrecuenciasCalculadas;
        public event EventHandler<float[]> FormaOndaCalculada;
        public event EventHandler<float> NivelCalculado;
        public event EventHandler<Exception> ErrorAudio;

        public ControladorReproductor(
            IMotorAudio motor,
            IVistaReproduccion vista)
        {
            this.motor = motor ??
                throw new ArgumentNullException(nameof(motor));
            this.vista = vista ??
                throw new ArgumentNullException(nameof(vista));

            lista = new ListaReproduccion();

            motor.ReproduccionDetenida +=
                Motor_ReproduccionDetenida;

            motor.PosicionActualizada +=
                Motor_PosicionActualizada;

            motor.FrecuenciasCalculadas +=
                Motor_FrecuenciasCalculadas;

            motor.FormaOndaCalculada +=
                Motor_FormaOndaCalculada;

            motor.NivelMuestraCalculado +=
                Motor_NivelMuestraCalculado;

            motor.ErrorReproduccion +=
                Motor_ErrorReproduccion;
        }

        public void CargarArchivos(string[] rutas)
        {
            if (rutas == null || rutas.Length == 0)
                return;

            foreach (string ruta in rutas)
            {
                try
                {
                    lista.Agregar(new Cancion(ruta));
                }
                catch (Exception ex)
                {
                    ErrorAudio?.Invoke(this, ex);
                }
            }

            vista.MostrarCanciones(lista.Canciones);

            if (lista.Actual != null &&
                !ReferenceEquals(lista.Actual, cancionCargada))
            {
                Seleccionar(lista.IndiceActual);
            }
        }

        public void Seleccionar(int indice)
        {
            Cancion cancion = lista.ObtenerEn(indice);

            if (cancion != null)
                CargarCancion(cancion);
        }

        public void Eliminar(Cancion cancion)
        {
            if (cancion == null)
                return;

            int indice = -1;

            for (int i = 0; i < lista.Canciones.Count; i++)
            {
                if (ReferenceEquals(lista.Canciones[i], cancion))
                {
                    indice = i;
                    break;
                }
            }

            if (indice < 0)
                return;

            bool eraActual = indice == lista.IndiceActual;
            bool estabaReproduciendo =
                motor.EstaReproduciendo;

            if (lista.Eliminar(indice) == null)
                return;

            vista.MostrarCanciones(lista.Canciones);
            if (!eraActual)
            {
                vista.MostrarCancionActual(lista.Actual);
                ActualizarEstado();
                return;
            }

            detencionManual = true;

            try
            {
                Cancion siguiente = lista.Actual;

                if (siguiente == null)
                {
                    motor.Detener();
                    cancionCargada = null;
                    vista.MostrarCancionActual(null);
                    vista.MostrarTiempo(TimeSpan.Zero, TimeSpan.Zero);
                }
                else
                {
                    CargarCancion(siguiente);

                    if (estabaReproduciendo &&
                        ReferenceEquals(
                            cancionCargada,
                            siguiente))
                    {
                        motor.Reproducir();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorAudio?.Invoke(this, ex);
            }
            finally
            {
                detencionManual = false;
            }
            ActualizarEstado();
        }

        public void Reproducir()
        {
            try
            {
                detencionManual = false;

                if (lista.Actual == null)
                    throw new InvalidOperationException(
                        "Carga una o varias canciones para comenzar.");

                if (motor.TiempoTotal == TimeSpan.Zero)
                    CargarCancion(lista.Actual);

                motor.Reproducir();
                ActualizarEstado();
            }
            catch (Exception ex)
            {
                ErrorAudio?.Invoke(this, ex);
            }
        }

        public void Pausar()
        {
            try
            {
                motor.Pausar();
                ActualizarEstado();
            }
            catch (Exception ex)
            {
                ErrorAudio?.Invoke(this, ex);
            }
        }

        public void Detener()
        {
            try
            {
                detencionManual = true;
                motor.Detener();
                vista.MostrarTiempo(TimeSpan.Zero, motor.TiempoTotal);
                ActualizarEstado();
            }
            catch (Exception ex)
            {
                ErrorAudio?.Invoke(this, ex);
            }
            finally
            {
                detencionManual = false;
            }
        }

        public void Anterior()
        {
            CambiarCancionYConservarReproduccion(
                lista.Anterior());
        }

        public void Siguiente()
        {
            CambiarCancionYConservarReproduccion(
                lista.Siguiente());
        }

        public void CambiarVolumen(int porcentaje)
        {
            porcentaje =
                Math.Max(0, Math.Min(100, porcentaje));

            motor.Volumen = porcentaje / 100f;
            vista.ActualizarVolumen(porcentaje);
        }

        public void CambiarPosicion(int porcentaje)
        {
            if (motor.TiempoTotal.TotalSeconds <= 0)
                return;

            porcentaje =
                Math.Max(0, Math.Min(100, porcentaje));

            motor.Buscar(
                TimeSpan.FromSeconds(
                    motor.TiempoTotal.TotalSeconds
                    * porcentaje
                    / 100.0));
        }

        private void CambiarCancionYConservarReproduccion(
            Cancion cancion)
        {
            if (cancion == null)
                return;

            bool estabaReproduciendo =
                motor.EstaReproduciendo;

            CargarCancion(cancion);

            if (estabaReproduciendo)
                motor.Reproducir();

            ActualizarEstado();
        }

        private void CargarCancion(Cancion cancion)
        {
            if (cancion == null)
                return;

            cancionCargada = null;

            try
            {
                motor.Abrir(cancion.RutaArchivo);
                cancion.Duracion = motor.TiempoTotal;
                cancionCargada = cancion;
                vista.MostrarCancionActual(cancion);
                vista.MostrarTiempo(TimeSpan.Zero, motor.TiempoTotal);
                ActualizarEstado();
            }
            catch (Exception ex)
            {
                ErrorAudio?.Invoke(this, ex);
            }
        }

        private void Motor_PosicionActualizada(
            object sender,
            EventArgs e)
        {
            vista.MostrarTiempo(motor.TiempoActual, motor.TiempoTotal);
        }

        private void Motor_ReproduccionDetenida(
            object sender,
            EventArgs e)
        {
            if (!detencionManual && !motor.EstaPausado)
                Siguiente();

            detencionManual = false;
            ActualizarEstado();
        }

        private void Motor_ErrorReproduccion(
            object sender,
            Exception ex)
        {
            ErrorAudio?.Invoke(this, ex);
        }

        private void ActualizarEstado()
        {
            vista.ActualizarEstado(
                motor.EstaReproduciendo,
                motor.EstaPausado,
                lista.Actual != null);
        }

        private void Motor_FrecuenciasCalculadas(
            object sender,
            float[] frecuencias)
        {
            FrecuenciasCalculadas?.Invoke(
                this,
                frecuencias);
        }

        private void Motor_FormaOndaCalculada(
            object sender,
            float[] formaOnda)
        {
            FormaOndaCalculada?.Invoke(
                this,
                formaOnda);
        }

        private void Motor_NivelMuestraCalculado(
            object sender,
            float nivel)
        {
            NivelCalculado?.Invoke(this, nivel);
        }

        public void Dispose()
        {
            motor.ReproduccionDetenida -=
                Motor_ReproduccionDetenida;

            motor.PosicionActualizada -=
                Motor_PosicionActualizada;

            motor.FrecuenciasCalculadas -=
                Motor_FrecuenciasCalculadas;

            motor.FormaOndaCalculada -=
                Motor_FormaOndaCalculada;

            motor.NivelMuestraCalculado -=
                Motor_NivelMuestraCalculado;

            motor.ErrorReproduccion -=
                Motor_ErrorReproduccion;

            motor.Dispose();
        }
    }
}
