using System.Drawing;
using System.Windows.Forms;

namespace PROYECTO_REPRODUCTOR.Vista
{
    public partial class FrmPrincipal
    {
        private void AplicarTemaOscuro()
        {
            Color fondo = Color.FromArgb(25, 30, 42);
            Color panel = Color.FromArgb(34, 40, 55);
            Color superficie = Color.FromArgb(43, 50, 67);
            Color texto = Color.FromArgb(239, 242, 248);
            Color textoSecundario = Color.FromArgb(164, 174, 193);
            Color acento = Color.FromArgb(236, 72, 143);

            BackColor = fondo;
            ForeColor = texto;
            panelLateral.BackColor = Color.FromArgb(20, 25, 36);
            panelSuperior.BackColor = fondo;
            panelContenido.BackColor = fondo;
            panelReproduccion.BackColor = Color.FromArgb(29, 34, 47);

            etiquetaMarca.ForeColor = texto;
            etiquetaCanciones.ForeColor = texto;
            etiquetaVisualizacion.ForeColor = texto;
            etiquetaCancionActual.ForeColor = texto;
            etiquetaTiempo.ForeColor = textoSecundario;

            cajaBusqueda.BackColor = panel;
            cajaBusqueda.ForeColor = textoSecundario;
            cajaBusqueda.BorderStyle = BorderStyle.FixedSingle;
            listaCanciones.BackColor = panel;
            listaCanciones.ForeColor = texto;
            panelVisualizacion.BackColor = Color.FromArgb(18, 22, 34);
            panelVisualizacion.BorderStyle = BorderStyle.FixedSingle;

            comboModo.BackColor = superficie;
            comboModo.ForeColor = texto;
            comboModo.FlatStyle = FlatStyle.Flat;
            comboPaleta.BackColor = superficie;
            comboPaleta.ForeColor = texto;
            comboPaleta.FlatStyle = FlatStyle.Flat;

            EstilizarBoton(botonAgregarCanciones, acento, Color.White);
            EstilizarBoton(botonEliminarCancion, superficie, texto);
            EstilizarBoton(botonAnterior, superficie, texto);
            EstilizarBoton(botonPausar, superficie, texto);
            EstilizarBoton(botonSiguiente, superficie, texto);
            EstilizarBoton(botonDetener, superficie, texto);
            EstilizarBoton(botonReproducir, acento, Color.White);
            EstilizarBoton(botonVolumen, panelReproduccion.BackColor, texto);
        }

        private static void EstilizarBoton(Button boton, Color fondo, Color texto)
        {
            boton.BackColor = fondo;
            boton.ForeColor = texto;
            boton.FlatStyle = FlatStyle.Flat;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatAppearance.MouseOverBackColor = Color.FromArgb(
                System.Math.Min(255, fondo.R + 16),
                System.Math.Min(255, fondo.G + 16),
                System.Math.Min(255, fondo.B + 19));
            boton.FlatAppearance.MouseDownBackColor = Color.FromArgb(
                System.Math.Max(0, fondo.R - 14),
                System.Math.Max(0, fondo.G - 14),
                System.Math.Max(0, fondo.B - 14));
        }

        private static void ActivarDobleBuffer(Control control)
        {
            typeof(Control).GetProperty(
                "DoubleBuffered",
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        private void AcomodarBarraSuperior()
        {
            const int margen = 24;
            cajaBusqueda.Location = new Point(margen, 15);
            cajaBusqueda.Width = System.Math.Max(
                160,
                panelSuperior.ClientSize.Width - margen * 2);
        }

        private void AcomodarContenido()
        {
            int ancho = panelContenido.ClientSize.Width;
            int alto = panelContenido.ClientSize.Height;
            const int listaIzquierda = 28;
            int listaAncho = System.Math.Min(320, System.Math.Max(240, ancho / 4));
            int visualIzquierda = listaIzquierda + listaAncho + 24;
            int visualAncho = System.Math.Max(300, ancho - visualIzquierda - 28);
            bool selectoresEnSegundaFila = visualAncho < 650;
            int visualY = selectoresEnSegundaFila ? 94 : 62;

            etiquetaCanciones.Location = new Point(listaIzquierda, 18);
            etiquetaCanciones.Width = listaAncho - botonAgregarCanciones.Width - 12;
            botonAgregarCanciones.Location = new Point(
                listaIzquierda + listaAncho - botonAgregarCanciones.Width, 18);
            listaCanciones.Location = new Point(listaIzquierda, 62);
            listaCanciones.Size = new Size(
                listaAncho,
                System.Math.Max(120, alto - 142));
            botonEliminarCancion.Location = new Point(
                listaIzquierda + listaAncho - botonEliminarCancion.Width,
                listaCanciones.Bottom + 8);

            etiquetaVisualizacion.Location = new Point(visualIzquierda, 18);
            panelVisualizacion.Location = new Point(visualIzquierda, visualY);
            panelVisualizacion.Size = new Size(
                visualAncho,
                System.Math.Max(150, alto - visualY - 28));
            comboModo.Location = selectoresEnSegundaFila
                ? new Point(visualIzquierda + comboPaleta.Width + 12, 52)
                : new Point(ancho - comboModo.Width - 24, 22);
            comboPaleta.Location = selectoresEnSegundaFila
                ? new Point(visualIzquierda, 52)
                : new Point(comboModo.Left - comboPaleta.Width - 12, 22);
        }

        private void AcomodarReproductor()
        {
            int ancho = panelReproduccion.ClientSize.Width;
            int inicioControles = System.Math.Max(270, System.Math.Min(360, ancho * 27 / 100));
            const int yBotones = 17;
            const int paso = 52;

            etiquetaCancionActual.Location = new Point(20, 20);
            etiquetaCancionActual.Width = System.Math.Max(140, inicioControles - 35);
            botonAnterior.Location = new Point(inicioControles, yBotones);
            botonReproducir.Location = new Point(inicioControles + paso, yBotones - 1);
            botonPausar.Location = new Point(inicioControles + paso * 2, yBotones);
            botonSiguiente.Location = new Point(inicioControles + paso * 3, yBotones);
            botonDetener.Location = new Point(inicioControles + paso * 4, yBotones);

            int inicioTiempo = botonDetener.Right + 16;
            int anchoTiempo = System.Math.Max(100, System.Math.Min(260, ancho - inicioTiempo - 205));
            barraPosicion.Location = new Point(inicioTiempo, 25);
            barraPosicion.Size = new Size(anchoTiempo, barraPosicion.Height);
            etiquetaTiempo.Location = new Point(inicioTiempo, 67);
            etiquetaTiempo.Width = anchoTiempo;

            int inicioVolumen = barraPosicion.Right + 16;
            botonVolumen.Location = new Point(inicioVolumen, 23);
            barraVolumen.Location = new Point(botonVolumen.Right + 6, 20);
            barraVolumen.Width = System.Math.Max(
                80,
                System.Math.Min(180, ancho - barraVolumen.Left - 16));
        }
    }
}
