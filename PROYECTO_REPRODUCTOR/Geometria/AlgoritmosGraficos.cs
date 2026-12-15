
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;

namespace PROYECTO_REPRODUCTOR.Geometria
{
    public static class AlgoritmosGraficos
    {
        // =====================================================
        // 1. ALGORITMO DDA
        // Dibuja una linea calculando incrementos en X e Y.
        // =====================================================
        public static IEnumerable<Point> DDA(Point inicio, Point fin)
        {
            int dx = fin.X - inicio.X;
            int dy = fin.Y - inicio.Y;

            int pasos = Math.Max(Math.Abs(dx), Math.Abs(dy));

            if (pasos == 0)
            {
                yield return inicio;
                yield break;
            }

            float x = inicio.X;
            float y = inicio.Y;

            float incrementoX = dx / (float)pasos;
            float incrementoY = dy / (float)pasos;

            for (int i = 0; i <= pasos; i++)
            {
                yield return new Point(
                    (int)Math.Round(x),
                    (int)Math.Round(y));

                x += incrementoX;
                y += incrementoY;
            }
        }

        // =====================================================
        // 2. ALGORITMO BRESENHAM
        // Dibuja lineas usando operaciones enteras.
        // =====================================================
        public static IEnumerable<Point> Bresenham(Point inicio, Point fin)
        {
            int x = inicio.X;
            int y = inicio.Y;

            int dx = Math.Abs(fin.X - inicio.X);
            int sx = inicio.X < fin.X ? 1 : -1;

            int dy = -Math.Abs(fin.Y - inicio.Y);
            int sy = inicio.Y < fin.Y ? 1 : -1;

            int error = dx + dy;

            while (true)
            {
                yield return new Point(x, y);

                if (x == fin.X && y == fin.Y)
                    yield break;

                int doble = 2 * error;

                if (doble >= dy)
                {
                    error += dy;
                    x += sx;
                }

                if (doble <= dx)
                {
                    error += dx;
                    y += sy;
                }
            }
        }

        // =====================================================
        // 3. CIRCULO - ALGORITMO DEL PUNTO MEDIO
        // =====================================================
        public static IEnumerable<Point> PuntoMedioCirculo(
            Point centro, int radio)
        {
            if (radio < 0)
                yield break;

            if (radio == 0)
            {
                yield return centro;
                yield break;
            }

            int x = 0;
            int y = radio;
            int p = 1 - radio;

            while (x <= y)
            {
                yield return new Point(centro.X + x, centro.Y + y);
                yield return new Point(centro.X - x, centro.Y + y);
                yield return new Point(centro.X + x, centro.Y - y);
                yield return new Point(centro.X - x, centro.Y - y);
                yield return new Point(centro.X + y, centro.Y + x);
                yield return new Point(centro.X - y, centro.Y + x);
                yield return new Point(centro.X + y, centro.Y - x);
                yield return new Point(centro.X - y, centro.Y - x);

                x++;

                if (p < 0)
                {
                    p += 2 * x + 1;
                }
                else
                {
                    y--;
                    p += 2 * (x - y) + 1;
                }
            }
        }

        // =====================================================
        // 4. ELIPSE - ALGORITMO DEL PUNTO MEDIO
        // =====================================================
        public static IEnumerable<Point> PuntoMedioElipse(
            Point centro, int rx, int ry)
        {
            if (rx < 0 || ry < 0)
                yield break;

            if (rx == 0)
            {
                for (int vertical = -ry; vertical <= ry; vertical++)
                    yield return new Point(
                        centro.X, centro.Y + vertical);

                yield break;
            }

            if (ry == 0)
            {
                for (int horizontal = -rx; horizontal <= rx; horizontal++)
                    yield return new Point(
                        centro.X + horizontal, centro.Y);

                yield break;
            }

            double rx2 = (double)rx * rx;
            double ry2 = (double)ry * ry;

            double x = 0;
            double y = ry;

            double dx = 0;
            double dy = 2 * rx2 * y;

            double decision =
                ry2 - rx2 * ry + 0.25 * rx2;

            // Primera region de la elipse.
            while (dx < dy)
            {
                foreach (Point punto in PuntosSimetricosElipse(
                    centro, (int)x, (int)y))
                {
                    yield return punto;
                }

                x++;
                dx += 2 * ry2;

                if (decision < 0)
                {
                    decision += ry2 + dx;
                }
                else
                {
                    y--;
                    dy -= 2 * rx2;
                    decision += ry2 + dx - dy;
                }
            }

            // Segunda region de la elipse.
            decision =
                ry2 * (x + 0.5) * (x + 0.5) +
                rx2 * (y - 1) * (y - 1) -
                rx2 * ry2;

            while (y >= 0)
            {
                foreach (Point punto in PuntosSimetricosElipse(
                    centro, (int)x, (int)y))
                {
                    yield return punto;
                }

                y--;
                dy -= 2 * rx2;

                if (decision > 0)
                {
                    decision += rx2 - dy;
                }
                else
                {
                    x++;
                    dx += 2 * ry2;
                    decision += rx2 - dy + dx;
                }
            }
        }

