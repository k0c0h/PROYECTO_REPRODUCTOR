using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PROYECTO_REPRODUCTOR.Modelos;

namespace PROYECTO_REPRODUCTOR.Vista
{
    public partial class FrmPrincipal
    {
        public void MostrarCanciones(IReadOnlyList<Cancion> nuevasCanciones)
        {
            EjecutarEnVista(delegate
            {
                canciones = nuevasCanciones ?? new List<Cancion>();
                ActualizarCancionesVisibles();
            });
        }

        public void MostrarCancionActual(Cancion cancion)
        {
            EjecutarEnVista(delegate
            {
                etiquetaCancionActual.Text = cancion == null
                    ? "No hay canción cargada"
                    : cancion.Titulo;

                actualizandoLista = true;
                try
                {
                    listaCanciones.SelectedIndex = -1;
                    if (cancion != null)
                    {
                        for (int i = 0; i < listaCanciones.Items.Count; i++)
                        {
                            if (ReferenceEquals(listaCanciones.Items[i], cancion))
                            {
                                listaCanciones.SelectedIndex = i;
                                break;
                            }
                        }
                    }
                }
                finally
                {
                    actualizandoLista = false;
                }
                botonEliminarCancion.Enabled = listaCanciones.SelectedItem != null;
            });
        }

        public void MostrarTiempo(TimeSpan actual, TimeSpan total)
        {
            EjecutarEnVista(delegate
            {
                etiquetaTiempo.Text = FormatearTiempo(actual) + " / " + FormatearTiempo(total);
                barraPosicion.Value = total.TotalSeconds > 0
                    ? Math.Max(0, Math.Min(100,
                        (int)(actual.TotalSeconds * 100 / total.TotalSeconds)))
                    : 0;
            });
        }

        public void ActualizarEstado(bool reproduciendo, bool pausado, bool hayCancion)
        {
            EjecutarEnVista(delegate
            {
                botonReproducir.Enabled = hayCancion && !reproduciendo;
                botonPausar.Enabled = reproduciendo;
                botonDetener.Enabled = hayCancion && (reproduciendo || pausado);
                botonAnterior.Enabled = hayCancion;
                botonSiguiente.Enabled = hayCancion;
                barraPosicion.Enabled = hayCancion;
            });
        }

        public void ActualizarVolumen(int porcentaje)
        {
            EjecutarEnVista(delegate
            {
                barraVolumen.Value = Math.Max(
                    barraVolumen.Minimum,
                    Math.Min(barraVolumen.Maximum, porcentaje));
            });
        }

        public void MostrarError(string titulo, string mensaje)
        {
            EjecutarEnVista(delegate
            {
                MessageBox.Show(this, mensaje, titulo,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            });
        }

        private void EjecutarEnVista(Action accion)
        {
            if (IsDisposed || Disposing)
                return;
            if (InvokeRequired)
                BeginInvoke(accion);
            else
                accion();
        }

        private static string FormatearTiempo(TimeSpan tiempo)
        {
            return tiempo.Hours > 0
                ? tiempo.ToString(@"hh\:mm\:ss")
                : tiempo.ToString(@"mm\:ss");
        }
    }
}
