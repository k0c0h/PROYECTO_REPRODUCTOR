using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using PROYECTO_REPRODUCTOR.Modelos;
using PROYECTO_REPRODUCTOR.Visualizacion;

namespace PROYECTO_REPRODUCTOR.Vista
{
    public partial class FrmPrincipal
    {
        private void BotonCargar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Seleccionar archivos musicales";
                dialogo.Filter = "Archivos de audio|*.mp3;*.wav;*.m4a;*.wma;*.flac";
                dialogo.Multiselect = true;

                if (dialogo.ShowDialog(this) == DialogResult.OK)
                    controlador.CargarArchivos(dialogo.FileNames);
            }
        }

        private void ComboPaleta_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboPaleta.SelectedIndex)
            {
                case 1:
                    renderizador.ColorPrimario = Color.FromArgb(0, 153, 220);
                    renderizador.ColorSecundario = Color.FromArgb(90, 220, 190);
                    break;
                case 2:
                    renderizador.ColorPrimario = Color.FromArgb(30, 170, 105);
                    renderizador.ColorSecundario = Color.FromArgb(105, 210, 190);
                    break;
                default:
                    renderizador.ColorPrimario = Color.FromArgb(255, 70, 130);
                    renderizador.ColorSecundario = Color.FromArgb(104, 92, 255);
                    break;
            }
            panelVisualizacion.Invalidate();
        }

        private void BotonEliminarCancion_Click(object sender, EventArgs e)
        {
            Cancion seleccionada = listaCanciones.SelectedItem as Cancion;
            if (seleccionada != null)
                controlador.Eliminar(seleccionada);
        }

        private void BotonReproducir_Click(object sender, EventArgs e) => controlador.Reproducir();
        private void BotonPausar_Click(object sender, EventArgs e) => controlador.Pausar();
        private void BotonDetener_Click(object sender, EventArgs e) => controlador.Detener();
        private void BotonAnterior_Click(object sender, EventArgs e) => controlador.Anterior();
        private void BotonSiguiente_Click(object sender, EventArgs e) => controlador.Siguiente();

        private void BarraVolumen_Scroll(object sender, EventArgs e)
        {
            controlador.CambiarVolumen(barraVolumen.Value);
        }

        private void BarraPosicion_Scroll(object sender, EventArgs e)
        {
            controlador.CambiarPosicion(barraPosicion.Value);
        }

        private void ListaCanciones_SelectedIndexChanged(object sender, EventArgs e)
        {
            botonEliminarCancion.Enabled = listaCanciones.SelectedItem != null;
            if (actualizandoLista)
                return;

            Cancion seleccionada = listaCanciones.SelectedItem as Cancion;
            if (seleccionada == null)
                return;

            for (int i = 0; i < controlador.Lista.Canciones.Count; i++)
            {
                if (ReferenceEquals(controlador.Lista.Canciones[i], seleccionada))
                {
                    controlador.Seleccionar(i);
                    break;
                }
            }
        }

        private void CajaBusqueda_TextChanged(object sender, EventArgs e)
        {
            if (cajaBusqueda.ForeColor == Color.Gray &&
                cajaBusqueda.Text == "Buscar música local")
                return;

            ActualizarCancionesVisibles();
        }

        private void ActualizarCancionesVisibles()
        {
            string texto = cajaBusqueda.Text.Trim();
            actualizandoLista = true;
            listaCanciones.BeginUpdate();
            try
            {
                listaCanciones.Items.Clear();
                foreach (Cancion cancion in canciones)
                {
                    if (string.IsNullOrEmpty(texto) ||
                        cancion.Titulo.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0 ||
                        cancion.Artista.IndexOf(texto, StringComparison.OrdinalIgnoreCase) >= 0)
                        listaCanciones.Items.Add(cancion);
                }
            }
            finally
            {
                listaCanciones.EndUpdate();
                actualizandoLista = false;
            }
            botonEliminarCancion.Enabled = listaCanciones.SelectedItem != null;
        }

        private void CajaBusqueda_Enter(object sender, EventArgs e)
        {
            if (cajaBusqueda.Text == "Buscar música local")
            {
                cajaBusqueda.Text = string.Empty;
                cajaBusqueda.ForeColor = Color.FromArgb(239, 242, 248);
            }
        }

        private void ComboModo_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (comboModo.SelectedIndex)
            {
                case 1: renderizador.Modo = ModoVisual.FormaDeOnda; break;
                case 2: renderizador.Modo = ModoVisual.FigurasGeometricas; break;
                case 3: renderizador.Modo = ModoVisual.CurvasBezierBSpline; break;
                case 4: renderizador.Modo = ModoVisual.WireframePerspectiva; break;
                default: renderizador.Modo = ModoVisual.BarrasDeFrecuencia; break;
            }
            panelVisualizacion.Invalidate();
        }

        private void PanelVisualizacion_Paint(object sender, PaintEventArgs e)
        {
            renderizador.Dibujar(e.Graphics, panelVisualizacion.ClientRectangle);
        }

        private void ListaCanciones_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            bool seleccionado = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color fondo = seleccionado
                ? Color.FromArgb(54, 61, 80)
                : Color.FromArgb(34, 40, 55);
            using (SolidBrush pincelFondo = new SolidBrush(fondo))
                e.Graphics.FillRectangle(pincelFondo, e.Bounds);
            if (seleccionado)
            {
                using (SolidBrush indicador = new SolidBrush(Color.FromArgb(236, 72, 143)))
                    e.Graphics.FillRectangle(indicador, e.Bounds.Left, e.Bounds.Top + 8, 3, e.Bounds.Height - 16);
            }

            Cancion cancion = listaCanciones.Items[e.Index] as Cancion;
            if (cancion == null)
                return;

            Rectangle portada = new Rectangle(e.Bounds.Left + 8, e.Bounds.Top + 9, 44, 44);
            using (LinearGradientBrush degradado = new LinearGradientBrush(
                portada, Color.FromArgb(27, 174, 214), Color.FromArgb(125, 91, 220), 45f))
                e.Graphics.FillRectangle(degradado, portada);

            RectangleF areaTexto = new RectangleF(
                e.Bounds.Left + 62, e.Bounds.Top + 8, e.Bounds.Width - 72, 24);
            using (Font fuenteTitulo = new Font("Segoe UI", 9F, FontStyle.Bold))
            using (SolidBrush pincelTexto = new SolidBrush(Color.FromArgb(239, 242, 248)))
                e.Graphics.DrawString(cancion.Titulo, fuenteTitulo, pincelTexto, areaTexto);

            RectangleF areaDetalle = new RectangleF(
                e.Bounds.Left + 62, e.Bounds.Top + 34, e.Bounds.Width - 72, 20);
            using (Font fuenteDetalle = new Font("Segoe UI", 8F))
            using (SolidBrush pincelDetalle = new SolidBrush(Color.FromArgb(164, 174, 193)))
                e.Graphics.DrawString(cancion.Artista, fuenteDetalle, pincelDetalle, areaDetalle);
        }

        private void Controlador_FrecuenciasCalculadas(object sender, float[] datos)
        {
            renderizador.ActualizarFrecuencias(datos);
        }

        private void Controlador_FormaOndaCalculada(object sender, float[] datos)
        {
            renderizador.ActualizarFormaOnda(datos);
        }

        private void Controlador_NivelCalculado(object sender, float nivel)
        {
            renderizador.ActualizarNivel(nivel);
        }

        private void Controlador_ErrorAudio(object sender, Exception ex)
        {
            MostrarError("Error de audio", ex.Message);
        }
    }
}
