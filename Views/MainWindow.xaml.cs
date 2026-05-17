using HotelApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using HotelApp.ViewModels;
using System;

namespace HotelApp.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            ConfigurarPorRol();
            CargarHabitaciones();
        }

        // ── Campo para producto seleccionado ──
        private Producto? _productoSeleccionado;

        // ── Campo para usuario seleccionado ──
        private User? _usuarioSeleccionado;

        public bool EsAdmin => App.AuthService.CurrentUser?.IsAdmin ?? false;

        // ── Configura visibilidad según rol ──
        private void ConfigurarPorRol()
        {
            var user = App.AuthService.CurrentUser;
            if (user == null) return;

            string rol = user.IsAdmin ? "ADMIN" : "SUPERVISOR";
            TxtUsuarioRol.Text = $"{user.Nombre.ToUpper()}  ·  {rol}";

            if (user.IsAdmin)
            {
                // Tabs exclusivos Admin
                TabUsuarios.Visibility = Visibility.Visible;
                TabClientes.Visibility = Visibility.Visible;
                TabHistorial.Visibility = Visibility.Visible;

                // Botones exclusivos Admin
                BtnAjustes.Visibility = Visibility.Visible;
                BtnAgregarHabitacion.Visibility = Visibility.Visible;
                BtnAgregarProducto.Visibility = Visibility.Visible;
                BtnEditarProducto.Visibility = Visibility.Visible;
            }
            else
            {
                // Supervisor: ocultar tabs exclusivos Admin
                TabClientes.Visibility = Visibility.Collapsed;
                TabUsuarios.Visibility = Visibility.Collapsed;
                TabProductos.Visibility = Visibility.Visible;
                TabHistorial.Visibility = Visibility.Visible;
            }
        }

        // ajuste de la aplicacion
        private void BtnAjustes_Click(object sender, RoutedEventArgs e)
        {
            var ajustes = new AjustesWindow { Owner = this };
            ajustes.ShowDialog();
        }

        // -- editar habitaciones solo si están disponibles --
        private async void BtnEditarHabitacion_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            // Obtener el Id desde el DataContext de la card
            if (btn.DataContext is not HabitacionCardViewModel vm) return;

            var habitacion = await App.DbContext.Habitaciones
                .FirstOrDefaultAsync(h => h.Id == vm.Id);

            if (habitacion == null) return;

            // No permitir editar si está ocupada
            if (!habitacion.HabitacionDisponible)
            {
                MessageBox.Show("No puedes editar una habitación ocupada.",
                    "Habitación ocupada", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var form = new HabitacionFormWindow(habitacion) { Owner = this };
            form.ShowDialog();
            if (form.Guardado)
                CargarHabitaciones();
        }

        private async void BtnToggleMantenimiento_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn
                || btn.DataContext is not HabitacionCardViewModel vm) return;

            var habitacion = await App.DbContext.Habitaciones
                .FirstOrDefaultAsync(h => h.Id == vm.Id);

            if (habitacion == null) return;

            if (!habitacion.HabitacionDisponible)
            {
                MessageBox.Show("No puedes cambiar el estado de una habitación ocupada.",
                    "Habitación ocupada", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string accion = habitacion.HabitacionActiva ? "poner en mantenimiento" : "reactivar";
            string mensaje = habitacion.HabitacionActiva
                ? $"¿Poner la habitación #{habitacion.HabitacionNumero} en mantenimiento?"
                : $"¿Reactivar la habitación #{habitacion.HabitacionNumero}?";

            var confirm = MessageBox.Show(mensaje, "Confirmar",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            habitacion.HabitacionActiva = !habitacion.HabitacionActiva;
            await App.DbContext.SaveChangesAsync();
            CargarHabitaciones();
        }

        // ── Carga las habitaciones desde la DB ──
        private async void CargarHabitaciones()
        {
            var habitaciones = await App.DbContext.Habitaciones
                .OrderBy(h => h.HabitacionNumero)
                .ToListAsync();

            var cards = new List<HabitacionCardViewModel>();

            foreach (var h in habitaciones)
            {
                string nombreAlfitrion = string.Empty;

                if (!h.HabitacionDisponible)
                {
                    var asignacion = await App.DbContext.AlfitrionHabitaciones
                        .Include(ah => ah.Cliente)
                        .Where(ah => ah.HabitacionId == h.Id
                                  && ah.AlfitrionHabitacionHoraSalida == null)
                        .OrderByDescending(ah => ah.AlfitrionHabitacionHoraEntrada)
                        .FirstOrDefaultAsync();

                    nombreAlfitrion = asignacion?.Cliente?.AlfitrionNombre ?? string.Empty;
                }

                cards.Add(new HabitacionCardViewModel
                {
                    Id = h.Id,
                    HabitacionNumero = h.HabitacionNumero,
                    HabitacionNombre = h.HabitacionNombre,
                    HabitacionActiva = h.HabitacionActiva,
                    HabitacionDisponible = h.HabitacionDisponible,
                    HabitacionPrecioHora = h.HabitacionPrecioHora,
                    AlfitrionNombre = nombreAlfitrion
                });
            }

            ListaHabitaciones.ItemsSource = cards;
        }

        // ── Navegación entre tabs ──
        private void Tab_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button btn) return;

            // Ocultar todos los paneles
            PanelHabitaciones.Visibility = Visibility.Collapsed;
            PanelClientes.Visibility = Visibility.Collapsed;
            PanelProductos.Visibility = Visibility.Collapsed;
            PanelUsuarios.Visibility = Visibility.Collapsed;
            PanelHistorial.Visibility = Visibility.Collapsed;

            // Resetear estilos de todos los tabs
            TabHabitaciones.Style = (Style)Resources["TabButton"];
            TabClientes.Style = (Style)Resources["TabButton"];
            TabProductos.Style = (Style)Resources["TabButton"];
            TabUsuarios.Style = (Style)Resources["TabButton"];
            TabHistorial.Style = (Style)Resources["TabButton"];

            // Activar el tab seleccionado
            btn.Style = (Style)Resources["TabButtonActive"];

            switch (btn.Tag?.ToString())
            {
                case "Habitaciones":
                    PanelHabitaciones.Visibility = Visibility.Visible;
                    CargarHabitaciones();
                    break;
                case "Clientes":
                    PanelClientes.Visibility = Visibility.Visible;
                    CargarClientes();
                    break;
                case "Productos":
                    PanelProductos.Visibility = Visibility.Visible;
                    CargarProductos();
                    break;
                case "Usuarios":
                    PanelUsuarios.Visibility = Visibility.Visible;
                    CargarUsuarios();
                    break;
                case "Historial":
                    PanelHistorial.Visibility = Visibility.Visible;
                    CargarHistorial();
                    break;
            }
        }

        // ── Barra de título ──
        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
                DragMove();
        }

        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            App.DetenerTimerInactividad();
            App.AuthService.Logout();
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            Close();
        }

        private void BtnAgregarHabitacion_Click(object sender, RoutedEventArgs e)
        {
            var form = new HabitacionFormWindow { Owner = this };
            form.ShowDialog();
            if (form.Guardado)
                CargarHabitaciones();
        }

        // ── Campo para cliente seleccionado ──
        private Cliente? _clienteSeleccionado;

        // ── Carga lista de clientes ──
        private async void CargarClientes(string filtro = "")
        {
            var query = App.DbContext.Clientes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
                query = query.Where(c =>
                    c.AlfitrionNombre.Contains(filtro) ||
                    c.AlfitrionCedula.Contains(filtro));

            var clientes = await query
                .OrderBy(c => c.AlfitrionNombre)
                .ToListAsync();

            ListaClientes.ItemsSource = clientes;
        }

        // ── Buscador en tiempo real ──
        private void TxtBuscarCliente_TextChanged(object sender, TextChangedEventArgs e)
        {
            CargarClientes(TxtBuscarCliente.Text);
        }

        // ── Click en card de cliente ──
        private async void CardCliente_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is Cliente cliente)
            {
                _clienteSeleccionado = cliente;
                await MostrarDetalleCliente(cliente);
            }
        }

        // ── Muestra detalle e historial del cliente ──
        private async System.Threading.Tasks.Task MostrarDetalleCliente(Cliente cliente)
        {
            // Datos básicos
            DetNombre.Text = cliente.AlfitrionNombre;
            DetCedula.Text = cliente.AlfitrionCedula;
            DetTelefono.Text = string.IsNullOrEmpty(cliente.AlfitrionNumeroTelefono)
                                     ? "—" : cliente.AlfitrionNumeroTelefono;
            DetAcompanantes.Text = cliente.AlfitrionAcompanantesNumero.ToString();

            // Historial última semana
            var desde = DateTime.Now.AddDays(-7);

            var historial = await App.DbContext.AlfitrionHabitaciones
                .Include(ah => ah.Habitacion)
                .Where(ah => ah.AlfitrionId == cliente.Id
                          && ah.AlfitrionHabitacionHoraEntrada >= desde)
                .OrderByDescending(ah => ah.AlfitrionHabitacionHoraEntrada)
                .Select(ah => new VisitaHistorialViewModel
                {
                    HabitacionNombre = ah.Habitacion.HabitacionNombre,
                    HabitacionNumero = ah.Habitacion.HabitacionNumero,
                    Entrada = ah.AlfitrionHabitacionHoraEntrada,
                    Salida = ah.AlfitrionHabitacionHoraSalida,
                    Total = ah.HabitacionCuentaTotal
                })
                .ToListAsync();

            ListaHistorialCliente.ItemsSource = historial;
            TxtSinHistorial.Visibility = historial.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;

            // Mostrar panel detalle
            EstadoVacioCliente.Visibility = Visibility.Collapsed;
            ContenidoDetalleCliente.Visibility = Visibility.Visible;
        }

        // ── Carga lista de productos ──
        private async void CargarProductos(string filtro = "")
        {
            var query = App.DbContext.Productos.AsQueryable();

            if (!string.IsNullOrWhiteSpace(filtro))
                query = query.Where(p =>
                    p.ProductoNombre.Contains(filtro) ||
                    p.ProductoCodigo.Contains(filtro));

            var productos = await query
                .OrderBy(p => p.ProductoNombre)
                .ToListAsync();

            ListaProductos.ItemsSource = productos;
        }

        // ── Buscador en tiempo real ──
        private void TxtBuscarProducto_TextChanged(object sender, TextChangedEventArgs e)
        {
            CargarProductos(TxtBuscarProducto.Text);
        }

        // ── Click en card de producto ──
        private void CardProducto_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is Producto producto)
            {
                _productoSeleccionado = producto;
                MostrarDetalleProducto(producto);
            }
        }

        // ── Click en card de habitación ──
        // ── Botón 👤 asignar / salida ──
        private async void BtnAsignarHabitacion_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn
                && btn.DataContext is HabitacionCardViewModel vm)
            {
                var habitacion = await App.DbContext.Habitaciones
                    .FirstOrDefaultAsync(h => h.Id == vm.Id);
                if (habitacion == null) return;

                var modal = new AsignacionWindow(habitacion) { Owner = this };
                modal.ShowDialog();
                if (modal.HuboCambios)
                    CargarHabitaciones();
            }
        }

        // ── Botón $ consumos ──
        private async void BtnConsumosHabitacion_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn
                && btn.DataContext is HabitacionCardViewModel vm)
            {
                var habitacion = await App.DbContext.Habitaciones
                    .FirstOrDefaultAsync(h => h.Id == vm.Id);
                if (habitacion == null) return;

                // Buscar asignación activa
                var asignacion = await App.DbContext.AlfitrionHabitaciones
                    .Include(ah => ah.Cliente)
                    .Where(ah => ah.HabitacionId == habitacion.Id
                              && ah.AlfitrionHabitacionHoraSalida == null)
                    .OrderByDescending(ah => ah.AlfitrionHabitacionHoraEntrada)
                    .FirstOrDefaultAsync();

                if (asignacion == null)
                {
                    MessageBox.Show("No hay una asignación activa para esta habitación.",
                        "Sin asignación", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                var ventana = new ConsumosWindow(habitacion, asignacion) { Owner = this };
                ventana.ShowDialog();
            }
        }

        // ── Muestra detalle del producto ──
        private void MostrarDetalleProducto(Producto producto)
        {
            DetProductoNombre.Text = producto.ProductoNombre;
            DetProductoCodigo.Text = $"Código: {producto.ProductoCodigo}";
            DetProductoPrecio.Text = $"${producto.ProductoPrecio:F0}";
            DetProductoCantidad.Text = producto.ProductoCantidadDisponible.ToString();
            DetProductoDescripcion.Text = string.IsNullOrEmpty(producto.ProductoDescripcion)
                                          ? "Sin descripción." : producto.ProductoDescripcion;

            EstadoVacioProducto.Visibility = Visibility.Collapsed;
            ContenidoDetalleProducto.Visibility = Visibility.Visible;
        }

        // ── Abrir form para nuevo producto ──
        private void BtnAgregarProducto_Click(object sender, RoutedEventArgs e)
        {
            var form = new ProductoFormWindow { Owner = this };
            form.ShowDialog();
            if (form.Guardado)
            {
                CargarProductos(TxtBuscarProducto.Text);
                EstadoVacioProducto.Visibility = Visibility.Visible;
                ContenidoDetalleProducto.Visibility = Visibility.Collapsed;
            }
        }

        // ── Abrir form para editar producto ──
        private void BtnEditarProducto_Click(object sender, RoutedEventArgs e)
        {
            if (_productoSeleccionado == null) return;

            // Desadjuntar para evitar conflicto de tracking en EF
            App.DbContext.Entry(_productoSeleccionado).Reload();

            var form = new ProductoFormWindow(_productoSeleccionado) { Owner = this };
            form.ShowDialog();
            if (form.Guardado)
            {
                CargarProductos(TxtBuscarProducto.Text);
                MostrarDetalleProducto(_productoSeleccionado);
            }
        }

        // ── Carga lista de usuarios ──
        private async void CargarUsuarios()
        {
            var usuarios = await App.DbContext.Users
                .OrderByDescending(u => u.IsAdmin)
                .ThenBy(u => u.Nombre)
                .ToListAsync();

            ListaUsuarios.ItemsSource = usuarios;
        }

        // ── Click en card de usuario ──
        private void CardUsuario_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is User usuario)
            {
                _usuarioSeleccionado = usuario;
                MostrarDetalleUsuario(usuario);
            }
        }

        // ── Muestra detalle del usuario ──
        private void MostrarDetalleUsuario(User usuario)
        {
            var currentUser = App.AuthService.CurrentUser;

            DetUsuarioNombre.Text = usuario.Nombre;
            DetUsuarioCedula.Text = usuario.Cedula;
            DetUsuarioTelefono.Text = string.IsNullOrEmpty(usuario.Telefono) ? "—" : usuario.Telefono;
            DetUsuarioRol.Text = usuario.IsAdmin ? "ADMINISTRADOR" : "SUPERVISOR";
            DetUsuarioLastLogin.Text = usuario.LastLogin.HasValue
                ? usuario.LastLogin.Value.ToString("dd/MM/yyyy HH:mm")
                : "Nunca";

            // Botón eliminar: solo para supervisores y no para el usuario actual
            bool puedeEliminar = !usuario.IsAdmin && usuario.Id != currentUser?.Id;
            BtnEliminarUsuario.Visibility = puedeEliminar
                ? Visibility.Visible : Visibility.Collapsed;

            // Cambiar contraseña: solo para supervisores
            PanelCambiarContrasena.Visibility = !usuario.IsAdmin
                ? Visibility.Visible : Visibility.Collapsed;

            TxtNuevaContrasena.Password = string.Empty;

            EstadoVacioUsuario.Visibility = Visibility.Collapsed;
            ContenidoDetalleUsuario.Visibility = Visibility.Visible;
        }

        // ── Abrir form nuevo supervisor ──
        private void BtnAgregarUsuario_Click(object sender, RoutedEventArgs e)
        {
            var form = new UsuarioFormWindow { Owner = this };
            form.ShowDialog();
            if (form.Guardado)
                CargarUsuarios();
        }

        // ── Eliminar supervisor ──
        private async void BtnEliminarUsuario_Click(object sender, RoutedEventArgs e)
        {
            if (_usuarioSeleccionado == null || _usuarioSeleccionado.IsAdmin) return;

            var confirmacion = MessageBox.Show(
                $"¿Eliminar al supervisor {_usuarioSeleccionado.Nombre}? Esta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmacion != MessageBoxResult.Yes) return;

            App.DbContext.Users.Remove(_usuarioSeleccionado);
            await App.DbContext.SaveChangesAsync();

            _usuarioSeleccionado = null;
            EstadoVacioUsuario.Visibility = Visibility.Visible;
            ContenidoDetalleUsuario.Visibility = Visibility.Collapsed;

            CargarUsuarios();
        }

        // ── Cambiar contraseña de supervisor ──
        private async void BtnCambiarContrasena_Click(object sender, RoutedEventArgs e)
        {
            if (_usuarioSeleccionado == null || _usuarioSeleccionado.IsAdmin) return;

            if (TxtNuevaContrasena.Password.Length < 6)
            {
                MessageBox.Show("La contraseña debe tener al menos 6 caracteres.",
                    "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _usuarioSeleccionado.Contrasena = BCrypt.Net.BCrypt.HashPassword(
                TxtNuevaContrasena.Password);

            await App.DbContext.SaveChangesAsync();

            TxtNuevaContrasena.Password = string.Empty;
            MessageBox.Show("Contraseña actualizada correctamente.",
                "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // ── Carga historial ──
        private async void CargarHistorial(string filtroHabitacion = "", string filtroCliente = "")
        {
            bool esAdmin = App.AuthService.CurrentUser?.IsAdmin ?? false;

            var hoy = esAdmin ? DateTime.Today.AddDays(-30) : DateTime.Today.AddDays(-7);
            var manana = DateTime.Today.AddDays(1);

            TxtFechaHistorial.Text = esAdmin
                ? $"Último mes: {hoy:dd/MM/yyyy} — {DateTime.Today:dd/MM/yyyy}"
                : $"Última semana: {hoy:dd/MM/yyyy} — {DateTime.Today:dd/MM/yyyy}";

            var query = App.DbContext.AlfitrionHabitaciones
                .Include(ah => ah.Cliente)
                .Include(ah => ah.Habitacion)
                .Where(ah => ah.AlfitrionHabitacionHoraEntrada >= hoy
                          && ah.AlfitrionHabitacionHoraEntrada < manana);

            // Filtro por habitación
            if (!string.IsNullOrWhiteSpace(filtroHabitacion))
                query = query.Where(ah =>
                    ah.Habitacion.HabitacionNombre.Contains(filtroHabitacion) ||
                    ah.Habitacion.HabitacionNumero.ToString().Contains(filtroHabitacion));

            // Filtro por cliente
            if (!string.IsNullOrWhiteSpace(filtroCliente))
                query = query.Where(ah =>
                    ah.Cliente.AlfitrionNombre.Contains(filtroCliente) ||
                    ah.Cliente.AlfitrionCedula.Contains(filtroCliente));

            var visitas = await query
                .OrderByDescending(ah => ah.AlfitrionHabitacionHoraEntrada)
                .Select(ah => new HistorialDiaViewModel
                {
                    AsignacionId = ah.Id,
                    HabitacionId = ah.HabitacionId,
                    HabitacionNumero = ah.Habitacion.HabitacionNumero,
                    HabitacionNombre = ah.Habitacion.HabitacionNombre,
                    AlfitrionId = ah.AlfitrionId,
                    AlfitrionNombre = ah.Cliente.AlfitrionNombre,
                    HoraEntrada = ah.AlfitrionHabitacionHoraEntrada,
                    HoraSalida = ah.AlfitrionHabitacionHoraSalida,
                    Total = ah.HabitacionCuentaTotal,
                    Notas = ah.Notas ?? string.Empty,
                    Descuento = ah.Descuento
                })
                .ToListAsync();

            ListaHistorial.ItemsSource = visitas;

            TxtTotalVisitas.Text = visitas.Count.ToString();
            TxtVisitasEnCurso.Text = visitas.Count(v => v.EnCurso).ToString();
            TxtTotalRecaudado.Text = $"${visitas.Where(v => v.Total.HasValue).Sum(v => v.Total!.Value):F0}";
        }

        private void TxtFiltroHistorial_TextChanged(object sender,
        System.Windows.Controls.TextChangedEventArgs e)
        {
            CargarHistorial(
                TxtFiltroHabitacion.Text,
                TxtFiltroCliente.Text);
        }

        // ── Actualizar historial manualmente ──
        private void BtnActualizarHistorial_Click(object sender, RoutedEventArgs e)
        {
            CargarHistorial();
        }
        

        // ── Click en card de historial → popup detalle ──
        private void CardHistorial_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is System.Windows.Controls.Border border
                && border.DataContext is HistorialDiaViewModel visita)
            {
                var popup = new HistorialDetalleWindow(visita) { Owner = this };
                popup.ShowDialog();
            }
        }
        // ── exportar historial ──
        private void BtnExportarHistorial_Click(object sender, RoutedEventArgs e)
        {
            var datos = ListaHistorial.ItemsSource as List<HistorialDiaViewModel>;
            if (datos == null || !datos.Any())
            {
                MessageBox.Show("No hay datos en el historial para exportar.",
                    "Sin datos", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var ventana = new ExportarHistorialWindow(datos) { Owner = this };
            ventana.ShowDialog();
        }

        // ── exportar productos + clientes ──
        private void BtnExportarDatos_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new ExportarDatosWindow { Owner = this };
            ventana.ShowDialog();
        }
    }
}