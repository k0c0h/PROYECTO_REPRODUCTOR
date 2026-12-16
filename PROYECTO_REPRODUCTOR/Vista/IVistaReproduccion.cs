using System;
using System.Collections.Generic;
using PROYECTO_REPRODUCTOR.Modelos;

namespace PROYECTO_REPRODUCTOR.Vista
{
    public interface IVistaReproduccion
    {
        void MostrarCanciones(IReadOnlyList<Cancion> canciones);
        void MostrarCancionActual(Cancion cancion);
        void MostrarTiempo(TimeSpan actual, TimeSpan total);
        void ActualizarEstado(bool reproduciendo, bool pausado, bool hayCancion);
        void ActualizarVolumen(int porcentaje);
        void MostrarError(string titulo, string mensaje);
    }
}
