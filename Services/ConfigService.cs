using HotelApp.Data;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HotelApp.Services
{
    public static class ConfigService
    {
        private const string ClaveInactividad = "minutos_inactividad";
        private const int DefaultInactividad = 10;

        private const string ClaveFuente = "tamano_fuente";
        private const string ClaveCards = "tamano_cards";
        private const int DefaultFuente = 1; // 0=pequeño, 1=normal, 2=grande
        private const int DefaultCards = 1; // 0=compacto, 1=normal, 2=amplio

        public static async Task<int> GetMinutosInactividadAsync(AppDbContext context)
        {
            var config = await context.AppConfigs
                .FirstOrDefaultAsync(c => c.Clave == ClaveInactividad);

            if (config == null) return DefaultInactividad;

            return int.TryParse(config.Valor, out int minutos) ? minutos : DefaultInactividad;
        }

        public static async Task SetMinutosInactividadAsync(AppDbContext context, int minutos)
        {
            var config = await context.AppConfigs
                .FirstOrDefaultAsync(c => c.Clave == ClaveInactividad);

            if (config == null)
            {
                context.AppConfigs.Add(new Models.AppConfig
                {
                    Clave = ClaveInactividad,
                    Valor = minutos.ToString(),
                    Descripcion = "Minutos de inactividad antes de bloquear sesión"
                });
            }
            else
            {
                config.Valor = minutos.ToString();
            }

            await context.SaveChangesAsync();
        }

        public static async Task<int> GetTamanoFuenteAsync(AppDbContext context)
        {
            var config = await context.AppConfigs
                .FirstOrDefaultAsync(c => c.Clave == ClaveFuente);
            return config == null ? DefaultFuente
                : int.TryParse(config.Valor, out int v) ? v : DefaultFuente;
        }

        public static async Task SetTamanoFuenteAsync(AppDbContext context, int valor)
        {
            await SetConfigAsync(context, ClaveFuente, valor.ToString(),
                "Tamaño de fuente: 0=pequeño, 1=normal, 2=grande");
        }

        public static async Task<int> GetTamanoCardsAsync(AppDbContext context)
        {
            var config = await context.AppConfigs
                .FirstOrDefaultAsync(c => c.Clave == ClaveCards);
            return config == null ? DefaultCards
                : int.TryParse(config.Valor, out int v) ? v : DefaultCards;
        }

        public static async Task SetTamanoCardsAsync(AppDbContext context, int valor)
        {
            await SetConfigAsync(context, ClaveCards, valor.ToString(),
                "Tamaño cards: 0=compacto, 1=normal, 2=amplio");
        }

        // Método auxiliar para no repetir lógica
        private static async Task SetConfigAsync(AppDbContext context,
            string clave, string valor, string descripcion)
        {
            var config = await context.AppConfigs
                .FirstOrDefaultAsync(c => c.Clave == clave);

            if (config == null)
                context.AppConfigs.Add(new Models.AppConfig
                {
                    Clave = clave,
                    Valor = valor,
                    Descripcion = descripcion
                });
            else
                config.Valor = valor;

            await context.SaveChangesAsync();
        }
    }
}