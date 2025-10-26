using System;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using Registro_Notas.Clases;
using Registro_Notas.Repositorios;
using Registro_Notas.UoW;

namespace Registro_Notas.Formularios
{
    public partial class frmRegistrarNota : Form
    {
        Label lblNombre, lblCodigo, lblLaboratorio, lblParcial, lblAsistencia, lblApellido;
        TextBox txtNombre, txtCodigo, txtLaboratorio, txtParcial, txtAsistencia, txtApellido;
        Button btnAgregar;
        DataGridView dgvRegistro;

        private UnitOfWork _uow;
        private RegistroNotaRepository _repo;

        public frmRegistrarNota()
        {
            InitializeComponent();
            this.Name = "frmRegistrarNota";
            this.Text = "Crear Estudiante";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 900;
            this.Height = 550;

            CrearControlesPorCodigo();
            WireEvents();
        }

        private void CrearControlesPorCodigo()
        {
            int xL = 20, xT = 120, y = 20, sep = 34, wT = 220;

            lblCodigo = new Label { Name = "lblCodigo", Text = "Codigo:", Location = new Point(xL, y), AutoSize = true };
            txtCodigo = new TextBox { Name = "txtCodigo", Location = new Point(xT, y - 3), Width = wT };

            y += sep;
            lblNombre = new Label { Name = "lblNombre", Text = "Nombre:", Location = new Point(xL, y), AutoSize = true };
            txtNombre = new TextBox { Name = "txtNombre", Location = new Point(xT, y - 3), Width = wT };

            y += sep;
            lblApellido = new Label { Name = "lblApellido", Text = "Apellido:", Location = new Point(xL, y), AutoSize = true };
            txtApellido = new TextBox { Name = "txtApellido", Location = new Point(xT, y - 3), Width = wT };

            y += sep;
            lblLaboratorio = new Label { Name = "lblLaboratorio", Text = "Laboratorio:", Location = new Point(xL, y), AutoSize = true };
            txtLaboratorio = new TextBox { Name = "txtLaboratorio", Location = new Point(xT, y - 3), Width = 80 };

            y += sep;
            lblParcial = new Label { Name = "lblParcial", Text = "Parcial:", Location = new Point(xL, y), AutoSize = true };
            txtParcial = new TextBox { Name = "txtParcial", Location = new Point(xT, y - 3), Width = 80 };

            y += sep;
            lblAsistencia = new Label { Name = "lblAsistencia", Text = "Asistencia:", Location = new Point(xL, y), AutoSize = true };
            txtAsistencia = new TextBox { Name = "txtAsistencia", Location = new Point(xT, y - 3), Width = 80 };

            btnAgregar = new Button { Name = "btnAgregar", Text = "Agregar", Location = new Point(xT, y + sep), Width = 120, Height = 28 };

            dgvRegistro = new DataGridView
            {
                Name = "dgvRegistro",
                Location = new Point(370, 20),
                Width = 500,
                Height = 430,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Controls.AddRange(new Control[]
            {
                lblCodigo, txtCodigo,
                lblNombre, txtNombre,
                lblApellido, txtApellido,
                lblLaboratorio, txtLaboratorio,
                lblParcial, txtParcial,
                lblAsistencia, txtAsistencia,
                btnAgregar, dgvRegistro
            });
        }

        private void WireEvents()
        {
            this.Load += frmRegistrarNota_Load;
            btnAgregar.Click += btnAgregar_Click;
            dgvRegistro.CellDoubleClick += dgvRegistro_CellDoubleClick;

            txtLaboratorio.KeyPress += Numeric_KeyPress;
            txtParcial.KeyPress += Numeric_KeyPress;
            txtAsistencia.KeyPress += Numeric_KeyPress;
        }

        private void frmRegistrarNota_Load(object sender, EventArgs e)
        {
            _uow = new UnitOfWork();
            _repo = new RegistroNotaRepository(_uow);
            CargarGrid();
            Limpiar();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (!ValidarObligatorios())
            { MessageBox.Show("Rellena todos los campos."); return; }

            decimal lab, par, asi;
            if (!TryDec(txtLaboratorio.Text, out lab) ||
                !TryDec(txtParcial.Text, out par) ||
                !TryDec(txtAsistencia.Text, out asi))
            { MessageBox.Show("Notas inválidas."); return; }

            if (!EnRango(lab) || !EnRango(par) || !EnRango(asi))
            { MessageBox.Show("Notas deben estar entre 0 y 10."); return; }

            var entidad = new RegistroNota
            {
                Codigo = txtCodigo.Text.ToUpperInvariant().Trim(),
                Nombre = txtNombre.Text.ToUpperInvariant().Trim(),
                Apellido = txtApellido.Text.ToUpperInvariant().Trim(),
                Laboratorio = lab,
                Parcial = par,
                Asistencia = asi,
                NotaFinal = CalcularNotaFinal(lab, par, asi)
            };

            try
            {
                _uow.Begin();
                _repo.Insert(entidad);
                _uow.Commit();
                CargarGrid();
                Limpiar();
            }
            catch
            {
                _uow.Rollback();
                MessageBox.Show("Error al guardar.");
            }
        }

        private void dgvRegistro_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var fila = (RegistroNota)dgvRegistro.Rows[e.RowIndex].DataBoundItem;

            // using clásico (C# 7.3)
            using (var frm = new frmRegistrarNotaCmd(fila.Id))
            {
                frm.ShowDialog(this);
            }

            CargarGrid();
        }

        private void CargarGrid()
        {
            dgvRegistro.DataSource = _repo.GetAll().ToList();
        }

        private void Limpiar()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtApellido.Clear();
            txtLaboratorio.Clear();
            txtParcial.Clear();
            txtAsistencia.Clear();
            txtCodigo.Focus();
        }

        private static decimal CalcularNotaFinal(decimal lab, decimal par, decimal asi)
            => lab * 0.5m + par * 0.4m + asi * 0.1m;

        private static bool TryDec(string s, out decimal v)
        {
            s = (s ?? "").Replace(',', '.');
            return decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out v);
        }
        private static bool EnRango(decimal v) => v >= 0m && v <= 10m;

        private bool ValidarObligatorios()
            => !string.IsNullOrWhiteSpace(txtCodigo.Text)
            && !string.IsNullOrWhiteSpace(txtNombre.Text)
            && !string.IsNullOrWhiteSpace(txtApellido.Text)
            && !string.IsNullOrWhiteSpace(txtLaboratorio.Text)
            && !string.IsNullOrWhiteSpace(txtParcial.Text)
            && !string.IsNullOrWhiteSpace(txtAsistencia.Text);

        private void Numeric_KeyPress(object sender, KeyPressEventArgs e)
        {
            var tb = sender as TextBox;
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;

            bool sep = e.KeyChar == '.' || e.KeyChar == ',';
            if (sep && !tb.Text.Contains(".") && !tb.Text.Contains(",")) return;

            e.Handled = true;
        }
    }
}
