using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class ExportarDatosWindow : Window
    {
        public ExportarDatosWindow()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e) => Close();

        // ── Navegación tabs ──
        private void TabBtn_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not System.Windows.Controls.Button btn) return;

            TabProductosBtn.Style = (Style)Resources["TabBtn"];
            TabClientesBtn.Style = (Style)Resources["TabBtn"];
            btn.Style = (Style)Resources["TabBtnActive"];

            PanelExportProductos.Visibility = Visibility.Collapsed;
            PanelExportClientes.Visibility = Visibility.Collapsed;

            switch (btn.Tag?.ToString())
            {
                case "Productos":
                    PanelExportProductos.Visibility = Visibility.Visible;
                    break;
                case "Clientes":
                    PanelExportClientes.Visibility = Visibility.Visible;
                    break;
            }
        }

        // ── Exportar productos ──
        private async void BtnExportarProductos_Click(object sender, RoutedEventArgs e)
        {
            TxtMensajeP.Visibility = Visibility.Collapsed;

            if (!PChkNombre.IsChecked!.Value && !PChkCodigo.IsChecked!.Value &&
                !PChkPrecio.IsChecked!.Value && !PChkCantidad.IsChecked!.Value &&
                !PChkDescripcion.IsChecked!.Value)
            {
                MostrarError(TxtMensajeP, "Selecciona al menos una columna.");
                return;
            }

            var dialog = new SaveFileDialog
            {
                Title = "Guardar inventario de productos",
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Productos_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                DefaultExt = "xlsx"
            };
            if (dialog.ShowDialog() != true) return;

            BtnExportarProductos.IsEnabled = false;

            try
            {
                var productos = await App.DbContext.Productos
                    .OrderBy(p => p.ProductoNombre)
                    .ToListAsync();

                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Productos");

                var headerFill = XLColor.FromHtml("#C9A84C");
                var headerFont = XLColor.FromHtml("#0F0F0F");
                var accentColor = XLColor.FromHtml("#C9A84C");

                // Título
                ws.Cell(1, 1).Value = "DISCOTECA Y HOSPEDAJE A OTRO NIVEL";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(1, 1).Style.Font.FontColor = headerFill;
                ws.Cell(2, 1).Value = $"Inventario generado el {DateTime.Now:dd/MM/yyyy HH:mm}";
                ws.Cell(2, 1).Style.Font.Italic = true;
                ws.Cell(2, 1).Style.Font.FontColor = XLColor.Gray;

                // Headers
                var cols = new System.Collections.Generic.List<string>();
                if (PChkNombre.IsChecked!.Value) cols.Add("Nombre");
                if (PChkCodigo.IsChecked!.Value) cols.Add("Código");
                if (PChkPrecio.IsChecked!.Value) cols.Add("Precio");
                if (PChkCantidad.IsChecked!.Value) cols.Add("Cantidad Disponible");
                if (PChkDescripcion.IsChecked!.Value) cols.Add("Descripción");

                ws.Range(1, 1, 1, cols.Count).Merge();
                ws.Range(2, 1, 2, cols.Count).Merge();

                int headerRow = 4;
                for (int c = 0; c < cols.Count; c++)
                {
                    var cell = ws.Cell(headerRow, c + 1);
                    cell.Value = cols[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = headerFont;
                    cell.Style.Fill.BackgroundColor = headerFill;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                // Datos
                int row = headerRow + 1;
                foreach (var p in productos)
                {
                    int col = 1;
                    bool alt = (row - headerRow) % 2 == 0;

                    void C(object? val, bool currency = false)
                    {
                        var cell = ws.Cell(row, col++);
                        if (val != null) cell.Value = XLCellValue.FromObject(val);
                        cell.Style.Font.FontColor = XLColor.Black;
                        if (alt) cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F5");
                        if (currency)
                        {
                            cell.Style.NumberFormat.Format = "$#,##0";
                            cell.Style.Font.FontColor = XLColor.Black;
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        }
                    }

                    if (PChkNombre.IsChecked!.Value) C(p.ProductoNombre);
                    if (PChkCodigo.IsChecked!.Value) C(p.ProductoCodigo);
                    if (PChkPrecio.IsChecked!.Value) C(p.ProductoPrecio, true);
                    if (PChkCantidad.IsChecked!.Value) C(p.ProductoCantidadDisponible);
                    if (PChkDescripcion.IsChecked!.Value) C(p.ProductoDescripcion);

                    row++;
                }

                ws.Columns().AdjustToContents();
                foreach (var col2 in ws.ColumnsUsed())
                    if (col2.Width > 50) col2.Width = 50;

                wb.SaveAs(dialog.FileName);
                MessageBox.Show("Productos exportados correctamente.",
                    "Listo", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MostrarError(TxtMensajeP, $"Error: {ex.Message}");
                BtnExportarProductos.IsEnabled = true;
            }
        }

        // ── Exportar clientes ──
        private async void BtnExportarClientes_Click(object sender, RoutedEventArgs e)
        {
            TxtMensajeC.Visibility = Visibility.Collapsed;

            if (!CChkNombre.IsChecked!.Value && !CChkCedula.IsChecked!.Value &&
                !CChkTelefono.IsChecked!.Value && !CChkAcompanantes.IsChecked!.Value &&
                !CChkCuentaPagar.IsChecked!.Value)
            {
                MostrarError(TxtMensajeC, "Selecciona al menos una columna.");
                return;
            }

            var dialog = new SaveFileDialog
            {
                Title = "Guardar lista de clientes",
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Clientes_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                DefaultExt = "xlsx"
            };
            if (dialog.ShowDialog() != true) return;

            BtnExportarClientes.IsEnabled = false;

            try
            {
                var clientes = await App.DbContext.Clientes
                    .OrderBy(c => c.AlfitrionNombre)
                    .ToListAsync();

                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Clientes");

                var headerFill = XLColor.FromHtml("#C9A84C");
                var headerFont = XLColor.FromHtml("#0F0F0F");

                ws.Cell(1, 1).Value = "DISCOTECA Y HOSPEDAJE A OTRO NIVEL";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(1, 1).Style.Font.FontColor = headerFill;
                ws.Cell(2, 1).Value = $"Lista generada el {DateTime.Now:dd/MM/yyyy HH:mm}";
                ws.Cell(2, 1).Style.Font.Italic = true;
                ws.Cell(2, 1).Style.Font.FontColor = XLColor.Gray;

                var cols = new System.Collections.Generic.List<string>();
                if (CChkNombre.IsChecked!.Value) cols.Add("Nombre");
                if (CChkCedula.IsChecked!.Value) cols.Add("Cédula");
                if (CChkTelefono.IsChecked!.Value) cols.Add("Teléfono");
                if (CChkAcompanantes.IsChecked!.Value) cols.Add("N° Acompañantes");
                if (CChkCuentaPagar.IsChecked!.Value) cols.Add("Cuenta Acumulada");

                ws.Range(1, 1, 1, cols.Count).Merge();
                ws.Range(2, 1, 2, cols.Count).Merge();

                int headerRow = 4;
                for (int c = 0; c < cols.Count; c++)
                {
                    var cell = ws.Cell(headerRow, c + 1);
                    cell.Value = cols[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = headerFont;
                    cell.Style.Fill.BackgroundColor = headerFill;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                }

                int row = headerRow + 1;
                foreach (var cl in clientes)
                {
                    int col = 1;
                    bool alt = (row - headerRow) % 2 == 0;

                    void C(object? val, bool currency = false)
                    {
                        var cell = ws.Cell(row, col++);
                        if (val != null) cell.Value = XLCellValue.FromObject(val);
                        cell.Style.Font.FontColor = XLColor.Black;
                        if (alt) cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F5");
                        if (currency)
                        {
                            cell.Style.NumberFormat.Format = "$#,##0";
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        }
                    }

                    if (CChkNombre.IsChecked!.Value) C(cl.AlfitrionNombre);
                    if (CChkCedula.IsChecked!.Value) C(cl.AlfitrionCedula);
                    if (CChkTelefono.IsChecked!.Value) C(cl.AlfitrionNumeroTelefono);
                    if (CChkAcompanantes.IsChecked!.Value) C(cl.AlfitrionAcompanantesNumero);
                    if (CChkCuentaPagar.IsChecked!.Value) C(cl.AlfitrionCuentaAPagar, true);

                    row++;
                }

                ws.Columns().AdjustToContents();
                foreach (var col2 in ws.ColumnsUsed())
                    if (col2.Width > 50) col2.Width = 50;

                wb.SaveAs(dialog.FileName);
                MessageBox.Show("Clientes exportados correctamente.",
                    "Listo", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MostrarError(TxtMensajeC, $"Error: {ex.Message}");
                BtnExportarClientes.IsEnabled = true;
            }
        }

        private void MostrarError(System.Windows.Controls.TextBlock txt, string msg)
        {
            txt.Text = msg;
            txt.Foreground = new SolidColorBrush(
                System.Windows.Media.Color.FromRgb(192, 57, 43));
            txt.Visibility = Visibility.Visible;
        }
    }
}