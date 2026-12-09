using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using TugasPertemuan13.Models;

namespace TugasPertemuan13.Services
{
    public sealed class BenchmarkResult
    {
        public int IndeksLinear { get; init; }
        public int LangkahLinear { get; init; }
        public double WaktuLinearMs { get; init; }
        public int IndeksBiner { get; init; }
        public int LangkahBiner { get; init; }
        public double WaktuBinerMs { get; init; }
    }

    public static class PencarianService
    {
        private static readonly CultureInfo CultureId = new CultureInfo("id-ID");

        // Tugas 1 wajib memakai perulangan manual tanpa LINQ atau List.Find.
        public static int CariLinear(List<Barang> data, string kode)
        {
            for (int i = 0; i < data.Count; i++)
            {
                if (string.Equals(data[i].Kode, kode, StringComparison.OrdinalIgnoreCase))
                {
                    return i;
                }
            }

            return -1;
        }

        public static int CariLinear(List<Barang> data, string kode, ref int langkah)
        {
            langkah = 0;
            for (int i = 0; i < data.Count; i++)
            {
                langkah++;
                if (string.Equals(data[i].Kode, kode, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }

        // Data wajib terurut menaik dengan StringComparer.Ordinal sebelum dipanggil.
        public static int CariBiner(List<Barang> terurut, string kode, ref int langkah)
        {
            langkah = 0;
            int kiri = 0;
            int kanan = terurut.Count - 1;

            while (kiri <= kanan)
            {
                int tengah = kiri + (kanan - kiri) / 2;
                langkah++;
                int banding = string.CompareOrdinal(terurut[tengah].Kode, kode);

                if (banding == 0)
                {
                    return tengah;
                }

                if (banding < 0)
                {
                    kiri = tengah + 1;
                }
                else
                {
                    kanan = tengah - 1;
                }
            }

            return -1;
        }

        public static BenchmarkResult JalankanBenchmark(List<Barang> dataTerurut, string kode, int iterasi = 100_000)
        {
            int langkahLinear = 0;
            int langkahBiner = 0;
            int idxLinear = CariLinear(dataTerurut, kode, ref langkahLinear);
            int idxBiner = CariBiner(dataTerurut, kode, ref langkahBiner);

            // Akumulasi indeks menjaga agar loop tidak dihilangkan oleh optimasi JIT.
            long cek = 0;
            int dummyLangkah = 0;

            var swLinear = Stopwatch.StartNew();
            for (int i = 0; i < iterasi; i++)
            {
                cek += CariLinear(dataTerurut, kode, ref dummyLangkah);
            }
            swLinear.Stop();

            var swBiner = Stopwatch.StartNew();
            for (int i = 0; i < iterasi; i++)
            {
                cek += CariBiner(dataTerurut, kode, ref dummyLangkah);
            }
            swBiner.Stop();

            if (cek == long.MinValue)
            {
                throw new InvalidOperationException();
            }

            return new BenchmarkResult
            {
                IndeksLinear = idxLinear,
                LangkahLinear = langkahLinear,
                WaktuLinearMs = swLinear.Elapsed.TotalMilliseconds,
                IndeksBiner = idxBiner,
                LangkahBiner = langkahBiner,
                WaktuBinerMs = swBiner.Elapsed.TotalMilliseconds
            };
        }

        public static string FormatRupiah(decimal harga)
        {
            return "Rp " + harga.ToString("N0", CultureId);
        }
    }
}