        private static IEnumerable<Point> PuntosSimetricosElipse(
            Point centro, int x, int y)
        {
            yield return new Point(centro.X + x, centro.Y + y);
            yield return new Point(centro.X - x, centro.Y + y);
            yield return new Point(centro.X + x, centro.Y - y);
            yield return new Point(centro.X - x, centro.Y - y);
        }

        // =====================================================
        // 5. FLOOD FILL
        // Rellena una region conectada de una imagen.
        // =====================================================
        public static void FloodFill(
            Bitmap bitmap,
            Point semilla,
            Color reemplazar,
            Color nuevo)
        {
            if (bitmap == null ||
                bitmap.Width <= 0 ||
                bitmap.Height <= 0 ||
                semilla.X < 0 ||
                semilla.Y < 0 ||
                semilla.X >= bitmap.Width ||
                semilla.Y >= bitmap.Height)
            {
                return;
            }

            if (reemplazar.ToArgb() == nuevo.ToArgb())
                return;

            if (bitmap.GetPixel(
                semilla.X, semilla.Y).ToArgb() != reemplazar.ToArgb())
            {
                return;
            }

            Stack<Point> pila = new Stack<Point>();

            // Se cambia el color al insertar el punto.
            // Asi evitamos agregar varias veces el mismo pixel.
            bitmap.SetPixel(semilla.X, semilla.Y, nuevo);
            pila.Push(semilla);

            while (pila.Count > 0)
            {
                Point punto = pila.Pop();

                AgregarPixelFloodFill(
                    bitmap, pila,
                    punto.X + 1, punto.Y,
                    reemplazar, nuevo);

                AgregarPixelFloodFill(
                    bitmap, pila,
                    punto.X - 1, punto.Y,
                    reemplazar, nuevo);

                AgregarPixelFloodFill(
                    bitmap, pila,
                    punto.X, punto.Y + 1,
                    reemplazar, nuevo);

                AgregarPixelFloodFill(
                    bitmap, pila,
                    punto.X, punto.Y - 1,
                    reemplazar, nuevo);
            }
        }

        private static void AgregarPixelFloodFill(
            Bitmap bitmap,
            Stack<Point> pila,
            int x,
            int y,
            Color reemplazar,
            Color nuevo)
        {
            if (x < 0 || y < 0 ||
                x >= bitmap.Width || y >= bitmap.Height)
            {
                return;
            }

            if (bitmap.GetPixel(x, y).ToArgb() != reemplazar.ToArgb())
                return;

            bitmap.SetPixel(x, y, nuevo);
            pila.Push(new Point(x, y));
        }

        // =====================================================
        // 6. CURVA BEZIER CUBICA
        // Utiliza cuatro puntos de control.
        // =====================================================
        public static PointF Bezier(
            PointF p0,
            PointF p1,
            PointF p2,
            PointF p3,
            float t)
        {
            float u = 1f - t;

            float w1 = u * u * u;
            float w2 = 3f * u * u * t;
            float w3 = 3f * u * t * t;
            float w4 = t * t * t;

            return new PointF(
                w1 * p0.X + w2 * p1.X +
                w3 * p2.X + w4 * p3.X,

                w1 * p0.Y + w2 * p1.Y +
                w3 * p2.Y + w4 * p3.Y);
        }

        // =====================================================
        // 7. CURVA B-SPLINE CUBICA
        // =====================================================
        public static PointF BSpline(
            IList<PointF> puntos, float t)
        {
            if (puntos == null || puntos.Count == 0)
                return PointF.Empty;

            if (puntos.Count == 1)
                return puntos[0];

            float longitud = puntos.Count - 1;

            t = Math.Max(0f, Math.Min(1f, t));

            float posicion = t * longitud;

            int indice = Math.Min(
                (int)Math.Floor(posicion),
                puntos.Count - 2);

            float local = posicion - indice;

            PointF p0 = puntos[Math.Max(0, indice - 1)];
            PointF p1 = puntos[indice];

            PointF p2 = puntos[Math.Min(
                puntos.Count - 1, indice + 1)];

            PointF p3 = puntos[Math.Min(
                puntos.Count - 1, indice + 2)];

            float u = local;
            float um = 1f - u;

            float w0 = um * um * um / 6f;
            float w1 = (3f * u * u * u -
                        6f * u * u + 4f) / 6f;

            float w2 = (-3f * u * u * u +
                        3f * u * u + 3f * u + 1f) / 6f;

            float w3 = u * u * u / 6f;

            return new PointF(
                w0 * p0.X + w1 * p1.X +
                w2 * p2.X + w3 * p3.X,

                w0 * p0.Y + w1 * p1.Y +
                w2 * p2.Y + w3 * p3.Y);
        }

