
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using PROYECTO_REPRODUCTOR.Geometria;

namespace PROYECTO_REPRODUCTOR.Visualizacion
{
    public enum ModoVisual
    {
        BarrasDeFrecuencia,
        FormaDeOnda,
        FigurasGeometricas,
        CurvasBezierBSpline,
        WireframePerspectiva
    }

    public sealed class RenderizadorMusical
    {
        private readonly object sincronizacion = new object();
        private readonly Queue<float[]> historialFrecuencias = new Queue<float[]>();
        private float[] frecuencias = new float[48];
        private float[] formaOnda = new float[512];
        private float nivel;

        public ModoVisual Modo { get; set; } = ModoVisual.BarrasDeFrecuencia;
        public Color ColorPrimario { get; set; } = Color.FromArgb(235, 66, 122);
        public Color ColorSecundario { get; set; } = Color.FromArgb(119, 92, 255);

        public void ActualizarFrecuencias(float[] datos)
        {
            if (datos == null || datos.Length < 2) return;

            lock (sincronizacion)
            {
                float maximo = 0f;
                for (int indice = 1; indice < datos.Length; indice++)
                    maximo = Math.Max(maximo, Math.Abs(datos[indice]));

                float intensidad = 0.18f + 0.82f * (float)Math.Sqrt(nivel);
                int finAnterior = 1;

                for (int banda = 0; banda < frecuencias.Length; banda++)
                {
                    int inicioLogaritmico = Math.Max(1, (int)Math.Pow(datos.Length - 1, banda / (double)frecuencias.Length));
                    int finLogaritmico = Math.Max(inicioLogaritmico + 1, (int)Math.Pow(datos.Length - 1, (banda + 1) / (double)frecuencias.Length));
                    int inicio = Math.Max(finAnterior, inicioLogaritmico);
                    int fin = Math.Min(datos.Length, Math.Max(inicio + 1, finLogaritmico));
                    finAnterior = fin;

                    float pico = 0f;
                    for (int indice = inicio; indice < fin; indice++)
                        pico = Math.Max(pico, Math.Abs(datos[indice]));

                    float relativo = maximo < 0.00000001f ? 0f : pico / maximo;
                    float decibeliosRelativos = 20f * (float)Math.Log10(Math.Max(relativo, 0.00001f));
                    float respuesta = Math.Max(0f, Math.Min(1f, (decibeliosRelativos + 42f) / 42f)) * intensidad;
                    float suavizado = respuesta > frecuencias[banda] ? 0.68f : 0.18f;
                    frecuencias[banda] += (respuesta - frecuencias[banda]) * suavizado;
                }

                historialFrecuencias.Enqueue((float[])frecuencias.Clone());
                while (historialFrecuencias.Count > 30)
                    historialFrecuencias.Dequeue();
            }
        }

        public void ActualizarFormaOnda(float[] datos)
        {
            if (datos == null) return;

            lock (sincronizacion)
                formaOnda = (float[])datos.Clone();
        }

        public void ActualizarNivel(float valor)
        {
            lock (sincronizacion)
                nivel = Math.Max(0f, Math.Min(1f, valor));
        }

        public void Dibujar(Graphics graphics, Rectangle area)
        {
            if (graphics == null || area.Width <= 0 || area.Height <= 0)
                return;

            lock (sincronizacion)
            {
                GraphicsState estado = graphics.Save();

                try
                {
                    // Limita todos los dibujos al area de visualizacion.
                    graphics.SetClip(area);
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;

                    using (LinearGradientBrush fondo = new LinearGradientBrush(
                        area,
                        Color.FromArgb(255, 252, 253),
                        Color.FromArgb(246, 245, 252),
                        90f))
                    {
                        graphics.FillRectangle(fondo, area);
                    }

                    switch (Modo)
                    {
                        case ModoVisual.FormaDeOnda:
                            DibujarFormaOnda(graphics, area);
                            break;

                        case ModoVisual.FigurasGeometricas:
                            DibujarFigurasGeometricas(graphics, area);
                            break;

                        case ModoVisual.CurvasBezierBSpline:
                            DibujarCurvas(graphics, area);
                            break;

                        case ModoVisual.WireframePerspectiva:
                            DibujarWireframe(graphics, area);
                            break;

                        default:
                            DibujarBarras(graphics, area);
                            break;
                    }

                    DibujarRecorteDecorativo(graphics, area);
                }
                finally
                {
                    graphics.Restore(estado);
                }
            }
        }

