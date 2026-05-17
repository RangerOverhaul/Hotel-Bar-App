using ClosedXML.Excel;
using HotelApp.ViewModels;
using Microsoft.EntityFrameworkCore;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace HotelApp.Views
{
    public partial class ExportarHistorialWindow : Window
    {
        private readonly List<HistorialDiaViewModel> _datos;

        public ExportarHistorialWindow(List<HistorialDiaViewModel> datos)
        {
            InitializeComponent();
            _datos = datos;
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left) DragMove();
        }

        private void BtnCancelar_Click(object sender, RoutedEventArgs e) => Close();

        private async void BtnExportar_Click(object sender, RoutedEventArgs e)
        {
            TxtMensaje.Visibility = Visibility.Collapsed;

            // Verificar al menos una columna seleccionada
            if (!ChkHabitacion.IsChecked!.Value && !ChkCliente.IsChecked!.Value &&
                !ChkHoraEntrada.IsChecked!.Value && !ChkHoraSalida.IsChecked!.Value &&
                !ChkDuracion.IsChecked!.Value && !ChkProductos.IsChecked!.Value &&
                !ChkCovers.IsChecked!.Value && !ChkTotalProductos.IsChecked!.Value &&
                !ChkTotalCovers.IsChecked!.Value && !ChkTotalHabitacion.IsChecked!.Value &&
                !ChkTotalGeneral.IsChecked!.Value)
            {
                MostrarError("Selecciona al menos una columna.");
                return;
            }

            // Diálogo guardar archivo
            var dialog = new SaveFileDialog
            {
                Title = "Guardar historial",
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"Historial_{DateTime.Now:yyyyMMdd_HHmm}.xlsx",
                DefaultExt = "xlsx"
            };

            if (dialog.ShowDialog() != true) return;

            BtnExportar.IsEnabled = false;

            try
            {
                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Historial");

                // ── Estilo header ──
                var headerFill = XLColor.FromHtml("#C9A84C");
                var headerFont = XLColor.FromHtml("#0F0F0F");
                var altFill = XLColor.FromHtml("#1A1A1A");
                var textColor = XLColor.FromHtml("#F0EDE8");
                var mutedColor = XLColor.FromHtml("#7A7570");
                var accentColor = XLColor.FromHtml("#C9A84C");

                // ── Construir columnas dinámicas ──
                var columnas = new List<string>();
                if (ChkHabitacion.IsChecked!.Value) { columnas.Add("N° Hab."); columnas.Add("Habitación"); }
                if (ChkCliente.IsChecked!.Value) { columnas.Add("Cliente"); columnas.Add("Cédula"); }
                if (ChkHoraEntrada.IsChecked!.Value) columnas.Add("Entrada");
                if (ChkHoraSalida.IsChecked!.Value) columnas.Add("Salida");
                if (ChkDuracion.IsChecked!.Value) columnas.Add("Duración");
                if (ChkProductos.IsChecked!.Value) columnas.Add("Productos Consumidos");
                if (ChkCovers.IsChecked!.Value) columnas.Add("Covers");
                if (ChkTotalProductos.IsChecked!.Value) columnas.Add("Total Productos");
                if (ChkTotalCovers.IsChecked!.Value) columnas.Add("Total Covers");
                if (ChkTotalHabitacion.IsChecked!.Value) columnas.Add("Total Habitación");
                if (ChkTotalGeneral.IsChecked!.Value) columnas.Add("Total General");

                // ── Título del reporte ──
                ws.Cell(1, 1).Value = "DISCOTECA Y HOSPEDAJE A OTRO NIVEL";
                ws.Cell(1, 1).Style.Font.Bold = true;
                ws.Cell(1, 1).Style.Font.FontSize = 14;
                ws.Cell(1, 1).Style.Font.FontColor = headerFill;
                ws.Range(1, 1, 1, columnas.Count).Merge();

                ws.Cell(2, 1).Value = $"Historial generado el {DateTime.Now:dd/MM/yyyy HH:mm}";
                ws.Cell(2, 1).Style.Font.FontColor = mutedColor;
                ws.Cell(2, 1).Style.Font.Italic = true;
                ws.Range(2, 1, 2, columnas.Count).Merge();

                // ── Headers ──
                int headerRow = 4;
                for (int c = 0; c < columnas.Count; c++)
                {
                    var cell = ws.Cell(headerRow, c + 1);
                    cell.Value = columnas[c];
                    cell.Style.Font.Bold = true;
                    cell.Style.Font.FontColor = headerFont;
                    cell.Style.Fill.BackgroundColor = headerFill;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    cell.Style.Border.BottomBorderColor = XLColor.FromHtml("#0F0F0F");
                }

                // ── Datos ──
                int row = headerRow + 1;
                foreach (var visita in _datos)
                {
                    // Cargar consumos de la DB
                    var pedidos = await App.DbContext.AlfitrionProductos
                        .Include(ap => ap.Producto)
                        .Where(ap => ap.AlfitrionId == visita.AlfitrionId
                                  && ap.HabitacionId == visita.HabitacionId
                                  && ap.CompraFecha >= visita.HoraEntrada)
                        .ToListAsync();

                    var covers = await App.DbContext.Covers
                        .Where(c => c.AlfitrionId == visita.AlfitrionId
                                 && c.HabitacionId == visita.HabitacionId
                                 && c.CoverFecha >= visita.HoraEntrada)
                        .ToListAsync();

                    decimal totalProductos = pedidos.Sum(p => p.CompraTotal);
                    decimal totalCovers = covers.Sum(c => c.CoverValor);
                    decimal duracionHoras = visita.HoraSalida.HasValue
                        ? (decimal)(visita.HoraSalida.Value - visita.HoraEntrada).TotalHours
                        : 0;

                    // Calcular total habitación desde DB
                    var habitacion = await App.DbContext.Habitaciones
                        .FirstOrDefaultAsync(h => h.Id == visita.HabitacionId);
                    decimal totalHabitacion = habitacion != null
                        ? duracionHoras * habitacion.HabitacionPrecioHora : 0;

                    decimal totalGeneral = totalProductos + totalCovers + totalHabitacion;

                    // Productos como string "Producto(cant), ..."
                    string productosStr = pedidos.Any()
                        ? string.Join(", ", pedidos.Select(p =>
                            $"{p.Producto.ProductoNombre}({p.CompraCantidad})"))
                        : "—";

                    string coversStr = covers.Any()
                        ? string.Join(", ", covers.Select(c =>
                            $"{c.CoverDescripcion}(${c.CoverValor:F0})"))
                        : "—";

                    // Duración texto
                    string duracionStr = visita.HoraSalida.HasValue
                        ? (duracionHoras >= 1
                            ? $"{(int)duracionHoras}h {(int)((duracionHoras % 1) * 60)}m"
                            : $"{(int)(duracionHoras * 60)}m")
                        : "En curso";

                    // Fila alterna
                    bool esAlterna = (row - headerRow) % 2 == 0;

                    int col = 1;
                    void Celda(object? valor, bool esCurrency = false)
                    {
                        var cell = ws.Cell(row, col++);
                        if (valor != null) cell.Value = XLCellValue.FromObject(valor);
                        cell.Style.Font.FontColor = XLColor.Black; 
                            cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#F5F5F5"); 
                        if (esCurrency)
                        {
                            cell.Style.NumberFormat.Format = "$#,##0";
                            cell.Style.Font.FontColor = accentColor; 
                            cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                        }
                    }

                    if (ChkHabitacion.IsChecked!.Value)
                    {
                        Celda($"#{visita.HabitacionNumero}");
                        Celda(visita.HabitacionNombre);
                    }
                    if (ChkCliente.IsChecked!.Value)
                    {
                        Celda(visita.AlfitrionNombre);
                        Celda(await ObtenerCedulaAsync(visita.AlfitrionId));
                    }
                    if (ChkHoraEntrada.IsChecked!.Value)
                        Celda(visita.HoraEntrada.ToString("dd/MM/yyyy HH:mm"));
                    if (ChkHoraSalida.IsChecked!.Value)
                        Celda(visita.HoraSalida.HasValue
                            ? visita.HoraSalida.Value.ToString("dd/MM/yyyy HH:mm") : "En curso");
                    if (ChkDuracion.IsChecked!.Value)
                        Celda(duracionStr);
                    if (ChkProductos.IsChecked!.Value)
                        Celda(productosStr);
                    if (ChkCovers.IsChecked!.Value)
                        Celda(coversStr);
                    if (ChkTotalProductos.IsChecked!.Value)
                        Celda(totalProductos, true);
                    if (ChkTotalCovers.IsChecked!.Value)
                        Celda(totalCovers, true);
                    if (ChkTotalHabitacion.IsChecked!.Value)
                        Celda(totalHabitacion, true);
                    if (ChkTotalGeneral.IsChecked!.Value)
                        Celda(totalGeneral, true);

                    row++;
                }

                // ── Fila de totales ──
                if (_datos.Any())
                {
                    row++;
                    int colTotal = 1;
                    int colsHabitacion = (ChkHabitacion.IsChecked!.Value ? 2 : 0)
                                      + (ChkCliente.IsChecked!.Value ? 2 : 0)
                                      + (ChkHoraEntrada.IsChecked!.Value ? 1 : 0)
                                      + (ChkHoraSalida.IsChecked!.Value ? 1 : 0)
                                      + (ChkDuracion.IsChecked!.Value ? 1 : 0)
                                      + (ChkProductos.IsChecked!.Value ? 1 : 0)
                                      + (ChkCovers.IsChecked!.Value ? 1 : 0);

                    if (colsHabitacion > 0)
                    {
                        var labelCell = ws.Cell(row, 1);
                        labelCell.Value = "TOTALES";
                        labelCell.Style.Font.Bold = true;
                        labelCell.Style.Font.FontColor = headerFill;
                        if (colsHabitacion > 1)
                            ws.Range(row, 1, row, colsHabitacion).Merge();
                        colTotal = colsHabitacion + 1;
                    }

                    void CeldaTotal(bool incluir, string formula)
                    {
                        if (!incluir) return;
                        var cell = ws.Cell(row, colTotal++);
                        cell.FormulaA1 = formula;
                        cell.Style.Font.Bold = true;
                        cell.Style.Font.FontColor = accentColor;
                        cell.Style.NumberFormat.Format = "$#,##0";
                        cell.Style.Fill.BackgroundColor = XLColor.FromHtml("#1A1600");
                        cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Right;
                    }

                    int dataStart = headerRow + 1;
                    int dataEnd = row - 2;
                    int baseCol = colsHabitacion + 1;

                    CeldaTotal(ChkTotalProductos.IsChecked!.Value,
                        $"SUM({ws.Cell(dataStart, baseCol).Address}:{ws.Cell(dataEnd, baseCol).Address})");
                    baseCol++;
                    CeldaTotal(ChkTotalCovers.IsChecked!.Value,
                        $"SUM({ws.Cell(dataStart, baseCol).Address}:{ws.Cell(dataEnd, baseCol).Address})");
                    baseCol++;
                    CeldaTotal(ChkTotalHabitacion.IsChecked!.Value,
                        $"SUM({ws.Cell(dataStart, baseCol).Address}:{ws.Cell(dataEnd, baseCol).Address})");
                    baseCol++;
                    CeldaTotal(ChkTotalGeneral.IsChecked!.Value,
                        $"SUM({ws.Cell(dataStart, baseCol).Address}:{ws.Cell(dataEnd, baseCol).Address})");
                }

                // ── Ajustar ancho columnas ──
                ws.Columns().AdjustToContents();
                // Limitar ancho máximo para columnas de texto largo
                foreach (var col2 in ws.ColumnsUsed())
                    if (col2.Width > 50) col2.Width = 50;

                // ── Guardar ──
                wb.SaveAs(dialog.FileName);

                MessageBox.Show("Excel exportado correctamente.",
                    "Listo", MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
            catch (Exception ex)
            {
                MostrarError($"Error al exportar: {ex.Message}");
                BtnExportar.IsEnabled = true;
            }
        }

        private async System.Threading.Tasks.Task<string> ObtenerCedulaAsync(int alfitrionId)
        {
            var cliente = await App.DbContext.Clientes.FindAsync(alfitrionId);
            return cliente?.AlfitrionCedula ?? "—";
        }

        private void MostrarError(string msg)
        {
            TxtMensaje.Text = msg;
            TxtMensaje.Foreground = new SolidColorBrush(
                System.Windows.Media.Color.FromRgb(192, 57, 43));
            TxtMensaje.Visibility = Visibility.Visible;
        }
    }
}