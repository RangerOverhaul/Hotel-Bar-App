using HotelApp.Data;
using HotelApp.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace HotelApp
{
    public partial class App : Application
    {
        public static AppDbContext DbContext { get; private set; } = null!;
        public static AuthService AuthService { get; private set; } = null!;

        private static DispatcherTimer? _inactividadTimer;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            DbContext = new AppDbContext();
            AuthService = new AuthService(DbContext);
            DbContext.Database.Migrate();

            AplicarConfigVisual();
            // Interceptar actividad global
            EventManager.RegisterClassHandler(
                typeof(Window),
                UIElement.MouseMoveEvent,
                new MouseEventHandler((s, ev) => ReiniciarTimer()));

            EventManager.RegisterClassHandler(
                typeof(Window),
                UIElement.KeyDownEvent,
                new KeyEventHandler((s, ev) => ReiniciarTimer()));

            EventManager.RegisterClassHandler(
                typeof(Window),
                UIElement.MouseDownEvent,
                new MouseButtonEventHandler((s, ev) => ReiniciarTimer()));

            NavigateToStart();
        }

        // ── Inicia el timer con el valor guardado en DB ──
        public static async void IniciarTimerInactividad()
        {
            _inactividadTimer?.Stop();

            int minutos = await ConfigService.GetMinutosInactividadAsync(DbContext);

            _inactividadTimer = new DispatcherTimer();
            _inactividadTimer.Interval = TimeSpan.FromMinutes(minutos);
            _inactividadTimer.Tick += (s, e) => BloquearSesion();
            _inactividadTimer.Start();
        }

        public static void DetenerTimerInactividad()
        {
            _inactividadTimer?.Stop();
            _inactividadTimer = null;
        }

        private static void ReiniciarTimer()
        {
            // Solo si hay sesión activa
            if (AuthService.CurrentUser == null) return;
            _inactividadTimer?.Stop();
            _inactividadTimer?.Start();
        }

        private static void BloquearSesion()
        {
            DetenerTimerInactividad();
            AuthService.Logout();

            // Cerrar todas las ventanas abiertas
            foreach (Window w in Current.Windows.OfType<Window>().ToList())
                w.Close();

            var login = new Views.LoginWindow();
            login.Show();
        }

        public static async void NavigateToStart()
        {
            bool tieneAdmin = await AuthService.HasAdminAsync();

            if (!tieneAdmin)
            {
                var setupWindow = new Views.SetupAdminWindow();
                setupWindow.Show();
            }
            else
            {
                var loginWindow = new Views.LoginWindow();
                loginWindow.Show();
            }
        }

        protected override void OnExit(ExitEventArgs e)
        {
            DbContext?.Dispose();
            base.OnExit(e);
        }

        public static async void AplicarConfigVisual()
        {
            int fuente = await ConfigService.GetTamanoFuenteAsync(DbContext);
            int cards = await ConfigService.GetTamanoCardsAsync(DbContext);

            // Tamaños de fuente
            double fontBase, fontSm, fontLg, fontXl;
            switch (fuente)
            {
                case 0: // Pequeño
                    fontBase = 11; fontSm = 9; fontLg = 15; fontXl = 18;
                    break;
                case 2: // Grande
                    fontBase = 15; fontSm = 13; fontLg = 22; fontXl = 26;
                    break;
                default: // Normal
                    fontBase = 13; fontSm = 11; fontLg = 18; fontXl = 22;
                    break;
            }

            // Tamaño de cards
            double cardW, cardH;
            switch (cards)
            {
                case 0: // Compacto
                    cardW = 180; cardH = 170;
                    break;
                case 2: // Amplio
                    cardW = 260; cardH = 230;
                    break;
                default: // Normal
                    cardW = 220; cardH = 200;
                    break;
            }

            Current.Resources["FontSizeBase"] = fontBase;
            Current.Resources["FontSizeSm"] = fontSm;
            Current.Resources["FontSizeLg"] = fontLg;
            Current.Resources["FontSizeXl"] = fontXl;
            Current.Resources["CardWidth"] = cardW;
            Current.Resources["CardHeight"] = cardH;
        }
    }
}