        private void DibujarBarras(Graphics graphics, Rectangle area)
        {
            int baseY = area.Bottom - 32;
            int margen = 24;
            int separacion = 4;
            int ancho = Math.Max(2, (area.Width - margen * 2 - separacion * (frecuencias.Length - 1)) / frecuencias.Length);
            int anchoTotal = frecuencias.Length * ancho + (frecuencias.Length - 1) * separacion;
            int inicioX = area.Left + (area.Width - anchoTotal) / 2;
            int alturaMaxima = Math.Max(20, area.Height - 58);

            using (Pen basePen = new Pen(Color.FromArgb(45, ColorPrimario), 1f))
                graphics.DrawLine(basePen, inicioX, baseY, inicioX + anchoTotal, baseY);

            for (int i = 0; i < frecuencias.Length; i++)
            {
                int altura = Math.Max(2, (int)(frecuencias[i] * alturaMaxima));
                int x = inicioX + i * (ancho + separacion);
                int y = baseY - altura;
                Color color = Mezclar(ColorPrimario, ColorSecundario, i / (float)(frecuencias.Length - 1));

                using (LinearGradientBrush pincel = new LinearGradientBrush(
                    new Rectangle(x, y, ancho, altura),
                    Color.FromArgb(220, color),
                    Color.FromArgb(150, Mezclar(color, Color.White, 0.35f)),
                    90f))
                {
                    graphics.FillRectangle(pincel, x, y, ancho, altura);
                }
            }
        }

        private void DibujarFormaOnda(Graphics graphics, Rectangle area)
        {
            if (formaOnda == null || formaOnda.Length < 2)
                return;

            int centroY = area.Y + area.Height / 2;
            int margen = Math.Max(18, area.Height / 12);
            float altura = Math.Max(1f, (area.Height - margen * 2) * 0.48f);
            float pico = 0f;

            for (int i = 0; i < formaOnda.Length; i++)
                pico = Math.Max(pico, Math.Abs(formaOnda[i]));

            Point[] puntos = new Point[formaOnda.Length];

            for (int i = 0; i < formaOnda.Length; i++)
            {
                int x = area.Left + i * Math.Max(1, area.Width - 1) / (formaOnda.Length - 1);

                // Conserva la amplitud real de las muestras de audio.
                float muestra = Math.Max(-1f, Math.Min(1f, formaOnda[i]));
                int y = centroY - (int)(muestra * altura * 0.88f);

                puntos[i] = new Point(x, y);
            }

            using (Pen cuadricula = new Pen(Color.FromArgb(25, 100, 90, 120), 1f))
            {
                graphics.DrawLine(cuadricula, area.Left + 12, centroY, area.Right - 12, centroY);
                graphics.DrawLine(cuadricula, area.Left + 12, centroY - altura * 0.5f,
                    area.Right - 12, centroY - altura * 0.5f);
                graphics.DrawLine(cuadricula, area.Left + 12, centroY + altura * 0.5f,
                    area.Right - 12, centroY + altura * 0.5f);
            }

            if (pico < 0.0001f)
                return;

            using (GraphicsPath relleno = new GraphicsPath())
            {
                relleno.AddLines(puntos);
                relleno.AddLine(puntos[puntos.Length - 1], new Point(area.Right - 1, centroY));
                relleno.AddLine(new Point(area.Right - 1, centroY), new Point(area.Left, centroY));
                relleno.CloseFigure();

                using (LinearGradientBrush pincel = new LinearGradientBrush(
                    area,
                    Color.FromArgb(75, ColorPrimario),
                    Color.FromArgb(12, ColorSecundario),
                    90f))
                {
                    graphics.FillPath(pincel, relleno);
                }

                using (LinearGradientBrush degradadoLinea = new LinearGradientBrush(
                    area, ColorPrimario, ColorSecundario, 0f))
                using (Pen resplandor = new Pen(Color.FromArgb(48, ColorPrimario), 9f))
                using (Pen linea = new Pen(degradadoLinea, 2.8f))
                {
                    resplandor.LineJoin = LineJoin.Round;
                    linea.LineJoin = LineJoin.Round;

                    graphics.DrawLines(resplandor, puntos);
                    graphics.DrawLines(linea, puntos);
                }
            }

            using (SolidBrush raster = new SolidBrush(Color.FromArgb(105, ColorPrimario)))
            {
                for (int i = 1; i < puntos.Length; i++)
                {
                    foreach (Point punto in AlgoritmosGraficos.DDA(puntos[i - 1], puntos[i]))
                    {
                        if (area.Contains(punto))
                            graphics.FillRectangle(raster, punto.X, punto.Y, 1, 1);
                    }
                }
            }
        }

