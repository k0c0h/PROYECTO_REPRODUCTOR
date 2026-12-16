namespace PROYECTO_REPRODUCTOR.Vista
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelLateral = new System.Windows.Forms.Panel();
            this.etiquetaMarca = new System.Windows.Forms.Label();
            this.panelSuperior = new System.Windows.Forms.Panel();
            this.cajaBusqueda = new System.Windows.Forms.TextBox();
            this.panelContenido = new System.Windows.Forms.Panel();
            this.comboModo = new System.Windows.Forms.ComboBox();
            this.comboPaleta = new System.Windows.Forms.ComboBox();
            this.botonAgregarCanciones = new System.Windows.Forms.Button();
            this.botonEliminarCancion = new System.Windows.Forms.Button();
            this.etiquetaVisualizacion = new System.Windows.Forms.Label();
            this.panelVisualizacion = new System.Windows.Forms.Panel();
            this.listaCanciones = new System.Windows.Forms.ListBox();
            this.etiquetaCanciones = new System.Windows.Forms.Label();
            this.panelReproduccion = new System.Windows.Forms.Panel();
            this.botonVolumen = new System.Windows.Forms.Button();
            this.barraVolumen = new System.Windows.Forms.TrackBar();
            this.barraPosicion = new System.Windows.Forms.TrackBar();
            this.etiquetaTiempo = new System.Windows.Forms.Label();
            this.etiquetaCancionActual = new System.Windows.Forms.Label();
            this.botonSiguiente = new System.Windows.Forms.Button();
            this.botonAnterior = new System.Windows.Forms.Button();
            this.botonReproducir = new System.Windows.Forms.Button();
            this.botonPausar = new System.Windows.Forms.Button();
            this.botonDetener = new System.Windows.Forms.Button();
            this.panelLateral.SuspendLayout();
            this.panelSuperior.SuspendLayout();
            this.panelContenido.SuspendLayout();
            this.panelReproduccion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barraVolumen)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.barraPosicion)).BeginInit();
            this.SuspendLayout();
            // 
            // panelLateral
            // 
            this.panelLateral.BackColor = System.Drawing.Color.FromArgb(250, 248, 251);
            this.panelLateral.Controls.Add(this.etiquetaMarca);
            this.panelLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelLateral.Name = "panelLateral";
            this.panelLateral.Size = new System.Drawing.Size(214, 751);
            this.panelLateral.TabIndex = 0;
            // 
            // etiquetaMarca
            // 
            this.etiquetaMarca.AutoSize = true;
            this.etiquetaMarca.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.etiquetaMarca.Location = new System.Drawing.Point(12, 20);
            this.etiquetaMarca.Name = "etiquetaMarca";
            this.etiquetaMarca.Size = new System.Drawing.Size(179, 32);
            this.etiquetaMarca.TabIndex = 0;
            this.etiquetaMarca.Text = "Music Player";
            // 
            // panelSuperior
            // 
            this.panelSuperior.BackColor = System.Drawing.Color.FromArgb(248, 247, 249);
            this.panelSuperior.Controls.Add(this.cajaBusqueda);
            this.panelSuperior.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSuperior.Name = "panelSuperior";
            this.panelSuperior.Size = new System.Drawing.Size(1224, 68);
            this.panelSuperior.TabIndex = 1;
            // 
            // cajaBusqueda
            // 
            this.cajaBusqueda.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cajaBusqueda.ForeColor = System.Drawing.Color.Gray;
            this.cajaBusqueda.Location = new System.Drawing.Point(24, 15);
            this.cajaBusqueda.Name = "cajaBusqueda";
            this.cajaBusqueda.Size = new System.Drawing.Size(760, 27);
            this.cajaBusqueda.TabIndex = 0;
            this.cajaBusqueda.Text = "Buscar música local";
            this.cajaBusqueda.TextChanged += new System.EventHandler(this.CajaBusqueda_TextChanged);
            this.cajaBusqueda.Enter += new System.EventHandler(this.CajaBusqueda_Enter);
            // 
            // panelContenido
            // 
            this.panelContenido.BackColor = System.Drawing.Color.FromArgb(248, 247, 249);
            this.panelContenido.Controls.Add(this.comboModo);
            this.panelContenido.Controls.Add(this.comboPaleta);
            this.panelContenido.Controls.Add(this.botonAgregarCanciones);
            this.panelContenido.Controls.Add(this.botonEliminarCancion);
            this.panelContenido.Controls.Add(this.etiquetaVisualizacion);
            this.panelContenido.Controls.Add(this.panelVisualizacion);
            this.panelContenido.Controls.Add(this.listaCanciones);
            this.panelContenido.Controls.Add(this.etiquetaCanciones);
            this.panelContenido.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContenido.Name = "panelContenido";
            this.panelContenido.Size = new System.Drawing.Size(1224, 537);
            this.panelContenido.TabIndex = 2;
            // 
            // comboModo
            // 
            this.comboModo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboModo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboModo.Location = new System.Drawing.Point(750, 22);
            this.comboModo.Name = "comboModo";
            this.comboModo.Size = new System.Drawing.Size(230, 23);
            this.comboModo.TabIndex = 0;
            this.comboModo.SelectedIndexChanged += new System.EventHandler(this.ComboModo_SelectedIndexChanged);
            // 
            // comboPaleta
            // 
            this.comboPaleta.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPaleta.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.comboPaleta.Location = new System.Drawing.Point(570, 22);
            this.comboPaleta.Name = "comboPaleta";
            this.comboPaleta.Size = new System.Drawing.Size(165, 23);
            this.comboPaleta.TabIndex = 1;
            this.comboPaleta.SelectedIndexChanged += new System.EventHandler(this.ComboPaleta_SelectedIndexChanged);
            // 
            // botonAgregarCanciones
            // 
            this.botonAgregarCanciones.BackColor = System.Drawing.Color.FromArgb(238, 64, 116);
            this.botonAgregarCanciones.FlatAppearance.BorderSize = 0;
            this.botonAgregarCanciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonAgregarCanciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.botonAgregarCanciones.ForeColor = System.Drawing.Color.White;
            this.botonAgregarCanciones.Location = new System.Drawing.Point(208, 18);
            this.botonAgregarCanciones.Name = "botonAgregarCanciones";
            this.botonAgregarCanciones.Size = new System.Drawing.Size(110, 36);
            this.botonAgregarCanciones.TabIndex = 2;
            this.botonAgregarCanciones.Text = "+ Cargar";
            this.botonAgregarCanciones.UseVisualStyleBackColor = false;
            this.botonAgregarCanciones.Click += new System.EventHandler(this.BotonCargar_Click);
            // 
            // botonEliminarCancion
            // 
            this.botonEliminarCancion.BackColor = System.Drawing.Color.FromArgb(255, 239, 243);
            this.botonEliminarCancion.Enabled = false;
            this.botonEliminarCancion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(245, 204, 216);
            this.botonEliminarCancion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonEliminarCancion.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.botonEliminarCancion.ForeColor = System.Drawing.Color.FromArgb(190, 45, 89);
            this.botonEliminarCancion.Location = new System.Drawing.Point(218, 470);
            this.botonEliminarCancion.Name = "botonEliminarCancion";
            this.botonEliminarCancion.Size = new System.Drawing.Size(100, 34);
            this.botonEliminarCancion.TabIndex = 3;
            this.botonEliminarCancion.Text = "- Quitar";
            this.botonEliminarCancion.UseVisualStyleBackColor = false;
            this.botonEliminarCancion.Click += new System.EventHandler(this.BotonEliminarCancion_Click);
            // 
            // etiquetaVisualizacion
            // 
            this.etiquetaVisualizacion.AutoSize = true;
            this.etiquetaVisualizacion.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.etiquetaVisualizacion.Location = new System.Drawing.Point(350, 18);
            this.etiquetaVisualizacion.Name = "etiquetaVisualizacion";
            this.etiquetaVisualizacion.Size = new System.Drawing.Size(177, 30);
            this.etiquetaVisualizacion.TabIndex = 4;
            this.etiquetaVisualizacion.Text = "Visualización";
            // 
            // panelVisualizacion
            // 
            this.panelVisualizacion.BackColor = System.Drawing.Color.White;
            this.panelVisualizacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelVisualizacion.Location = new System.Drawing.Point(350, 62);
            this.panelVisualizacion.Name = "panelVisualizacion";
            this.panelVisualizacion.Size = new System.Drawing.Size(630, 390);
            this.panelVisualizacion.TabIndex = 5;
            this.panelVisualizacion.Paint += new System.Windows.Forms.PaintEventHandler(this.PanelVisualizacion_Paint);
            // 
            // listaCanciones
            // 
            this.listaCanciones.BackColor = System.Drawing.Color.White;
            this.listaCanciones.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listaCanciones.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listaCanciones.ItemHeight = 62;
            this.listaCanciones.Location = new System.Drawing.Point(28, 62);
            this.listaCanciones.Name = "listaCanciones";
            this.listaCanciones.Size = new System.Drawing.Size(300, 372);
            this.listaCanciones.TabIndex = 6;
            this.listaCanciones.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.ListaCanciones_DrawItem);
            this.listaCanciones.SelectedIndexChanged += new System.EventHandler(this.ListaCanciones_SelectedIndexChanged);
            // 
            // etiquetaCanciones
            // 
            this.etiquetaCanciones.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.etiquetaCanciones.Location = new System.Drawing.Point(28, 18);
            this.etiquetaCanciones.Name = "etiquetaCanciones";
            this.etiquetaCanciones.Size = new System.Drawing.Size(170, 30);
            this.etiquetaCanciones.TabIndex = 7;
            this.etiquetaCanciones.Text = "Canciones";
            // 
            // panelReproduccion
            // 
            this.panelReproduccion.BackColor = System.Drawing.Color.FromArgb(252, 250, 253);
            this.panelReproduccion.Controls.Add(this.botonVolumen);
            this.panelReproduccion.Controls.Add(this.barraVolumen);
            this.panelReproduccion.Controls.Add(this.barraPosicion);
            this.panelReproduccion.Controls.Add(this.etiquetaTiempo);
            this.panelReproduccion.Controls.Add(this.etiquetaCancionActual);
            this.panelReproduccion.Controls.Add(this.botonSiguiente);
            this.panelReproduccion.Controls.Add(this.botonAnterior);
            this.panelReproduccion.Controls.Add(this.botonReproducir);
            this.panelReproduccion.Controls.Add(this.botonPausar);
            this.panelReproduccion.Controls.Add(this.botonDetener);
            this.panelReproduccion.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelReproduccion.Name = "panelReproduccion";
            this.panelReproduccion.Size = new System.Drawing.Size(1224, 146);
            this.panelReproduccion.TabIndex = 3;
            // 
            // botonVolumen
            // 
            this.botonVolumen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonVolumen.Location = new System.Drawing.Point(1010, 23);
            this.botonVolumen.Name = "botonVolumen";
            this.botonVolumen.Size = new System.Drawing.Size(34, 34);
            this.botonVolumen.TabIndex = 0;
            this.botonVolumen.Text = "♪";
            this.botonVolumen.UseVisualStyleBackColor = true;
            // 
            // barraVolumen
            // 
            this.barraVolumen.Location = new System.Drawing.Point(1050, 20);
            this.barraVolumen.Maximum = 100;
            this.barraVolumen.Name = "barraVolumen";
            this.barraVolumen.Size = new System.Drawing.Size(150, 45);
            this.barraVolumen.TabIndex = 1;
            this.barraVolumen.TickStyle = System.Windows.Forms.TickStyle.None;
            this.barraVolumen.Value = 100;
            this.barraVolumen.Scroll += new System.EventHandler(this.BarraVolumen_Scroll);
            // 
            // barraPosicion
            // 
            this.barraPosicion.Location = new System.Drawing.Point(600, 25);
            this.barraPosicion.Maximum = 100;
            this.barraPosicion.Name = "barraPosicion";
            this.barraPosicion.Size = new System.Drawing.Size(250, 45);
            this.barraPosicion.TabIndex = 2;
            this.barraPosicion.TickStyle = System.Windows.Forms.TickStyle.None;
            this.barraPosicion.Scroll += new System.EventHandler(this.BarraPosicion_Scroll);
            // 
            // etiquetaTiempo
            // 
            this.etiquetaTiempo.ForeColor = System.Drawing.Color.DimGray;
            this.etiquetaTiempo.Location = new System.Drawing.Point(600, 67);
            this.etiquetaTiempo.Name = "etiquetaTiempo";
            this.etiquetaTiempo.Size = new System.Drawing.Size(250, 20);
            this.etiquetaTiempo.TabIndex = 3;
            this.etiquetaTiempo.Text = "00:00 / 00:00";
            // 
            // etiquetaCancionActual
            // 
            this.etiquetaCancionActual.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.etiquetaCancionActual.Location = new System.Drawing.Point(19, 20);
            this.etiquetaCancionActual.Name = "etiquetaCancionActual";
            this.etiquetaCancionActual.Size = new System.Drawing.Size(270, 48);
            this.etiquetaCancionActual.TabIndex = 4;
            this.etiquetaCancionActual.Text = "No hay canción cargada";
            this.etiquetaCancionActual.AutoEllipsis = true;
            // 
            // botonSiguiente
            // 
            this.botonSiguiente.BackColor = System.Drawing.Color.FromArgb(242, 242, 245);
            this.botonSiguiente.Enabled = false;
            this.botonSiguiente.FlatAppearance.BorderSize = 0;
            this.botonSiguiente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonSiguiente.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.botonSiguiente.ForeColor = System.Drawing.Color.FromArgb(40, 40, 45);
            this.botonSiguiente.Location = new System.Drawing.Point(471, 17);
            this.botonSiguiente.Name = "botonSiguiente";
            this.botonSiguiente.Size = new System.Drawing.Size(46, 46);
            this.botonSiguiente.TabIndex = 5;
            this.botonSiguiente.Text = ">|";
            this.botonSiguiente.UseVisualStyleBackColor = false;
            this.botonSiguiente.Click += new System.EventHandler(this.BotonSiguiente_Click);
            // 
            // botonAnterior
            // 
            this.botonAnterior.BackColor = System.Drawing.Color.FromArgb(242, 242, 245);
            this.botonAnterior.Enabled = false;
            this.botonAnterior.FlatAppearance.BorderSize = 0;
            this.botonAnterior.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonAnterior.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.botonAnterior.ForeColor = System.Drawing.Color.FromArgb(40, 40, 45);
            this.botonAnterior.Location = new System.Drawing.Point(307, 17);
            this.botonAnterior.Name = "botonAnterior";
            this.botonAnterior.Size = new System.Drawing.Size(46, 46);
            this.botonAnterior.TabIndex = 6;
            this.botonAnterior.Text = "|<";
            this.botonAnterior.UseVisualStyleBackColor = false;
            this.botonAnterior.Click += new System.EventHandler(this.BotonAnterior_Click);
            // 
            // botonReproducir
            // 
            this.botonReproducir.BackColor = System.Drawing.Color.FromArgb(235, 66, 122);
            this.botonReproducir.Enabled = false;
            this.botonReproducir.FlatAppearance.BorderSize = 0;
            this.botonReproducir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonReproducir.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.botonReproducir.ForeColor = System.Drawing.Color.White;
            this.botonReproducir.Location = new System.Drawing.Point(359, 13);
            this.botonReproducir.Name = "botonReproducir";
            this.botonReproducir.Size = new System.Drawing.Size(54, 54);
            this.botonReproducir.TabIndex = 7;
            this.botonReproducir.Text = "▶";
            this.botonReproducir.UseVisualStyleBackColor = false;
            this.botonReproducir.Click += new System.EventHandler(this.BotonReproducir_Click);
            // 
            // botonPausar
            // 
            this.botonPausar.BackColor = System.Drawing.Color.FromArgb(242, 242, 245);
            this.botonPausar.Enabled = false;
            this.botonPausar.FlatAppearance.BorderSize = 0;
            this.botonPausar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonPausar.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.botonPausar.ForeColor = System.Drawing.Color.FromArgb(40, 40, 45);
            this.botonPausar.Location = new System.Drawing.Point(419, 17);
            this.botonPausar.Name = "botonPausar";
            this.botonPausar.Size = new System.Drawing.Size(46, 46);
            this.botonPausar.TabIndex = 8;
            this.botonPausar.Text = "Ⅱ";
            this.botonPausar.UseVisualStyleBackColor = false;
            this.botonPausar.Click += new System.EventHandler(this.BotonPausar_Click);
            // 
            // botonDetener
            // 
            this.botonDetener.BackColor = System.Drawing.Color.FromArgb(242, 242, 245);
            this.botonDetener.Enabled = false;
            this.botonDetener.FlatAppearance.BorderSize = 0;
            this.botonDetener.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.botonDetener.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.botonDetener.ForeColor = System.Drawing.Color.FromArgb(40, 40, 45);
            this.botonDetener.Location = new System.Drawing.Point(523, 17);
            this.botonDetener.Name = "botonDetener";
            this.botonDetener.Size = new System.Drawing.Size(46, 46);
            this.botonDetener.TabIndex = 9;
            this.botonDetener.Text = "■";
            this.botonDetener.UseVisualStyleBackColor = false;
            this.botonDetener.Click += new System.EventHandler(this.BotonDetener_Click);
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1438, 751);
            this.Controls.Add(this.panelContenido);
            this.Controls.Add(this.panelReproduccion);
            this.Controls.Add(this.panelSuperior);
            this.Controls.Add(this.panelLateral);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1050, 650);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reproductor Musical";
            this.panelLateral.ResumeLayout(false);
            this.panelLateral.PerformLayout();
            this.panelSuperior.ResumeLayout(false);
            this.panelSuperior.PerformLayout();
            this.panelContenido.ResumeLayout(false);
            this.panelContenido.PerformLayout();
            this.panelReproduccion.ResumeLayout(false);
            this.panelReproduccion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.barraVolumen)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.barraPosicion)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Label etiquetaMarca;
        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.TextBox cajaBusqueda;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.ComboBox comboModo;
        private System.Windows.Forms.ComboBox comboPaleta;
        private System.Windows.Forms.Button botonAgregarCanciones;
        private System.Windows.Forms.Button botonEliminarCancion;
        private System.Windows.Forms.Label etiquetaVisualizacion;
        private System.Windows.Forms.Panel panelVisualizacion;
        private System.Windows.Forms.ListBox listaCanciones;
        private System.Windows.Forms.Label etiquetaCanciones;
        private System.Windows.Forms.Panel panelReproduccion;
        private System.Windows.Forms.Button botonVolumen;
        private System.Windows.Forms.TrackBar barraVolumen;
        private System.Windows.Forms.TrackBar barraPosicion;
        private System.Windows.Forms.Label etiquetaTiempo;
        private System.Windows.Forms.Label etiquetaCancionActual;
        private System.Windows.Forms.Button botonSiguiente;
        private System.Windows.Forms.Button botonAnterior;
        private System.Windows.Forms.Button botonReproducir;
        private System.Windows.Forms.Button botonPausar;
        private System.Windows.Forms.Button botonDetener;
    }
}
