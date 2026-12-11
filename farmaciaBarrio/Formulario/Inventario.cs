using FarmaciaBarrio.Modelos;
using FarmaciaBarrio.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace farmaciaBarrio.Formulario
{
    public partial class Inventario : Form
    {
        private readonly VentaBLL _ventaBll = new VentaBLL();
        private List<ResumenVenta> _listaVentas = new List<ResumenVenta>();
        // AQUÍ SE DECLARAN (al principio de la clase, fuera de los botones):
        private readonly MedicamentoBLL _medBll = new MedicamentoBLL();
        private List<Medicamento> _listaMedicamentos = new List<Medicamento>();
        private int _idMedicamentoSeleccionado = 0;

        private readonly Usuario _usuarioActual;



        public Inventario(Usuario usuarioLogueado)
        {
            InitializeComponent();
            _ventaBll.AlertaStockVenta += (s, msg) => lblAlertaEstado.Text = msg;
            cmbMedCategoria.DataSource = Enum.GetValues(typeof(CategoriaMedicamento));
            _ventaBll.AlertaStockVenta += (s, msg) => lblAlertaEstado.Text = msg;

            // 2 suscriptores distintos al evento propio (requisito de la rúbrica)
            _medBll.StockBajoDetectado += (s, msg) => lblAlertaEstado.Text = msg;
            _medBll.StockBajoDetectado += (s, msg) => this.Text = $"FarmaciaBarrio - ¡{msg}!";

            _usuarioActual = usuarioLogueado;

            this.Text = $"FarmaciaBarrio - Usuario: {_usuarioActual.NombreUsuario} ({_usuarioActual.Rol})";

            if (_usuarioActual.Rol != RolUsuario.Administrador)
            {
                tbpMenu.TabPages.Remove(tbpUsuarios);
            }
        }

        private void chkReceta_CheckedChanged(object sender, EventArgs e)
        {

        }


        private async void lblCargar_Click(object sender, EventArgs e)
        {
            lblCargar.Enabled = false;
            lblAlertaEstado.Text = "Cargando inventario...";

            try
            {
                _listaMedicamentos = await _medBll.ObtenerTodosAsync();
                dgvMedicamentos.DataSource = null;
                dgvMedicamentos.DataSource = _listaMedicamentos;

                // Usa Predicate<Medicamento> y Dictionary desde la BLL
                var stockBajo = _medBll.ObtenerStockBajo(_listaMedicamentos);
                var porCategoria = _medBll.ContarPorCategoria(_listaMedicamentos);

                lblAlertaEstado.Text = $"Total: {_listaMedicamentos.Count} | Categorías: {porCategoria.Count} | Stock bajo: {stockBajo.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar: {ex.Message}");
            }
            finally
            {
                lblCargar.Enabled = true;
            }
        }

        private void dgvMedicamentos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvMedicamentos.Rows[e.RowIndex].DataBoundItem is Medicamento med)
            {
                _idMedicamentoSeleccionado = med.IdMedicamento;
                txtMedNombre.Text = med.Nombre;
                cmbMedCategoria.SelectedItem = med.Categoria;
                nudMedPrecio.Value = med.Precio;
                nudMedStock.Value = med.Stock;
                dtpMedVencimiento.Value = med.FechaVencimiento;
                chkReceta.Checked = med.RequiereReceta;

                // Usa la expresión switch con patrones de la BLL
                string estado = _medBll.EstadoStock(med);
                lblAlertaEstado.Text = $"Seleccionado: {med.Nombre} | Estado: {estado}";
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            dgvMedicamentos.DataSource = null;
            dgvMedicamentos.DataSource = _medBll.Buscar(_listaMedicamentos, txtBuscar.Text);
        }

        private async void btnMedReporte_Click(object sender, EventArgs e)
        {
            try
            {
                if (_listaMedicamentos.Count == 0)
                {
                    _listaMedicamentos = await _medBll.ObtenerTodosAsync();
                    dgvMedicamentos.DataSource = null;
                    dgvMedicamentos.DataSource = _listaMedicamentos;
                }

                string reporte = _medBll.GenerarReporte(_listaMedicamentos);
                MessageBox.Show(reporte, "Reporte de Inventario", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}");
            }
        }

        private async void btnMedEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idMedicamentoSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione un medicamento de la tabla primero.");
                    return;
                }

                var confirmar = MessageBox.Show(
                    "¿Seguro que desea eliminar este medicamento?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmar == DialogResult.Yes)
                {
                    string mensaje = await _medBll.EliminarAsync(_idMedicamentoSeleccionado);
                    MessageBox.Show(mensaje);

                    if (!mensaje.StartsWith("Error"))
                    {

                        lblCargar.PerformClick();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnMedActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (_idMedicamentoSeleccionado == 0)
                {
                    MessageBox.Show("Seleccione un medicamento de la tabla primero.");
                    return;
                }

                var editado = new Medicamento
                {
                    IdMedicamento = _idMedicamentoSeleccionado,
                    Nombre = txtMedNombre.Text,
                    Categoria = (CategoriaMedicamento)cmbMedCategoria.SelectedItem!,
                    Precio = nudMedPrecio.Value,
                    Stock = (int)nudMedStock.Value,
                    FechaVencimiento = dtpMedVencimiento.Value,
                    RequiereReceta = chkReceta.Checked
                };

                string mensaje = await _medBll.ActualizarAsync(editado);
                MessageBox.Show(mensaje);

                if (!mensaje.StartsWith("Error"))
                {

                    lblCargar.PerformClick();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private async void btnMedGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                var nuevo = new Medicamento
                {
                    Nombre = txtMedNombre.Text,
                    Categoria = (CategoriaMedicamento)cmbMedCategoria.SelectedItem!,
                    Precio = nudMedPrecio.Value,
                    Stock = (int)nudMedStock.Value,
                    FechaVencimiento = dtpMedVencimiento.Value,
                    RequiereReceta = chkReceta.Checked
                };

                string mensaje = await _medBll.RegistrarAsync(nuevo);
                MessageBox.Show(mensaje);

                if (!mensaje.StartsWith("Error"))
                {

                    lblCargar.PerformClick(); // Recarga la tabla automáticamente
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void lblVentaMed_Click(object sender, EventArgs e)
        {

        }

        private void lblVentaCantidad_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }







        private void cmbVentaMedicamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarVistaPreviaVenta();
        }

        private void nudVentaCantidad_ValueChanged(object sender, EventArgs e)
        {
            ActualizarVistaPreviaVenta();
        }



        //VENTAS

        private async Task CargarComboVentasAsync()
        {
            _listaMedicamentos = await _medBll.ObtenerTodosAsync();
            cmbVentaMedicamento.DataSource = null;
            cmbVentaMedicamento.DataSource = _listaMedicamentos;
            cmbVentaMedicamento.DisplayMember = "Nombre";
            cmbVentaMedicamento.ValueMember = "IdMedicamento";
            ActualizarVistaPreviaVenta();
        }
        private void ActualizarVistaPreviaVenta()
        {
            if (cmbVentaMedicamento.SelectedItem is Medicamento med)
            {
                var cultura = new System.Globalization.CultureInfo("es-DO");
                decimal total = med.Precio * nudVentaCantidad.Value;

                lblVentaTotal.Text = $"Disp: {med.Stock} | Precio: {med.Precio.ToString("C2", cultura)} | Total: {total.ToString("C2", cultura)}";

                chkVentaReceta.Enabled = med.RequiereReceta;
                if (!med.RequiereReceta)
                    chkVentaReceta.Checked = false;
            }
        }
        private async void btnRegistrarVenta_Click(object sender, EventArgs e)
        {
            btnRegistrarVenta.Enabled = false;
            try
            {
                if (cmbVentaMedicamento.SelectedItem is not Medicamento medSeleccionado)
                {
                    MessageBox.Show("Cargue o seleccione un medicamento primero.");
                    return;
                }

                int cantidad = (int)nudVentaCantidad.Value;
                bool recetaOk = chkVentaReceta.Checked;

                string mensaje = await _ventaBll.RegistrarVentaAsync(
                    medSeleccionado,
                    cantidad,
                    recetaOk,
                    _usuarioActual.IdUsuario);

                MessageBox.Show(mensaje, "Venta exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                nudVentaCantidad.Value = 1;
                chkVentaReceta.Checked = false;
                await CargarComboVentasAsync();
                dgvMedicamentos.DataSource = null;
                dgvMedicamentos.DataSource = _listaMedicamentos;
                btnCargarVentas.PerformClick();
            }
            catch (ReglaFarmaciaException ex)
            {
                MessageBox.Show(ex.Message, "Validación de Venta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al registrar venta: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRegistrarVenta.Enabled = true;
            }
        }

        private async void btnReporteVentas_Click(object sender, EventArgs e)
        {
            try
            {
                if (_listaVentas.Count == 0)
                {
                    _listaVentas = await _ventaBll.ObtenerResumenAsync();
                    dgvVentas.DataSource = null;
                    dgvVentas.DataSource = _listaVentas;
                }

                string reporte = _ventaBll.GenerarReporteVentas(_listaVentas);
                MessageBox.Show(reporte, "Reporte de Ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar reporte: {ex.Message}");
            }
        }

        private async void btnCargarVentas_Click(object sender, EventArgs e)
        {
            btnCargarVentas.Enabled = false;
            try
            {
                await CargarComboVentasAsync();

                _listaVentas = await _ventaBll.ObtenerResumenAsync();
                dgvVentas.DataSource = null;
                dgvVentas.DataSource = _listaVentas;
                lblAlertaEstado.Text = $"Ventas cargadas: {_listaVentas.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar ventas: {ex.Message}");
            }
            finally
            {
                btnCargarVentas.Enabled = true;
            }
        }

        private void tbpUsuarios_Click(object sender, EventArgs e)
        {

        }

        private void tbpVenta_Click(object sender, EventArgs e)
        {

        }

        private async void tbpMenu_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbpMenu.SelectedTab == tbpVenta)
            {
                await CargarComboVentasAsync();
                _listaVentas = await _ventaBll.ObtenerResumenAsync();
                dgvVentas.DataSource = null;
                dgvVentas.DataSource = _listaVentas;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