        private void DibujarFigurasGeometricas(Graphics graphics, Rectangle area)
        {
            Point centro = new Point(area.X + area.Width / 2, area.Y + area.Height / 2);
            int radio = (int)(Math.Min(area.Width, area.Height) * (0.18f + nivel * 0.12f));

            Color colorCirculo = Mezclar(ColorPrimario, Color.White, 0.18f + (1f - nivel) * 0.28f);

            using (SolidBrush pincelCirculo = new SolidBrush(colorCirculo))
            using (SolidBrush pincelElipse = new SolidBrush(ColorSecundario))
            {
                foreach (Point punto in AlgoritmosGraficos.PuntoMedioCirculo(centro, radio))
                {
                    if (area.Contains(punto))
                        graphics.FillRectangle(pincelCirculo, punto.X, punto.Y, 2, 2);
                }

                foreach (Point punto in AlgoritmosGraficos.PuntoMedioElipse(
                    centro, Math.Max(1, radio + 45), Math.Max(1, radio - 20)))
                {
                    if (area.Contains(punto))
                        graphics.FillRectangle(pincelElipse, punto.X, punto.Y, 2, 2);
                }
            }

            int lados = 6;
            Point[] poligono = new Point[lados];

            for (int i = 0; i < lados; i++)
            {
                double angulo = Math.PI * 2 * i / lados - Math.PI / 2;

                PointF punto = new PointF(
                    centro.X + (float)(radio * 1.55 * Math.Cos(angulo)),
                    centro.Y + (float)(radio * 1.55 * Math.Sin(angulo)));

                PointF transformado = AlgoritmosGraficos.Transformar2D(
                    punto,
                    0.9f + nivel * 0.25f,
                    nivel * 0.2f,
                    centro,
                    new PointF(0f, -nivel * 12f));

                poligono[i] = Point.Round(transformado);
            }

            PointF[] recortado = AlgoritmosGraficos.RecortarPoligonoSutherlandHodgman(
                Array.ConvertAll(poligono, punto => new PointF(punto.X, punto.Y)),
                area);

            if (recortado.Length >= 3)
            {
                using (SolidBrush pincel = new SolidBrush(Color.FromArgb(170, ColorSecundario)))
                {
                    for (int i = 0; i < recortado.Length; i++)
                    {
                        Point inicio = Point.Round(recortado[i]);
                        Point fin = Point.Round(recortado[(i + 1) % recortado.Length]);

                        foreach (Point punto in AlgoritmosGraficos.Bresenham(inicio, fin))
                        {
                            if (area.Contains(punto))
                                graphics.FillRectangle(pincel, punto.X, punto.Y, 2, 2);
                        }
                    }
                }
            }
        }

