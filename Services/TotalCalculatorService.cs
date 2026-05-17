using HotelApp.Data;
using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace HotelApp.Services
{
    public static class TotalCalculatorService
    {
        /// <summary>
        /// Calcula el total de una visita.
        /// Regla de horas: mínimo 1 hora, siempre se redondea hacia arriba.
        /// Ej: 0.5h → 1h, 1.1h → 2h, 2.9h → 3h
        /// </summary>
        public static async Task<DesgloseTotalVisita> CalcularAsync(
            AppDbContext context,
            AlfitrionHabitacion asignacion,
            Habitacion habitacion,
            DateTime? horaSalidaOverride = null)
        {
            DateTime horaSalida = horaSalidaOverride ?? DateTime.Now;

            // Horas redondeadas hacia arriba, mínimo 1
            double horasExactas = (horaSalida - asignacion.AlfitrionHabitacionHoraEntrada).TotalHours;
            int horasCobrar = Math.Max(1, (int)Math.Ceiling(horasExactas));

            decimal totalHabitacion = horasCobrar * habitacion.HabitacionPrecioHora;

            decimal totalProductos = await context.AlfitrionProductos
                .Where(ap => ap.AlfitrionId == asignacion.AlfitrionId
                          && ap.HabitacionId == habitacion.Id
                          && ap.CompraFecha >= asignacion.AlfitrionHabitacionHoraEntrada)
                .SumAsync(ap => (decimal?)ap.CompraTotal) ?? 0;

            decimal totalCovers = await context.Covers
                .Where(c => c.AlfitrionId == asignacion.AlfitrionId
                         && c.HabitacionId == habitacion.Id
                         && c.CoverFecha >= asignacion.AlfitrionHabitacionHoraEntrada)
                .SumAsync(c => (decimal?)c.CoverValor) ?? 0;

            return new DesgloseTotalVisita
            {
                HorasCobradas = horasCobrar,
                TotalHabitacion = totalHabitacion,
                TotalProductos = totalProductos,
                TotalCovers = totalCovers,
                TotalGeneral = totalHabitacion + totalProductos + totalCovers
            };
        }
    }

    public class DesgloseTotalVisita
    {
        public int HorasCobradas { get; set; }
        public decimal TotalHabitacion { get; set; }
        public decimal TotalProductos { get; set; }
        public decimal TotalCovers { get; set; }
        public decimal TotalGeneral { get; set; }
    }
}