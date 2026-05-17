using HotelApp.Models;
using HotelApp.Services;
using Microsoft.EntityFrameworkCore;
using System;
using System.Windows;
using System.Windows.Input;

namespace HotelApp.Views
{
    public partial class AsignacionWindow : Window
    {
        private readonly Habitacion _habitacion;
        private Cliente? _clienteSeleccionado;
        public bool HuboCambios { get; private set; } = false;

        private AlfitrionHabitacion? _asignacionActiva;

        private decimal _totalCalculado = 0;
        public AsignacionWindow(Habitacion habitacion)
        {
            InitializeComponent();
            _habitacion = habitacion;
            TxtTituloHabitacion.Text =
                $"HABITACIÓN #{habitacion.HabitacionNumero} — {habitacion.HabitacionNombre.ToUpper()}";

            if (!habitacion.HabitacionDisponible)
                Loaded += async (s, e) => await CargarAsignacionActiva();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCerrar_Click(object sender, RoutedEventArgs e) => Close();

        // ── Buscar alfitrión ──
        private async void TxtBuscarCedula_TextChanged(
            object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string cedula = TxtBuscarCedula.Text.Trim();
            PanelResultadoBusqueda.Visibility = Visibility.Collapsed;
            if (cedula.Length < 3) return;

            var cliente = await App.DbContext.Clientes
                .FirstOrDefaultAsync(c => c.AlfitrionCedula.Contains(cedula));

            if (cliente != null)
            {
                TxtResultadoNombre.Text = cliente.AlfitrionNombre;
                TxtResultadoCedula.Text = cliente.AlfitrionCedula;
                PanelResultadoBusqueda.Tag = cliente;
                PanelResultadoBusqueda.Visibility = Visibility.Visible;
            }
        }

        private void BtnSeleccionarCliente_Click(object sender, RoutedEventArgs e)
        {
            if (PanelResultadoBusqueda.Tag is Cliente cliente)
                EstablecerClienteSeleccionado(cliente);
        }

        private class ResumenConsumoItem
        {
            public string Nombre { get; set; } = string.Empty;
            public int Cantidad { get; set; }
            public decimal Total { get; set; }
        }

        // ── Carga resumen de consumos ──
        private async void CargarResumenConsumos()
        {
            if (_asignacionActiva == null)
            {
                _asignacionActiva = await App.DbContext.AlfitrionHabitaciones
                    .Where(ah => ah.HabitacionId == _habitacion.Id
                              && ah.AlfitrionHabitacionHoraSalida == null)
                    .OrderByDescending(ah => ah.AlfitrionHabitacionHoraEntrada)
                    .FirstOrDefaultAsync();
            }

            if (_asignacionActiva == null) return;

            var desglose = await TotalCalculatorService.CalcularAsync(
                App.DbContext, _asignacionActiva, _habitacion);

            // Desglose
            TxtResumenHabitacion.Text = $"${desglose.TotalHabitacion:F0} ({desglose.HorasCobradas}h)";
            TxtResumenProductos.Text = $"${desglose.TotalProductos:F0}";
            TxtResumenCovers.Text = $"${desglose.TotalCovers:F0}";
            TxtTotalParcialAsignacion.Text = $"${desglose.TotalGeneral:F0}";

            _totalCalculado = desglose.TotalGeneral;

            // Lista de items
            var items = new List<ResumenConsumoItem>();

            var pedidos = await App.DbContext.AlfitrionProductos
                .Include(ap => ap.Producto)
                .Where(ap => ap.AlfitrionId == _asignacionActiva.AlfitrionId
                          && ap.HabitacionId == _habitacion.Id
                          && ap.CompraFecha >= _asignacionActiva.AlfitrionHabitacionHoraEntrada)
                .ToListAsync();

            foreach (var p in pedidos)
                items.Add(new ResumenConsumoItem
                {
                    Nombre = p.Producto.ProductoNombre,
                    Cantidad = p.CompraCantidad,
                    Total = p.CompraTotal
                });

            var covers = await App.DbContext.Covers
                .Where(c => c.AlfitrionId == _asignacionActiva.AlfitrionId
                         && c.HabitacionId == _habitacion.Id
                         && c.CoverFecha >= _asignacionActiva.AlfitrionHabitacionHoraEntrada)
                .ToListAsync();

            foreach (var c in covers)
                items.Add(new ResumenConsumoItem
                {
                    Nombre = $"Cover: {c.CoverDescripcion}",
                    Cantidad = 1,
                    Total = c.CoverValor
                });

            ListaResumenConsumos.ItemsSource = items;
            TxtSinConsumos.Visibility = items.Count == 0
                ? Visibility.Visible : Visibility.Collapsed;

            // Actualizar total con descuento si el panel ya está visible
            ActualizarTotalConDescuento();
        }

        private void BtnCrearCliente_Click(object sender, RoutedEventArgs e)
        {
            var form = new ClienteFormWindow(TxtBuscarCedula.Text) { Owner = this };
            form.ShowDialog();
            if (form.ClienteCreado != null)
                EstablecerClienteSeleccionado(form.ClienteCreado);
        }

        private void EstablecerClienteSeleccionado(Cliente cliente)
        {
            _clienteSeleccionado = cliente;
            TxtClienteSelNombre.Text = cliente.AlfitrionNombre;
            TxtClienteSelCedula.Text = cliente.AlfitrionCedula;
            PanelResultadoBusqueda.Visibility = Visibility.Collapsed;
            PanelClienteSeleccionado.Visibility = Visibility.Visible;
        }

        // ── Cargar asignación activa ──
        private async System.Threading.Tasks.Task CargarAsignacionActiva()
        {
            var asignacion = await App.DbContext.AlfitrionHabitaciones
                .Include(ah => ah.Cliente)
                .Where(ah => ah.HabitacionId == _habitacion.Id
                          && ah.AlfitrionHabitacionHoraSalida == null)
                .OrderByDescending(ah => ah.AlfitrionHabitacionHoraEntrada)
                .FirstOrDefaultAsync();

            if (asignacion == null) return;

            _asignacionActiva = asignacion; // ✅ aquí

            EstablecerClienteSeleccionado(asignacion.Cliente);

            TxtBuscarCedula.IsEnabled = false;
            BtnAsignar.Visibility = Visibility.Collapsed;
            PanelSalida.Visibility = Visibility.Visible;
            BtnCerrarSesion.Visibility = Visibility.Visible;
            PanelBusqueda.Visibility = Visibility.Collapsed;

            var transcurrido = DateTime.Now - _asignacionActiva.AlfitrionHabitacionHoraEntrada;
            TxtTiempoEnHabitacion.Text = transcurrido.TotalHours >= 1
                ? $"⏱ {(int)transcurrido.TotalHours}h {transcurrido.Minutes}m {transcurrido.Seconds}s en habitación"
                : $"⏱ {transcurrido.Minutes}m {transcurrido.Seconds}s en habitación";
            TxtTiempoEnHabitacion.Visibility = Visibility.Visible;

            CargarResumenConsumos();
        }

        // ── Asignar habitación ──
        private async void BtnAsignar_Click(object sender, RoutedEventArgs e)
        {
            if (_clienteSeleccionado == null)
            {
                MessageBox.Show("Selecciona un alfitrión primero.",
                    "Campo requerido", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BtnAsignar.IsEnabled = false;

            var asignacion = new AlfitrionHabitacion
            {
                AlfitrionId = _clienteSeleccionado.Id,
                HabitacionId = _habitacion.Id,
                AlfitrionHabitacionHoraEntrada = DateTime.Now
            };

            App.DbContext.AlfitrionHabitaciones.Add(asignacion);
            _habitacion.HabitacionDisponible = false;
            await App.DbContext.SaveChangesAsync();
            CargarResumenConsumos();
            _asignacionActiva = asignacion; // guarda referencia
            TxtTiempoEnHabitacion.Text = "⏱ 0m 0s en habitación";
            TxtTiempoEnHabitacion.Visibility = Visibility.Visible;
            HuboCambios = true;
            BtnAsignar.Visibility = Visibility.Collapsed;
            PanelSalida.Visibility = Visibility.Visible;
            BtnCerrarSesion.Visibility = Visibility.Visible;
            PanelBusqueda.Visibility = Visibility.Collapsed;
        }

        private async void ChkSalida_Checked(object sender, RoutedEventArgs e)
        {
            BtnCerrarSesion.IsEnabled = true;
            PanelDescuentoNotas.Visibility = Visibility.Visible;
            await RecalcularTotal();
        }

        private void ChkSalida_Unchecked(object sender, RoutedEventArgs e)
        {
            BtnCerrarSesion.IsEnabled = false;
            PanelDescuentoNotas.Visibility = Visibility.Collapsed;
        }

        private void TxtDescuento_TextChanged(object sender,
        System.Windows.Controls.TextChangedEventArgs e)
        {
            ActualizarTotalConDescuento();
        }

        private async System.Threading.Tasks.Task RecalcularTotal()
        {
            if (_asignacionActiva == null) return;

            var desglose = await TotalCalculatorService.CalcularAsync(
                App.DbContext, _asignacionActiva, _habitacion);

            _totalCalculado = desglose.TotalGeneral;
            ActualizarTotalConDescuento();
        }

        private void ActualizarTotalConDescuento()
        {
            if (TxtTotalFinal == null) return;

            decimal.TryParse(TxtDescuento.Text, out decimal descuento);
            descuento = Math.Max(0, Math.Min(descuento, _totalCalculado));
            decimal totalFinal = _totalCalculado - descuento;

            if (TxtResumenSubtotal != null)
                TxtResumenSubtotal.Text = $"${_totalCalculado:F0}";
            if (TxtResumenDescuento != null)
                TxtResumenDescuento.Text = descuento > 0 ? $"-${descuento:F0}" : "$0";

            TxtTotalFinal.Text = $"${totalFinal:F0}";
        }

        // ── Confirmar salida ──
        private async void BtnConfirmarSalida_Click(object sender, RoutedEventArgs e)
        {
            var confirmacion = MessageBox.Show(
                "¿Confirmas que el alfitrión ya salió?",
                "Confirmar salida",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (confirmacion != MessageBoxResult.Yes) return;

            BtnCerrarSesion.IsEnabled = false;

            var asignacion = await App.DbContext.AlfitrionHabitaciones
                .Where(ah => ah.HabitacionId == _habitacion.Id
                          && ah.AlfitrionHabitacionHoraSalida == null)
                .OrderByDescending(ah => ah.AlfitrionHabitacionHoraEntrada)
                .FirstOrDefaultAsync();

            if (asignacion == null) return;

            DateTime horaSalida = DateTime.Now;

            decimal totalHabitacion = (decimal)(horaSalida - asignacion.AlfitrionHabitacionHoraEntrada)
                                      .TotalHours * _habitacion.HabitacionPrecioHora;

            var totalProductos = await App.DbContext.AlfitrionProductos
                .Where(ap => ap.AlfitrionId == asignacion.AlfitrionId
                          && ap.HabitacionId == _habitacion.Id
                          && ap.CompraFecha >= asignacion.AlfitrionHabitacionHoraEntrada)
                .SumAsync(ap => (decimal?)ap.CompraTotal) ?? 0;

            var totalCovers = await App.DbContext.Covers
                .Where(c => c.AlfitrionId == asignacion.AlfitrionId
                         && c.HabitacionId == _habitacion.Id
                         && c.CoverFecha >= asignacion.AlfitrionHabitacionHoraEntrada)
                .SumAsync(c => (decimal?)c.CoverValor) ?? 0;

            decimal totalGeneral = totalHabitacion + totalProductos + totalCovers;

            var desglose = await TotalCalculatorService.CalcularAsync(
            App.DbContext, asignacion, _habitacion, horaSalida);

            decimal.TryParse(TxtDescuento.Text, out decimal descuento);
            descuento = Math.Max(0, Math.Min(descuento, desglose.TotalGeneral));
            decimal totalFinal = desglose.TotalGeneral - descuento;

            asignacion.AlfitrionHabitacionHoraSalida = horaSalida;
            asignacion.HabitacionCuentaTotal = totalFinal;
            asignacion.Descuento = descuento;
            asignacion.Notas = TxtNotas.Text.Trim();
            _habitacion.HabitacionDisponible = true;

            var cliente = await App.DbContext.Clientes
                .FirstOrDefaultAsync(c => c.Id == asignacion.AlfitrionId);
            if (cliente != null)
                cliente.AlfitrionCuentaAPagar += totalFinal;

            await App.DbContext.SaveChangesAsync();

            HuboCambios = true;
            Close();
        }
    }
}