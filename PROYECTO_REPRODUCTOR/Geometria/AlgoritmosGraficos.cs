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

                int dobleError = 2 * error;

                if (dobleError >= dy)
                {
                    error += dy;
                    x += sx;
                }

                if (dobleError <= dx)
                {
                    error += dx;
                    y += sy;
                }
            }
        }

        public static IEnumerable<Point> PuntoMedioCirculo(Point centro, int radio)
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
            int decision = 1 - radio;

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

                if (decision < 0)
                {
                    decision += 2 * x + 1;
                }
                else
                {
                    y--;
                    decision += 2 * (x - y) + 1;
                }
            }
        }

        public static IEnumerable<Point> PuntoMedioElipse(Point centro, int rx, int ry)
        {
            if (rx < 0 || ry < 0)
                yield break;

            if (rx == 0)
            {
                for (int vertical = -ry; vertical <= ry; vertical++)
                    yield return new Point(centro.X, centro.Y + vertical);

                yield break;
            }

            if (ry == 0)
            {
                for (int horizontal = -rx; horizontal <= rx; horizontal++)
                    yield return new Point(centro.X + horizontal, centro.Y);

                yield break;
            }

            double rx2 = (double)rx * rx;
            double ry2 = (double)ry * ry;

            double x = 0;
            double y = ry;

            double dx = 0;
            double dy = 2 * rx2 * y;

            double decision = ry2 - rx2 * ry + 0.25 * rx2;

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

            decision = ry2 * (x + 0.5) * (x + 0.5)
                + rx2 * (y - 1) * (y - 1)
                - rx2 * ry2;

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

        public static void FloodFill(
            Bitmap bitmap,
            Point semilla,
            Color reemplazar,
            Color nuevo)
        {
            if (bitmap == null)
                return;

            if (semilla.X < 0 || semilla.Y < 0 ||
                semilla.X >= bitmap.Width || semilla.Y >= bitmap.Height)
            {
                return;
            }

            int colorOriginal = reemplazar.ToArgb();

            if (colorOriginal == nuevo.ToArgb())
                return;

            Stack<Point> pila = new Stack<Point>();
            pila.Push(semilla);

            while (pila.Count > 0)
            {
                Point punto = pila.Pop();

                AgregarPixelFloodFill(
                    bitmap,
                    punto,
                    pila,
                    colorOriginal,
                    nuevo);
            }
        }

        private static void AgregarPixelFloodFill(
            Bitmap bitmap,
            Point punto,
            Stack<Point> pila,
            int colorOriginal,
            Color nuevo)
        {
            if (punto.X < 0 || punto.Y < 0 ||
                punto.X >= bitmap.Width || punto.Y >= bitmap.Height)
            {
                return;
            }

            if (bitmap.GetPixel(punto.X, punto.Y).ToArgb() != colorOriginal)
                return;

            bitmap.SetPixel(punto.X, punto.Y, nuevo);

            pila.Push(new Point(punto.X + 1, punto.Y));
            pila.Push(new Point(punto.X - 1, punto.Y));
            pila.Push(new Point(punto.X, punto.Y + 1));
            pila.Push(new Point(punto.X, punto.Y - 1));
        }

        public static PointF Bezier(
            PointF p0,
            PointF p1,
            PointF p2,
            PointF p3,
            float t)
        {
            if (float.IsNaN(t))
                t = 0f;

            t = Limitar(t, 0f, 1f);

            float u = 1f - t;

            float w1 = u * u * u;
            float w2 = 3f * u * u * t;
            float w3 = 3f * u * t * t;
            float w4 = t * t * t;

            float x =
                w1 * p0.X +
                w2 * p1.X +
                w3 * p2.X +
                w4 * p3.X;

            float y =
                w1 * p0.Y +
                w2 * p1.Y +
                w3 * p2.Y +
                w4 * p3.Y;

            return new PointF(x, y);
        }

        public static PointF BSpline(IList<PointF> puntos, float t)
        {
            if (puntos == null || puntos.Count == 0)
                return PointF.Empty;

            if (puntos.Count == 1)
                return puntos[0];

            if (float.IsNaN(t))
                t = 0f;

            t = Limitar(t, 0f, 1f);

            if (t <= 0f)
                return puntos[0];

            if (t >= 1f)
                return puntos[puntos.Count - 1];

            int n = puntos.Count - 1;
            int grado = Math.Min(3, n);

            int cantidadNudos = n + grado + 2;
            float[] nudos = new float[cantidadNudos];

            for (int i = 0; i <= grado; i++)
                nudos[i] = 0f;

            for (int i = grado + 1; i <= n; i++)
            {
                nudos[i] = (float)(i - grado) /
                    (n - grado + 1);
            }

            for (int i = n + 1; i < cantidadNudos; i++)
                nudos[i] = 1f;

            int k = grado;

            while (k < n && !(t >= nudos[k] && t < nudos[k + 1]))
                k++;

            PointF[] d = new PointF[grado + 1];

            for (int j = 0; j <= grado; j++)
                d[j] = puntos[k - grado + j];

            for (int r = 1; r <= grado; r++)
            {
                for (int j = grado; j >= r; j--)
                {
                    int indice = k - grado + j;

                    float denominador =
                        nudos[indice + grado - r + 1] -
                        nudos[indice];

                    float alpha = denominador == 0f
                        ? 0f
                        : (t - nudos[indice]) / denominador;

                    alpha = Limitar(alpha, 0f, 1f);

                    d[j] = new PointF(
                        (1f - alpha) * d[j - 1].X + alpha * d[j].X,
                        (1f - alpha) * d[j - 1].Y + alpha * d[j].Y);
                }
            }

            return d[grado];
        }

        public static bool CohenSutherland(Point punto, Rectangle limites)
        {
            return punto.X >= limites.Left &&
                   punto.X <= limites.Right &&
                   punto.Y >= limites.Top &&
                   punto.Y <= limites.Bottom;
        }

        public static bool CohenSutherland(
            Point inicio,
            Point fin,
            Rectangle limites,
            out Point inicioRecortado,
            out Point finRecortado)
        {
            inicioRecortado = inicio;
            finRecortado = fin;

            int codigoInicio = ObtenerCodigoRegion(inicioRecortado, limites);
            int codigoFin = ObtenerCodigoRegion(finRecortado, limites);

            while (true)
            {
                if ((codigoInicio | codigoFin) == 0)
                    return true;

                if ((codigoInicio & codigoFin) != 0)
                    return false;

                int codigoExterior =
                    codigoInicio != 0 ? codigoInicio : codigoFin;

                Point interseccion;

                if ((codigoExterior & 4) != 0)
                {
                    interseccion = InterseccionHorizontal(
                        inicioRecortado,
                        finRecortado,
                        limites.Top);
                }
                else if ((codigoExterior & 8) != 0)
                {
                    interseccion = InterseccionHorizontal(
                        inicioRecortado,
                        finRecortado,
                        limites.Bottom);
                }
                else if ((codigoExterior & 2) != 0)
                {
                    interseccion = InterseccionVertical(
                        inicioRecortado,
                        finRecortado,
                        limites.Right);
                }
                else
                {
                    interseccion = InterseccionVertical(
                        inicioRecortado,
                        finRecortado,
                        limites.Left);
                }

                if (codigoExterior == codigoInicio)
                {
                    inicioRecortado = interseccion;
                    codigoInicio = ObtenerCodigoRegion(
                        inicioRecortado, limites);
                }
                else
                {
                    finRecortado = interseccion;
                    codigoFin = ObtenerCodigoRegion(
                        finRecortado, limites);
                }
            }
        }

        private static int ObtenerCodigoRegion(Point punto, Rectangle limites)
        {
            int codigo = 0;

            if (punto.X < limites.Left)
                codigo |= 1;
            else if (punto.X > limites.Right)
                codigo |= 2;

            if (punto.Y < limites.Top)
                codigo |= 4;
            else if (punto.Y > limites.Bottom)
                codigo |= 8;

            return codigo;
        }

        private static Point InterseccionVertical(
            Point inicio,
            Point fin,
            int x)
        {
            if (fin.X == inicio.X)
                return new Point(x, inicio.Y);

            float t = (x - inicio.X) /
                (float)(fin.X - inicio.X);

            int y = (int)Math.Round(
                inicio.Y + t * (fin.Y - inicio.Y));

            return new Point(x, y);
        }

        private static Point InterseccionHorizontal(
            Point inicio,
            Point fin,
            int y)
        {
            if (fin.Y == inicio.Y)
                return new Point(inicio.X, y);

            float t = (y - inicio.Y) /
                (float)(fin.Y - inicio.Y);

            int x = (int)Math.Round(
                inicio.X + t * (fin.X - inicio.X));

            return new Point(x, y);
        }

        public static PointF[] RecortarPoligonoSutherlandHodgman(
            IList<PointF> poligono,
            Rectangle limites)
        {
            if (poligono == null || poligono.Count < 3)
                return new PointF[0];

            List<PointF> salida = new List<PointF>(poligono);

            salida = RecortarPorBorde(
                salida,
                punto => punto.X >= limites.Left,
                (a, b) => InterseccionBorde(a, b, limites.Left, true));

            salida = RecortarPorBorde(
                salida,
                punto => punto.X <= limites.Right,
                (a, b) => InterseccionBorde(a, b, limites.Right, true));

            salida = RecortarPorBorde(
                salida,
                punto => punto.Y >= limites.Top,
                (a, b) => InterseccionBorde(a, b, limites.Top, false));

            salida = RecortarPorBorde(
                salida,
                punto => punto.Y <= limites.Bottom,
                (a, b) => InterseccionBorde(a, b, limites.Bottom, false));

            if (salida.Count < 3)
                return new PointF[0];

            return salida.ToArray();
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
                punto,
                escala,
                angulo,
                centro);

            return new PointF(
                transformado.X + desplazamiento.X,
                transformado.Y + desplazamiento.Y);
        }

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

            float xRotado = punto.X * cosY - profundidad * sinY;
            float zRotado = punto.X * sinY + profundidad * cosY;

            float yRotado = punto.Y * cosX - zRotado * sinX;
            zRotado = punto.Y * sinX + zRotado * cosX;

            const float distanciaCamara = 650f;
            const float distanciaFocal = 500f;

            float distancia = distanciaCamara + zRotado;

            if (distancia < 1f)
                distancia = 1f;

            float factorEscala = distanciaFocal / distancia;

            return new PointF(
                xRotado * factorEscala,
                yRotado * factorEscala);
        }

        public static PointF Transformar3D(
            PointF punto,
            float profundidad,
            float anguloX,
            float anguloY,
            float anguloZ,
            float escala,
            float desplazamientoX,
            float desplazamientoY,
            float desplazamientoZ,
            float distanciaCamara,
            float distanciaFocal)
        {
            float x = punto.X * escala;
            float y = punto.Y * escala;
            float z = profundidad * escala;

            float cosX = (float)Math.Cos(anguloX);
            float sinX = (float)Math.Sin(anguloX);

            float yRotado = y * cosX - z * sinX;
            float zRotado = y * sinX + z * cosX;

            float cosY = (float)Math.Cos(anguloY);
            float sinY = (float)Math.Sin(anguloY);

            float xRotado = x * cosY - zRotado * sinY;
            zRotado = x * sinY + zRotado * cosY;

            float cosZ = (float)Math.Cos(anguloZ);
            float sinZ = (float)Math.Sin(anguloZ);

            float xFinal = xRotado * cosZ - yRotado * sinZ;
            float yFinal = xRotado * sinZ + yRotado * cosZ;

            xFinal += desplazamientoX;
            yFinal += desplazamientoY;
            zRotado += desplazamientoZ;

            float distancia = distanciaCamara + zRotado;

            if (distancia < 1f)
                distancia = 1f;

            float factorPerspectiva = distanciaFocal / distancia;

            return new PointF(
                xFinal * factorPerspectiva,
                yFinal * factorPerspectiva);
        }

        private static float Limitar(float valor, float minimo, float maximo)
        {
            return Math.Max(minimo, Math.Min(maximo, valor));
        }
    }
}