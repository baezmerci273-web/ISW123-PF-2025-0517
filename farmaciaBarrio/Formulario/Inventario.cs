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

        // AQUÍ SE DECLARAN (al principio de la clase, fuera de los botones):
        private readonly MedicamentoBLL _medBll = new MedicamentoBLL();
        private List<Medicamento> _listaMedicamentos = new List<Medicamento>();
        private int _idMedicamentoSeleccionado = 0;

        private readonly Usuario _usuarioActual;
        public Inventario(Usuario usuarioLogueado)
        {
            InitializeComponent();

            cmbMedCategoria.DataSource = Enum.GetValues(typeof(CategoriaMedicamento));

            // 2 suscriptores distintos al evento propio (requisito de la rúbrica)
            _medBll.StockBajoDetectado += (s, msg) => lblAlertaEstado.Text = msg;
            _medBll.StockBajoDetectado += (s, msg) => this.Text = $"FarmaciaBarrio - ¡{msg}!";

            _usuarioActual = usuarioLogueado;

            this.Text = $"FarmaciaBarrio - Usuario: {_usuarioActual.NombreUsuario} ({_usuarioActual.Rol})";

            if (_usuarioActual.Rol != RolUsuario.Administrador)
            {
                tbpMenu.TabPages.Remove(tbpUsuario);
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

        private async  void btnMedEliminar_Click(object sender, EventArgs e)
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

        private  async void btnMedGuardar_Click(object sender, EventArgs e)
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
    }
}

