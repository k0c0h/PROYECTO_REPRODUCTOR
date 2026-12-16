using System;
using System.Collections.Generic;
using System.Windows.Forms;
using PROYECTO_REPRODUCTOR.Controladores;
using PROYECTO_REPRODUCTOR.Modelos;
using PROYECTO_REPRODUCTOR.Servicios;
using PROYECTO_REPRODUCTOR.Visualizacion;

namespace PROYECTO_REPRODUCTOR.Vista
{
    public partial class FrmPrincipal : Form, IVistaReproduccion
    {
        private readonly ControladorReproductor controlador;
        private readonly RenderizadorMusical renderizador;
        private readonly Timer temporizadorVisual;
        private IReadOnlyList<Cancion> canciones = new List<Cancion>();
        private bool actualizandoLista;

        public FrmPrincipal()
        {
            InitializeComponent();
            AplicarTemaOscuro();

            renderizador = new RenderizadorMusical();
            controlador = new ControladorReproductor(
                new MotorAudioNAudio(), this);
            controlador.FrecuenciasCalculadas += Controlador_FrecuenciasCalculadas;
            controlador.FormaOndaCalculada += Controlador_FormaOndaCalculada;
            controlador.NivelCalculado += Controlador_NivelCalculado;
            controlador.ErrorAudio += Controlador_ErrorAudio;

            comboModo.Items.AddRange(new object[]
            {
                "Barras de frecuencia",
                "Forma de onda",
                "Figuras geométricas",
                "Curvas Bézier y B-Spline",
                "Wireframe 3D"
            });
            comboModo.SelectedIndex = 0;
            comboPaleta.Items.AddRange(new object[]
            {
                "Rosa y violeta",
                "Azul y turquesa",
                "Verde y aqua"
            });
            comboPaleta.SelectedIndex = 0;

            panelSuperior.Resize += (sender, e) => AcomodarBarraSuperior();
            panelContenido.Resize += (sender, e) => AcomodarContenido();
            panelReproduccion.Resize += (sender, e) => AcomodarReproductor();
            AcomodarBarraSuperior();
            AcomodarContenido();
            AcomodarReproductor();

            temporizadorVisual = new Timer { Interval = 33 };
            temporizadorVisual.Tick += (sender, e) => panelVisualizacion.Invalidate();
            temporizadorVisual.Start();
            ActivarDobleBuffer(panelVisualizacion);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            temporizadorVisual?.Stop();
            temporizadorVisual?.Dispose();
            controlador?.Dispose();
            base.OnFormClosing(e);
        }
    }
}