        // =====================================================
        // 8. COHEN-SUTHERLAND PARA COMPROBAR PUNTOS
        // =====================================================
        public static bool CohenSutherland(
            Point punto, Rectangle limites)
        {
            if (limites.Width <= 0 || limites.Height <= 0)
                return false;

            return limites.Contains(punto);
        }

        // =====================================================
        // 9. COHEN-SUTHERLAND PARA RECORTAR LINEAS
        // =====================================================
        public static bool CohenSutherland(
            Point inicio,
            Point fin,
            Rectangle limites,
            out Point inicioRecortado,
            out Point finRecortado)
        {
            inicioRecortado = inicio;
            finRecortado = fin;

            if (limites.Width <= 0 || limites.Height <= 0)
                return false;

            // Rectangle utiliza el borde derecho e inferior
            // como limites exclusivos.
            double izquierda = limites.Left;
            double derecha = limites.Right - 1;
            double superior = limites.Top;
            double inferior = limites.Bottom - 1;

            double x0 = inicio.X;
            double y0 = inicio.Y;
            double x1 = fin.X;
            double y1 = fin.Y;

            for (int iteracion = 0; iteracion < 16; iteracion++)
            {
                int codigoInicio = ObtenerCodigoRegion(
                    x0, y0, izquierda, derecha, superior, inferior);

                int codigoFin = ObtenerCodigoRegion(
                    x1, y1, izquierda, derecha, superior, inferior);

                if ((codigoInicio | codigoFin) == 0)
                {
                    inicioRecortado = new Point(
                        Limitar((int)Math.Round(x0),
                            limites.Left, limites.Right - 1),
                        Limitar((int)Math.Round(y0),
                            limites.Top, limites.Bottom - 1));

                    finRecortado = new Point(
                        Limitar((int)Math.Round(x1),
                            limites.Left, limites.Right - 1),
                        Limitar((int)Math.Round(y1),
                            limites.Top, limites.Bottom - 1));

                    return true;
                }

                if ((codigoInicio & codigoFin) != 0)
                    return false;

                int codigoExterior =
                    codigoInicio != 0 ? codigoInicio : codigoFin;

                double x = 0;
                double y = 0;

                if ((codigoExterior & 8) != 0)
                {
                    if (Math.Abs(y1 - y0) < 0.0000001)
                        return false;

                    x = x0 + (x1 - x0) *
                        (inferior - y0) / (y1 - y0);

                    y = inferior;
                }
                else if ((codigoExterior & 4) != 0)
                {
                    if (Math.Abs(y1 - y0) < 0.0000001)
                        return false;

                    x = x0 + (x1 - x0) *
                        (superior - y0) / (y1 - y0);

                    y = superior;
                }
                else if ((codigoExterior & 2) != 0)
                {
                    if (Math.Abs(x1 - x0) < 0.0000001)
                        return false;

                    y = y0 + (y1 - y0) *
                        (derecha - x0) / (x1 - x0);

                    x = derecha;
                }
                else
                {
                    if (Math.Abs(x1 - x0) < 0.0000001)
                        return false;

                    y = y0 + (y1 - y0) *
                        (izquierda - x0) / (x1 - x0);

                    x = izquierda;
                }

                if (codigoExterior == codigoInicio)
                {
                    x0 = x;
                    y0 = y;
                }
                else
                {
                    x1 = x;
                    y1 = y;
                }
            }

            return false;
        }

        private static int ObtenerCodigoRegion(
            double x,
            double y,
            double izquierda,
            double derecha,
            double superior,
            double inferior)
        {
            int codigo = 0;

            if (x < izquierda)
                codigo |= 1;
            else if (x > derecha)
                codigo |= 2;

            if (y < superior)
                codigo |= 4;
            else if (y > inferior)
                codigo |= 8;

            return codigo;
        }

        private static int Limitar(int valor, int minimo, int maximo)
        {
            return Math.Max(minimo, Math.Min(maximo, valor));
        }

