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

        public Color ColorPrimario { get; set; } =
            Color.FromArgb(235, 66, 122);

        public Color ColorSecundario { get; set; } =
            Color.FromArgb(119, 92, 255);

        public void ActualizarFrecuencias(float[] datos)
        {
            if (datos == null || datos.Length < 2)
                return;

            lock (sincronizacion)
            {
                float maximo = 0f;

                for (int i = 1; i < datos.Length; i++)
                {
                    float muestra = datos[i];

                    if (!float.IsNaN(muestra) && !float.IsInfinity(muestra))
                        maximo = Math.Max(maximo, Math.Abs(muestra));
                }

                float intensidad = 0.20f + 0.80f * (float)Math.Sqrt(nivel);

                for (int banda = 0; banda < frecuencias.Length; banda++)
                {
                    int inicio = Math.Max(
                        1,
                        (int)Math.Pow(
                            datos.Length - 1,
                            banda / (double)frecuencias.Length));

                    int fin = Math.Max(
                        inicio + 1,
                        (int)Math.Pow(
                            datos.Length - 1,
                            (banda + 1) / (double)frecuencias.Length));

                    inicio = Math.Min(inicio, datos.Length - 1);
                    fin = Math.Min(fin, datos.Length);

                    if (fin <= inicio)
                        fin = Math.Min(datos.Length, inicio + 1);

                    float pico = 0f;

                    for (int i = inicio; i < fin; i++)
                    {
                        float muestra = datos[i];

                        if (!float.IsNaN(muestra) && !float.IsInfinity(muestra))
                            pico = Math.Max(pico, Math.Abs(muestra));
                    }

                    float relativo = maximo < 0.00000001f
                        ? 0f
                        : pico / maximo;

                    float decibelios = relativo <= 0.00001f
                        ? -100f
                        : 20f * (float)Math.Log10(relativo);

                    float respuesta = Limitar(
                        (decibelios + 48f) / 48f,
                        0f,
                        1f) * intensidad;

                    float suavizado = respuesta > frecuencias[banda]
                        ? 0.68f
                        : 0.16f;

                    frecuencias[banda] +=
                        (respuesta - frecuencias[banda]) * suavizado;
                }

                historialFrecuencias.Enqueue((float[])frecuencias.Clone());

                while (historialFrecuencias.Count > 30)
                    historialFrecuencias.Dequeue();
            }
        }

        public void ActualizarFormaOnda(float[] datos)
        {
            if (datos == null)
                return;

            lock (sincronizacion)
            {
                float[] copia = new float[datos.Length];

                for (int i = 0; i < datos.Length; i++)
                {
                    copia[i] =
                        float.IsNaN(datos[i]) || float.IsInfinity(datos[i])
                        ? 0f
                        : datos[i];
                }

                formaOnda = copia;
            }
        }

        public void ActualizarNivel(float valor)
        {
            lock (sincronizacion)
            {
                nivel = Limitar(valor, 0f, 1f);
            }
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
                    graphics.SetClip(area);
                    graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    DibujarFondo(graphics, area);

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

        private void DibujarFondo(Graphics graphics, Rectangle area)
        {
            using (LinearGradientBrush fondo = new LinearGradientBrush(
                area,
                Color.FromArgb(13, 15, 29),
                Color.FromArgb(31, 22, 47),
                90f))
            {
                graphics.FillRectangle(fondo, area);
            }

            using (Pen cuadricula = new Pen(Color.FromArgb(18, ColorPrimario), 1f))
            {
                for (int x = area.Left + 36; x < area.Right; x += 36)
                    graphics.DrawLine(cuadricula, x, area.Top, x, area.Bottom);

                for (int y = area.Top + 36; y < area.Bottom; y += 36)
                    graphics.DrawLine(cuadricula, area.Left, y, area.Right, y);
            }
        }

        private void DibujarBarras(Graphics graphics, Rectangle area)
        {
            int margen = Math.Min(22, Math.Max(6, area.Width / 20));
            int separacion = Math.Max(1, area.Width / 180);

            int anchoDisponible = Math.Max(
                1,
                area.Width - margen * 2 -
                separacion * (frecuencias.Length - 1));

            int ancho = Math.Max(1, anchoDisponible / frecuencias.Length);

            int anchoTotal =
                frecuencias.Length * ancho +
                (frecuencias.Length - 1) * separacion;

            int inicioX = area.Left + (area.Width - anchoTotal) / 2;

            int baseY = area.Bottom -
                Math.Min(30, Math.Max(8, area.Height / 8));

            int alturaMaxima = Math.Max(2, baseY - area.Top - 8);

            using (Pen lineaBase = new Pen(Color.FromArgb(75, ColorPrimario), 1f))
            {
                graphics.DrawLine(
                    lineaBase,
                    inicioX,
                    baseY,
                    inicioX + anchoTotal,
                    baseY);
            }

            for (int i = 0; i < frecuencias.Length; i++)
            {
                float valor = Limitar(frecuencias[i], 0f, 1f);

                int altura = Math.Max(
                    2,
                    (int)(valor * alturaMaxima));

                int x = inicioX + i * (ancho + separacion);
                int y = baseY - altura;

                Color color = Mezclar(
                    ColorPrimario,
                    ColorSecundario,
                    i / (float)(frecuencias.Length - 1));

                Rectangle rectangulo = new Rectangle(x, y, ancho, altura);

                using (LinearGradientBrush pincel = new LinearGradientBrush(
                    rectangulo,
                    Color.FromArgb(235, color),
                    Color.FromArgb(125, Mezclar(color, Color.White, 0.35f)),
                    90f))
                {
                    graphics.FillRectangle(pincel, rectangulo);
                }

                using (Pen brillo = new Pen(Color.FromArgb(180, color), 1f))
                {
                    graphics.DrawLine(brillo, x, y, x + ancho, y);
                }
            }
        }

        private void DibujarFormaOnda(Graphics graphics, Rectangle area)
        {
            if (formaOnda == null || formaOnda.Length < 2)
                return;

            int centroY = area.Top + area.Height / 2;
            int margen = Math.Min(24, Math.Max(8, area.Height / 10));

            float altura = Math.Max(
                1f,
                (area.Height - margen * 2) * 0.48f);

            float pico = 0f;

            for (int i = 0; i < formaOnda.Length; i++)
                pico = Math.Max(pico, Math.Abs(formaOnda[i]));

            Point[] puntos = new Point[formaOnda.Length];

            for (int i = 0; i < formaOnda.Length; i++)
            {
                int x = area.Left + (int)Math.Round(
                    i * (area.Width - 1) /
                    (double)(formaOnda.Length - 1));

                float muestra = Limitar(formaOnda[i], -1f, 1f);

                int y = centroY - (int)(muestra * altura * 0.88f);

                puntos[i] = new Point(x, y);
            }

            using (Pen cuadricula = new Pen(Color.FromArgb(35, 180, 180, 200), 1f))
            {
                graphics.DrawLine(
                    cuadricula,
                    area.Left + 12,
                    centroY,
                    area.Right - 12,
                    centroY);

                for (int i = 1; i < 5; i++)
                {
                    int x = area.Left + i * area.Width / 5;

                    graphics.DrawLine(
                        cuadricula,
                        x,
                        area.Top + 10,
                        x,
                        area.Bottom - 10);
                }
            }

            if (pico < 0.0001f)
                return;

            using (GraphicsPath relleno = new GraphicsPath())
            {
                relleno.AddLines(puntos);

                relleno.AddLine(
                    puntos[puntos.Length - 1],
                    new Point(area.Right - 1, centroY));

                relleno.AddLine(
                    new Point(area.Right - 1, centroY),
                    new Point(area.Left, centroY));

                relleno.CloseFigure();

                using (LinearGradientBrush pincel = new LinearGradientBrush(
                    area,
                    Color.FromArgb(90, ColorPrimario),
                    Color.FromArgb(15, ColorSecundario),
                    90f))
                {
                    graphics.FillPath(pincel, relleno);
                }

                using (LinearGradientBrush degradado = new LinearGradientBrush(
                    area,
                    ColorPrimario,
                    ColorSecundario,
                    0f))
                using (Pen resplandor = new Pen(Color.FromArgb(55, ColorPrimario), 9f))
                using (Pen linea = new Pen(degradado, 2.8f))
                {
                    resplandor.LineJoin = LineJoin.Round;
                    linea.LineJoin = LineJoin.Round;

                    graphics.DrawLines(resplandor, puntos);
                    graphics.DrawLines(linea, puntos);
                }
            }

            using (SolidBrush raster = new SolidBrush(Color.FromArgb(110, ColorPrimario)))
            {
                for (int i = 1; i < puntos.Length; i++)
                {
                    foreach (Point punto in AlgoritmosGraficos.DDA(
                        puntos[i - 1],
                        puntos[i]))
                    {
                        if (area.Contains(punto))
                            graphics.FillRectangle(raster, punto.X, punto.Y, 1, 1);
                    }
                }
            }
        }

        private void DibujarFigurasGeometricas(Graphics graphics, Rectangle area)
        {
            Point centro = new Point(
                area.Left + area.Width / 2,
                area.Top + area.Height / 2);

            int dimension = Math.Min(area.Width, area.Height);

            int radio = Math.Max(
                2,
                (int)(dimension * (0.14f + nivel * 0.11f)));

            radio = Math.Min(radio, Math.Max(2, dimension / 3));

            using (SolidBrush pincelCirculo = new SolidBrush(
                Color.FromArgb(210, ColorPrimario)))
            using (SolidBrush pincelElipse = new SolidBrush(
                Color.FromArgb(190, ColorSecundario)))
            {
                foreach (Point punto in AlgoritmosGraficos.PuntoMedioCirculo(
                    centro,
                    radio))
                {
                    if (area.Contains(punto))
                        graphics.FillRectangle(pincelCirculo, punto.X, punto.Y, 2, 2);
                }

                foreach (Point punto in AlgoritmosGraficos.PuntoMedioCirculo(
                    centro,
                    Math.Max(1, (int)(radio * 1.35f))))
                {
                    if (area.Contains(punto))
                        graphics.FillRectangle(pincelElipse, punto.X, punto.Y, 1, 1);
                }

                foreach (Point punto in AlgoritmosGraficos.PuntoMedioElipse(
                    centro,
                    Math.Max(1, radio + dimension / 10),
                    Math.Max(1, (int)(radio * 0.62f))))
                {
                    if (area.Contains(punto))
                        graphics.FillRectangle(pincelElipse, punto.X, punto.Y, 2, 2);
                }
            }

            int lados = 6;
            Point[] poligono = new Point[lados];

            for (int i = 0; i < lados; i++)
            {
                double angulo =
                    Math.PI * 2 * i / lados - Math.PI / 2;

                PointF punto = new PointF(
                    centro.X + (float)(radio * 1.55 * Math.Cos(angulo)),
                    centro.Y + (float)(radio * 1.55 * Math.Sin(angulo)));

                PointF transformado = AlgoritmosGraficos.Transformar2D(
                    punto,
                    0.90f + nivel * 0.25f,
                    nivel * 0.30f,
                    centro,
                    new PointF(0f, -nivel * 12f));

                poligono[i] = Point.Round(transformado);
            }

            using (SolidBrush lineas = new SolidBrush(Color.FromArgb(80, ColorPrimario)))
            {
                foreach (Point vertice in poligono)
                {
                    foreach (Point punto in AlgoritmosGraficos.DDA(centro, vertice))
                    {
                        if (area.Contains(punto))
                            graphics.FillRectangle(lineas, punto.X, punto.Y, 1, 1);
                    }
                }
            }

            PointF[] recortado =
                AlgoritmosGraficos.RecortarPoligonoSutherlandHodgman(
                    Array.ConvertAll(
                        poligono,
                        punto => new PointF(punto.X, punto.Y)),
                    area);

            if (recortado.Length >= 3)
            {
                using (SolidBrush pincel = new SolidBrush(
                    Color.FromArgb(220, ColorSecundario)))
                {
                    for (int i = 0; i < recortado.Length; i++)
                    {
                        Point inicio = Point.Round(recortado[i]);

                        Point fin = Point.Round(
                            recortado[(i + 1) % recortado.Length]);

                        foreach (Point punto in AlgoritmosGraficos.Bresenham(
                            inicio,
                            fin))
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
            float amplitud = area.Height * (0.10f + nivel * 0.13f);

            using (Pen pen = new Pen(ColorPrimario, 2.5f))
            {
                for (int curva = 0; curva < 3; curva++)
                {
                    int bandaA = 3 + curva * 7;
                    int bandaB = 8 + curva * 7;

                    float respuestaA = frecuencias[bandaA];
                    float respuestaB = frecuencias[bandaB];

                    float baseY = area.Top +
                        area.Height * (0.28f + curva * 0.20f);

                    PointF p0 = new PointF(
                        area.Left + 25,
                        baseY);

                    PointF p1 = new PointF(
                        area.Left + area.Width * 0.32f,
                        baseY - amplitud * (0.45f + respuestaA));

                    PointF p2 = new PointF(
                        area.Left + area.Width * 0.68f,
                        baseY + amplitud * (0.45f + respuestaB));

                    PointF p3 = new PointF(
                        area.Right - 25,
                        baseY - amplitud * (respuestaA - respuestaB) * 0.5f);

                    PointF anterior = p0;

                    for (int i = 1; i <= 100; i++)
                    {
                        float t = i / 100f;

                        PointF actual = AlgoritmosGraficos.Bezier(
                            p0,
                            p1,
                            p2,
                            p3,
                            t);

                        pen.Color = Mezclar(
                            ColorPrimario,
                            ColorSecundario,
                            t);

                        graphics.DrawLine(pen, anterior, actual);

                        anterior = actual;
                    }
                }
            }

            List<PointF> puntosBSpline = new List<PointF>();

            int cantidadPuntos = frecuencias.Length;

            for (int i = 0; i < cantidadPuntos; i++)
            {
                float x = area.Left + 18 +
                    i * Math.Max(1, area.Width - 36) /
                    (float)(cantidadPuntos - 1);

                float y = area.Top + area.Height * 0.78f -
                    frecuencias[i] * area.Height * 0.42f;

                puntosBSpline.Add(new PointF(x, y));
            }

            if (puntosBSpline.Count >= 4)
            {
                PointF anterior = puntosBSpline[0];

                using (Pen penBSpline = new Pen(
                    Color.FromArgb(210, ColorSecundario),
                    2f))
                {
                    for (int i = 1; i <= 160; i++)
                    {
                        PointF actual = AlgoritmosGraficos.BSpline(
                            puntosBSpline,
                            i / 160f);

                        graphics.DrawLine(penBSpline, anterior, actual);

                        anterior = actual;
                    }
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

            int filas = Math.Max(1, Math.Min(maxFilas, historial.Length));

            Point[,] malla = new Point[filas, columnas];

            Point centro = new Point(
                area.Left + area.Width / 2,
                area.Top + area.Height / 2 + 25);

            float anchoSuperficie = area.Width * 0.80f;

            float distanciaEntreFilas = Math.Min(
                15f,
                area.Height * 0.035f);

            float alturaSuperficie = Math.Min(
                190f,
                area.Height * 0.44f);

            for (int fila = 0; fila < filas; fila++)
            {
                float[] frame = historial[historial.Length - filas + fila];

                if (frame == null || frame.Length == 0)
                    continue;

                float z = ((filas - 1) / 2f - fila) * distanciaEntreFilas;

                for (int columna = 0; columna < columnas; columna++)
                {
                    int indice = columna * (frame.Length - 1) /
                        (columnas - 1);

                    float amplitud = Limitar(frame[indice], 0f, 1f);

                    float x =
                        (columna / (float)(columnas - 1) - 0.5f) *
                        anchoSuperficie;

                    float y = 48f - amplitud * alturaSuperficie;

                    PointF punto3D = AlgoritmosGraficos.Transformar3D(
                        new PointF(x, y),
                        z,
                        -0.58f,
                        0.32f,
                        nivel * 0.08f,
                        1f,
                        0f,
                        0f,
                        0f,
                        650f,
                        500f);

                    malla[fila, columna] = new Point(
                        centro.X + (int)Math.Round(punto3D.X),
                        centro.Y - (int)Math.Round(punto3D.Y));
                }
            }

            int margenRecorte = Math.Min(
                10,
                Math.Max(0, (Math.Min(area.Width, area.Height) - 1) / 2));

            Rectangle limites = Rectangle.Inflate(
                area,
                -margenRecorte,
                -margenRecorte);

            if (limites.Width <= 0 || limites.Height <= 0)
                limites = area;

            Color tonoMalla = Mezclar(
                ColorPrimario,
                ColorSecundario,
                0.38f);

            using (Pen brillo = new Pen(Color.FromArgb(35, tonoMalla), 6f))
            using (Pen lineasFondo = new Pen(Color.FromArgb(115, tonoMalla), 1f))
            using (Pen lineaFrontal = new Pen(Color.FromArgb(245, ColorPrimario), 2f))
            {
                for (int fila = 0; fila < filas; fila++)
                {
                    Color colorFila = Mezclar(
                        Color.FromArgb(65, 105, 110, 125),
                        tonoMalla,
                        (fila + 1f) / filas);

                    using (Pen lineaFila = new Pen(colorFila, 1f))
                    {
                        for (int columna = 0; columna < columnas - 1; columna++)
                        {
                            Point inicio = malla[fila, columna];
                            Point fin = malla[fila, columna + 1];

                            DibujarLineaRecortada(
                                graphics,
                                inicio,
                                fin,
                                limites,
                                brillo);

                            DibujarLineaRecortada(
                                graphics,
                                inicio,
                                fin,
                                limites,
                                fila == filas - 1
                                    ? lineaFrontal
                                    : lineaFila);
                        }
                    }
                }

                for (int columna = 0; columna < columnas; columna += 2)
                {
                    for (int fila = 0; fila < filas - 1; fila++)
                    {
                        Point inicio = malla[fila, columna];
                        Point fin = malla[fila + 1, columna];

                        DibujarLineaRecortada(
                            graphics,
                            inicio,
                            fin,
                            limites,
                            brillo);

                        DibujarLineaRecortada(
                            graphics,
                            inicio,
                            fin,
                            limites,
                            lineasFondo);
                    }
                }
            }

            using (Pen eje = new Pen(Color.FromArgb(135, tonoMalla), 1f))
            using (SolidBrush etiqueta = new SolidBrush(
                Color.FromArgb(210, Color.White)))
            using (Font fuente = new Font(
                "Segoe UI",
                8F,
                FontStyle.Bold))
            {
                graphics.DrawLine(
                    eje,
                    area.Left + 16,
                    area.Bottom - 30,
                    area.Left + 68,
                    area.Bottom - 30);

                graphics.DrawString(
                    "FRECUENCIA",
                    fuente,
                    etiqueta,
                    area.Left + 74,
                    area.Bottom - 38);

                graphics.DrawString(
                    "TIEMPO",
                    fuente,
                    etiqueta,
                    area.Left + 14,
                    area.Top + 12);

                graphics.DrawString(
                    "AMPLITUD",
                    fuente,
                    etiqueta,
                    area.Right - 83,
                    area.Top + 12);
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
                inicio,
                fin,
                limites,
                out Point inicioVisible,
                out Point finVisible))
            {
                graphics.DrawLine(
                    pen,
                    inicioVisible,
                    finVisible);
            }
        }

        private void DibujarRecorteDecorativo(Graphics graphics, Rectangle area)
        {
            if (area.Width <= 30 || area.Height <= 30)
                return;

            Rectangle limite = Rectangle.Inflate(area, -15, -15);

            using (Pen recorte = new Pen(
                Color.FromArgb(65, ColorPrimario),
                1f))
            {
                graphics.DrawRectangle(recorte, limite);
            }
        }

        private static Color Mezclar(
            Color origen,
            Color destino,
            float proporcion)
        {
            proporcion = Limitar(proporcion, 0f, 1f);

            return Color.FromArgb(
                (int)(origen.A + (destino.A - origen.A) * proporcion),
                (int)(origen.R + (destino.R - origen.R) * proporcion),
                (int)(origen.G + (destino.G - origen.G) * proporcion),
                (int)(origen.B + (destino.B - origen.B) * proporcion));
        }

        private static float Limitar(
            float valor,
            float minimo,
            float maximo)
        {
            if (float.IsNaN(valor) || float.IsInfinity(valor))
                return minimo;

            return Math.Max(minimo, Math.Min(maximo, valor));
        }
    }
}