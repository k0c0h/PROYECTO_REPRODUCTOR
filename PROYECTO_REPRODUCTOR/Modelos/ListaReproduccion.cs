using System;
using System.Collections.Generic;

namespace PROYECTO_REPRODUCTOR.Modelos
{
    public sealed class ListaReproduccion
    {
        private readonly List<Cancion> canciones = new List<Cancion>();

        public IReadOnlyList<Cancion> Canciones => canciones;
        public int IndiceActual { get; private set; } = -1;

        public Cancion Actual
        {
            get { return ObtenerEn(IndiceActual); }
        }

        public void Agregar(Cancion cancion)
        {
            if (cancion == null)
                throw new ArgumentNullException(nameof(cancion));

            canciones.Add(cancion);

            if (IndiceActual == -1)
                IndiceActual = 0;
        }

        public void AgregarRango(IEnumerable<Cancion> nuevasCanciones)
        {
            if (nuevasCanciones == null)
                throw new ArgumentNullException(nameof(nuevasCanciones));

            foreach (Cancion cancion in nuevasCanciones)
                Agregar(cancion);
        }

        public Cancion Eliminar(int indice)
        {
            if (indice < 0 || indice >= canciones.Count)
                return null;

            Cancion eliminada = canciones[indice];
            canciones.RemoveAt(indice);

            if (canciones.Count == 0)
                IndiceActual = -1;
            else if (indice < IndiceActual)
                IndiceActual--;
            else if (indice == IndiceActual)
                IndiceActual = Math.Min(indice, canciones.Count - 1);

            return eliminada;
        }

        public void Limpiar()
        {
            canciones.Clear();
            IndiceActual = -1;
        }

        public Cancion ObtenerEn(int indice)
        {
            if (indice < 0 || indice >= canciones.Count)
                return null;

            IndiceActual = indice;
            return canciones[indice];
        }

        public Cancion Siguiente()
        {
            if (canciones.Count == 0)
                return null;

            IndiceActual = (IndiceActual + 1) % canciones.Count;
            return Actual;
        }

        public Cancion Anterior()
        {
            if (canciones.Count == 0)
                return null;

            IndiceActual =
                (IndiceActual - 1 + canciones.Count) % canciones.Count;

            return Actual;
        }
    }
}