        // =====================================================
        // 10. SUTHERLAND-HODGMAN
        // Recorta un poligono dentro de un rectangulo.
        // =====================================================
        public static PointF[] RecortarPoligonoSutherlandHodgman(
            IList<PointF> poligono,
            Rectangle limites)
        {
            if (poligono == null ||
                poligono.Count == 0 ||
                limites.Width <= 0 ||
                limites.Height <= 0)
            {
                return new PointF[0];
            }

            float izquierda = limites.Left;
            float derecha = limites.Right - 1;
            float superior = limites.Top;
            float inferior = limites.Bottom - 1;

            List<PointF> salida = new List<PointF>(poligono);

            // Borde izquierdo.
            salida = RecortarPorBorde(
                salida,
                punto => punto.X >= izquierda,
                (a, b) => InterseccionBorde(
                    a, b, izquierda, true));

            // Borde derecho.
            salida = RecortarPorBorde(
                salida,
                punto => punto.X <= derecha,
                (a, b) => InterseccionBorde(
                    a, b, derecha, true));

            // Borde superior.
            salida = RecortarPorBorde(
                salida,
                punto => punto.Y >= superior,
                (a, b) => InterseccionBorde(
                    a, b, superior, false));

            // Borde inferior.
            salida = RecortarPorBorde(
                salida,
                punto => punto.Y <= inferior,
                (a, b) => InterseccionBorde(
                    a, b, inferior, false));

            return salida.ToArray();
        }

        private static PointF InterseccionBorde(
            PointF previo,
            PointF actual,
            float coordenada,
            bool esVertical)
        {
            if (esVertical)
            {
                if (Math.Abs(actual.X - previo.X) < 0.0001f)
                    return new PointF(coordenada, previo.Y);

                float t = (coordenada - previo.X) /
                          (actual.X - previo.X);

                return new PointF(
                    coordenada,
                    previo.Y + t * (actual.Y - previo.Y));
            }

            if (Math.Abs(actual.Y - previo.Y) < 0.0001f)
                return new PointF(previo.X, coordenada);

            float ty = (coordenada - previo.Y) /
                       (actual.Y - previo.Y);

            return new PointF(
                previo.X + ty * (actual.X - previo.X),
                coordenada);
        }

        private static List<PointF> RecortarPorBorde(
            List<PointF> entrada,
            Func<PointF, bool> dentro,
            Func<PointF, PointF, PointF> interseccion)
        {
            if (entrada.Count == 0)
                return entrada;

            List<PointF> salida = new List<PointF>();

            PointF previo = entrada[entrada.Count - 1];
            bool previoDentro = dentro(previo);

            foreach (PointF actual in entrada)
            {
                bool actualDentro = dentro(actual);

                if (actualDentro != previoDentro)
                    salida.Add(interseccion(previo, actual));

                if (actualDentro)
                    salida.Add(actual);

                previo = actual;
                previoDentro = actualDentro;
            }

            return salida;
        }

        // =====================================================
        // 11. TRANSFORMACIONES GEOMETRICAS 2D
        // Escalado y rotacion respecto a un centro.
        // El angulo se expresa en radianes.
        // =====================================================
        public static PointF Transformar2D(
            PointF punto,
            float escala,
            float angulo,
            PointF centro)
        {
            float coseno = (float)Math.Cos(angulo);
            float seno = (float)Math.Sin(angulo);

            float x = punto.X - centro.X;
            float y = punto.Y - centro.Y;

            return new PointF(
                centro.X + escala * (x * coseno - y * seno),
                centro.Y + escala * (x * seno + y * coseno));
        }

        public static PointF Transformar2D(
            PointF punto,
            float escala,
            float angulo,
            PointF centro,
            PointF desplazamiento)
        {
            PointF transformado = Transformar2D(
                punto, escala, angulo, centro);

            return new PointF(
                transformado.X + desplazamiento.X,
                transformado.Y + desplazamiento.Y);
        }

        // =====================================================
        // 12. TRANSFORMACION 3D Y PROYECCION EN PERSPECTIVA
        // =====================================================
        public static PointF Transformar3D(
            PointF punto,
            float anguloX,
            float anguloY,
            float profundidad)
        {
            float cosX = (float)Math.Cos(anguloX);
            float sinX = (float)Math.Sin(anguloX);

            float cosY = (float)Math.Cos(anguloY);
            float sinY = (float)Math.Sin(anguloY);

            // Rotacion alrededor del eje Y.
            float xRotado =
                punto.X * cosY - profundidad * sinY;

            float zRotado =
                punto.X * sinY + profundidad * cosY;

            // Rotacion alrededor del eje X.
            float yRotado =
                punto.Y * cosX - zRotado * sinX;

            zRotado =
                punto.Y * sinX + zRotado * cosX;

            // Proyeccion en perspectiva.
            const float distanciaCamara = 650f;
            const float distanciaFocal = 500f;

            float distancia = distanciaCamara + zRotado;

            if (distancia < 1f)
                distancia = 1f;

            float escala = distanciaFocal / distancia;

            return new PointF(
                xRotado * escala,
                yRotado * escala);
        }
    }
}
