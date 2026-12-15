using System;
using NAudio.Dsp;
using NAudio.Wave;

namespace PROYECTO_REPRODUCTOR.Servicios
{
    public sealed class AgregadorSenal : ISampleProvider
    {
        private readonly ISampleProvider fuente;
        private readonly int longitudFFT = 1024;
        private readonly Complex[] bufferFFT;
        private readonly float[] valoresFFT;
        private readonly float[] valoresFormaOnda;
        private readonly int canales;
        private int posicionFFT;
        private int canalesAcumulados;
        private float muestraCanalMasFuerte;
        private float amplitudCanalMaxima;

        public event EventHandler<float> NivelMuestraCalculado;
        public event EventHandler<float[]> FrecuenciasCalculadas;
        public event EventHandler<float[]> FormaOndaCalculada;

        public WaveFormat WaveFormat => fuente.WaveFormat;

        public AgregadorSenal(ISampleProvider fuente)
        {
            this.fuente = fuente ??
                throw new ArgumentNullException(nameof(fuente));

            bufferFFT = new Complex[longitudFFT];
            valoresFFT = new float[longitudFFT / 2];
            valoresFormaOnda = new float[512];
            canales = Math.Max(1, fuente.WaveFormat.Channels);
        }

        public int Read(float[] buffer, int offset, int count)
        {
            int leidos = fuente.Read(buffer, offset, count);
            float nivelMaximo = 0f;
            double sumaCuadrados = 0;
            int muestrasAnalizadas = 0;

            for (int i = 0; i < leidos; i++)
            {
                float muestraCanal = buffer[offset + i];
                float amplitudCanal = Math.Abs(muestraCanal);

                if (amplitudCanal > amplitudCanalMaxima)
                {
                    amplitudCanalMaxima = amplitudCanal;
                    muestraCanalMasFuerte = muestraCanal;
                }

                canalesAcumulados++;

                if (canalesAcumulados == canales)
                {
                    float muestra = muestraCanalMasFuerte;
                    amplitudCanalMaxima = 0f;
                    muestraCanalMasFuerte = 0f;
                    canalesAcumulados = 0;

                    nivelMaximo =
                        Math.Max(nivelMaximo, Math.Abs(muestra));

                    sumaCuadrados += muestra * muestra;
                    muestrasAnalizadas++;

                    valoresFormaOnda[
                        posicionFFT % valoresFormaOnda.Length
                    ] = muestra;

                    bufferFFT[posicionFFT].X = muestra;
                    bufferFFT[posicionFFT].Y = 0f;
                    posicionFFT++;

                    if (posicionFFT >= longitudFFT)
                    {
                        posicionFFT = 0;
                        CalcularFFT();

                        FormaOndaCalculada?.Invoke(
                            this,
                            (float[])valoresFormaOnda.Clone());
                    }
                }
            }

            float nivelRms = muestrasAnalizadas == 0
                ? 0f
                : (float)Math.Sqrt(
                    sumaCuadrados / muestrasAnalizadas);

            NivelMuestraCalculado?.Invoke(
                this,
                Math.Max(nivelRms, nivelMaximo * 0.2f));

            return leidos;
        }

        private void CalcularFFT()
        {
            for (int i = 0; i < longitudFFT; i++)
            {
                double ventana =
                    0.5 - 0.5 * Math.Cos(
                        2 * Math.PI * i / (longitudFFT - 1));

                bufferFFT[i].X =
                    (float)(bufferFFT[i].X * ventana);
            }

            FastFourierTransform.FFT(
                true,
                (int)Math.Log(longitudFFT, 2),
                bufferFFT);

            for (int i = 0; i < valoresFFT.Length; i++)
            {
                float real = bufferFFT[i].X;
                float imaginario = bufferFFT[i].Y;

                valoresFFT[i] =
                    2f *
                    (float)Math.Sqrt(
                        real * real + imaginario * imaginario)
                    / longitudFFT;
            }

            FrecuenciasCalculadas?.Invoke(
                this,
                (float[])valoresFFT.Clone());
        }
    }
}