        private void DibujarCurvas(Graphics graphics, Rectangle area)
        {
            using (Pen pen = new Pen(ColorPrimario, 3f))
            {
                for (int curva = 0; curva < 3; curva++)
                {
                    PointF p0 = new PointF(area.Left + 30, area.Top + area.Height * (0.35f + curva * 0.15f));
                    PointF p1 = new PointF(area.Left + area.Width * 0.32f, area.Top + area.Height * (0.05f + curva * 0.25f));
                    PointF p2 = new PointF(area.Left + area.Width * 0.68f, area.Bottom - area.Height * (0.05f + curva * 0.18f));
                    PointF p3 = new PointF(area.Right - 30, area.Top + area.Height * (0.55f + curva * 0.08f));

                    PointF anterior = p0;

                    for (int i = 1; i <= 80; i++)
                    {
                        float t = i / 80f;
                        PointF actual = AlgoritmosGraficos.Bezier(p0, p1, p2, p3, t);

                        pen.Color = Mezclar(ColorPrimario, ColorSecundario, i / 80f);
                        graphics.DrawLine(pen, anterior, actual);

                        anterior = actual;
                    }
                }
            }

            List<PointF> puntos = new List<PointF>();

            for (int i = 0; i <= 50; i++)
            {
                float x = area.Left + i * area.Width / 50f;
                float y = area.Bottom - area.Height * 0.5f +
                    (float)Math.Sin(i * 0.25f + nivel * 10) * 30;

                puntos.Add(new PointF(x, y));
            }

            PointF puntoAnterior = puntos[0];

            using (Pen pen = new Pen(Color.FromArgb(160, 40, 40, 50), 1f))
            {
                for (int i = 1; i <= 100; i++)
                {
                    PointF punto = AlgoritmosGraficos.BSpline(puntos, i / 100f);
                    graphics.DrawLine(pen, puntoAnterior, punto);
                    puntoAnterior = punto;
                }
            }
        }

