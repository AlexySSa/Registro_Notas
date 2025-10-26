using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using Registro_Notas.Clases;
using Registro_Notas.Repositorios;
using Registro_Notas.UoW;

namespace Registro_Notas.Formularios
{
    public class frmRegistrarNotaCmd : Form
    {
        private readonly int _id;
        private UnitOfWork _uow;
        private RegistroNotaRepository _repo;
        private RegistroNota _ent;

        TextBox txtCodigo, txtNombre, txtApellido, txtLaboratorio, txtParcial, txtAsistencia;
        Button btnGuardar, btnCancelar;

        public frmRegistrarNotaCmd(int id)
        {
            _id = id;

            this.Text = "Editar Estudiante";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Width = 420;
            this.Height = 350;

            CrearControles();
            this.Load += Frm_Load;
        }

        private void CrearControles()
        {
            int xL = 20, xT = 130, y = 20, sep = 34, wT = 230;

            Controls.Add(new Label { Text = "Codigo:", Location = new Point(xL, y), AutoSize = true });
            txtCodigo = new TextBox { Location = new Point(xT, y - 3), Width = wT };
            Controls.Add(txtCodigo);

            y += sep;
            Controls.Add(new Label { Text = "Nombre:", Location = new Point(xL, y), AutoSize = true });
            txtNombre = new TextBox { Location = new Point(xT, y - 3), Width = wT };
            Controls.Add(txtNombre);

            y += sep;
            Controls.Add(new Label { Text = "Apellido:", Location = new Point(xL, y), AutoSize = true });
            txtApellido = new TextBox { Location = new Point(xT, y - 3), Width = wT };
            Controls.Add(txtApellido);

            y += sep;
            Controls.Add(new Label { Text = "Laboratorio:", Location = new Point(xL, y), AutoSize = true });
            txtLaboratorio = new TextBox { Location = new Point(xT, y - 3), Width = 80 };
            Controls.Add(txtLaboratorio);

            y += sep;
            Controls.Add(new Label { Text = "Parcial:", Location = new Point(xL, y), AutoSize = true });
            txtParcial = new TextBox { Location = new Point(xT, y - 3), Width = 80 };
            Controls.Add(txtParcial);

            y += sep;
            Controls.Add(new Label { Text = "Asistencia:", Location = new Point(xL, y), AutoSize = true });
            txtAsistencia = new TextBox { Location = new Point(xT, y - 3), Width = 80 };
            Controls.Add(txtAsistencia);

            btnGuardar = new Button { Text = "Guardar", Location = new Point(130, y + 40), Width = 100 };
            btnCancelar = new Button { Text = "Cancelar", Location = new Point(240, y + 40), Width = 100 };

            btnGuardar.Click += BtnGuardar_Click;
            btnCancelar.Click += (s, e) => this.Close();

            txtLaboratorio.KeyPress += Numeric_KeyPress;
            txtParcial.KeyPress += Numeric_KeyPress;
            txtAsistencia.KeyPress += Numeric_KeyPress;

            Controls.Add(btnGuardar);
            Controls.Add(btnCancelar);
        }

        private void Frm_Load(object sender, EventArgs e)
        {
            _uow = new UnitOfWork();
            _repo = new RegistroNotaRepository(_uow);

            _ent = _repo.GetById(_id);

            if (_ent == null)
            {
                Close();
                return;
            }

            txtCodigo.Text = _ent.Codigo;
            txtNombre.Text = _ent.Nombre;
            txtApellido.Text = _ent.Apellido;
            txtLaboratorio.Text = _ent.Laboratorio.ToString(CultureInfo.InvariantCulture);
            txtParcial.Text = _ent.Parcial.ToString(CultureInfo.InvariantCulture);
            txtAsistencia.Text = _ent.Asistencia.ToString(CultureInfo.InvariantCulture);
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            decimal lab, par, asi;

            if (!TryDec(txtLaboratorio.Text, out lab) ||
                !TryDec(txtParcial.Text, out par) ||
                !TryDec(txtAsistencia.Text, out asi))
            {
                MessageBox.Show("Notas inválidas");
                return;
            }

            if (!EnRango(lab) || !EnRango(par) || !EnRango(asi))
            {
                MessageBox.Show("Notas deben estar entre 0 y 10");
                return;
            }

            _ent.Codigo = txtCodigo.Text.ToUpperInvariant().Trim();
            _ent.Nombre = txtNombre.Text.ToUpperInvariant().Trim();
            _ent.Apellido = txtApellido.Text.ToUpperInvariant().Trim();
            _ent.Laboratorio = lab;
            _ent.Parcial = par;
            _ent.Asistencia = asi;
            _ent.NotaFinal = lab * 0.5m + par * 0.4m + asi * 0.1m;

            try
            {
                _uow.Begin();
                _repo.Update(_ent);
                _uow.Commit();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch
            {
                _uow.Rollback();
                MessageBox.Show("Error al actualizar");
            }
        }

        private static bool TryDec(string s, out decimal v)
        {
            s = (s ?? "").Replace(',', '.');
            return decimal.TryParse(s, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out v);
        }

        private static bool EnRango(decimal v) => v >= 0m && v <= 10m;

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