        private void DibujarWireframe(Graphics graphics, Rectangle area)
        {
            const int columnas = 48;
            const int maxFilas = 30;

            float[][] historial = historialFrecuencias.ToArray();

            if (historial.Length == 0)
                historial = new[] { (float[])frecuencias.Clone() };

            int filas = Math.Min(maxFilas, historial.Length);
            Point[,] malla = new Point[filas, columnas];

            Point centro = new Point(
                area.Left + area.Width / 2,
                area.Top + area.Height / 2 + 28);

            float anchoSuperficie = area.Width * 0.78f;
            float distanciaEntreFilas = Math.Min(15f, area.Height * 0.035f);
            float alturaSuperficie = Math.Min(190f, area.Height * 0.46f);

            for (int fila = 0; fila < filas; fila++)
            {
                float[] frame = historial[historial.Length - filas + fila];
                float z = ((filas - 1) / 2f - fila) * distanciaEntreFilas;

                for (int columna = 0; columna < columnas; columna++)
                {
                    int indice = columna * (frame.Length - 1) / (columnas - 1);
                    float amplitud = frame[indice];
                    float x = (columna / (float)(columnas - 1) - 0.5f) * anchoSuperficie;
                    float y = 48f - amplitud * alturaSuperficie;

                    PointF punto3D = AlgoritmosGraficos.Transformar3D(
                        new PointF(x, y), -0.58f, 0.32f, z);

                    malla[fila, columna] = new Point(
                        centro.X + (int)Math.Round(punto3D.X),
                        centro.Y - (int)Math.Round(punto3D.Y));
                }
            }

            int margenRecorte = Math.Min(
                10, Math.Max(0, (Math.Min(area.Width, area.Height) - 1) / 2));

            Rectangle limites = Rectangle.Inflate(area, -margenRecorte, -margenRecorte);
            Color tonoMalla = Mezclar(ColorPrimario, ColorSecundario, 0.38f);

            using (Pen brillo = new Pen(Color.FromArgb(28, tonoMalla), 6f))
            using (Pen lineasFondo = new Pen(Color.FromArgb(105, tonoMalla), 1f))
            using (Pen lineaFrontal = new Pen(Color.FromArgb(245, ColorPrimario), 2f))
            {
                for (int fila = 0; fila < filas; fila++)
                {
                    Color colorFila = Mezclar(
                        Color.FromArgb(75, 105, 110, 125),
                        tonoMalla,
                        (fila + 1f) / filas);

                    using (Pen lineaFila = new Pen(Color.FromArgb(colorFila.A, colorFila), 1f))
                    {
                        for (int columna = 0; columna < columnas - 1; columna++)
                        {
                            Point inicio = malla[fila, columna];
                            Point fin = malla[fila, columna + 1];

                            DibujarLineaRecortada(graphics, inicio, fin, limites, brillo);
                            DibujarLineaRecortada(
                                graphics, inicio, fin, limites,
                                fila == filas - 1 ? lineaFrontal : lineaFila);
                        }
                    }
                }

                for (int columna = 0; columna < columnas; columna += 2)
                {
                    for (int fila = 0; fila < filas - 1; fila++)
                    {
                        Point inicio = malla[fila, columna];
                        Point fin = malla[fila + 1, columna];

                        DibujarLineaRecortada(graphics, inicio, fin, limites, brillo);
                        DibujarLineaRecortada(graphics, inicio, fin, limites, lineasFondo);
                    }
                }
            }

            using (Pen eje = new Pen(Color.FromArgb(135, tonoMalla), 1f))
            using (SolidBrush etiqueta = new SolidBrush(Color.FromArgb(205, Color.FromArgb(70, 75, 95))))
            using (Font fuente = new Font("Segoe UI", 8F, FontStyle.Bold))
            {
                graphics.DrawLine(
                    eje, area.Left + 16, area.Bottom - 30,
                    area.Left + 68, area.Bottom - 30);

                graphics.DrawString(
                    "FRECUENCIA", fuente, etiqueta,
                    area.Left + 74, area.Bottom - 38);

                graphics.DrawString(
                    "TIEMPO →", fuente, etiqueta,
                    area.Left + 14, area.Top + 12);

                graphics.DrawString(
                    "AMPLITUD", fuente, etiqueta,
                    area.Right - 83, area.Top + 12);
            }
        }

        private static void DibujarLineaRecortada(
            Graphics graphics,
            Point inicio,
            Point fin,
            Rectangle limites,
            Pen pen)
        {
            if (AlgoritmosGraficos.CohenSutherland(
                inicio, fin, limites,
                out Point inicioVisible,
                out Point finVisible))
            {
                graphics.DrawLine(pen, inicioVisible, finVisible);
            }
        }

        private void DibujarRecorteDecorativo(Graphics graphics, Rectangle area)
        {
            if (area.Width <= 30 || area.Height <= 30)
                return;

            Rectangle limite = Rectangle.Inflate(area, -15, -15);

            using (Pen recorte = new Pen(Color.FromArgb(40, 90, 90, 90), 1f))
                graphics.DrawRectangle(recorte, limite);
        }

        private static Color Mezclar(Color origen, Color destino, float proporcion)
        {
            proporcion = Math.Max(0f, Math.Min(1f, proporcion));

            return Color.FromArgb(
                (int)(origen.A + (destino.A - origen.A) * proporcion),
                (int)(origen.R + (destino.R - origen.R) * proporcion),
                (int)(origen.G + (destino.G - origen.G) * proporcion),
                (int)(origen.B + (destino.B - origen.B) * proporcion));
        }
    }
}
