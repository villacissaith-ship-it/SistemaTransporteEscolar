using SistemaTransporteEscolar.Data;
using SistemaTransporteEscolar.Models;

namespace SistemaTransporteEscolar.Forms
{
    public class FormConductores : Form
    {
        private readonly AppDbContext _context = new();
        private DataGridView _grid = null!;
        private TextBox _txtNombre = null!, _txtLicencia = null!, _txtTelefono = null!;
        private Button _btnNuevo = null!, _btnGuardar = null!, _btnEditar = null!, _btnEliminar = null!, _btnCancelar = null!;
        private int? _idSeleccionado = null;
        private bool _modoEdicion = false;

        public FormConductores()
        {
            Text = "Gestión de Conductores";
            Width = 900;
            Height = 600;

            ConstruirUI();
            CargarGrid();
        }

        private void ConstruirUI()
        {
            _grid = new DataGridView
            {
                Top = 10, Left = 10, Width = 860, Height = 300,
                ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _grid.CellClick += Grid_CellClick;
            Controls.Add(_grid);

            int top = 330;
            Controls.Add(new Label { Text = "Nombre:", Left = 10, Top = top, Width = 100 });
            _txtNombre = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtNombre);

            top += 35;
            Controls.Add(new Label { Text = "Licencia:", Left = 10, Top = top, Width = 100 });
            _txtLicencia = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtLicencia);

            top += 35;
            Controls.Add(new Label { Text = "Teléfono:", Left = 10, Top = top, Width = 100 });
            _txtTelefono = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtTelefono);

            top += 45;
            _btnNuevo = new Button { Text = "Nuevo", Left = 10, Top = top, Width = 90 };
            _btnNuevo.Click += (s, e) => IniciarNuevo();
            _btnEditar = new Button { Text = "Editar", Left = 110, Top = top, Width = 90 };
            _btnEditar.Click += (s, e) => IniciarEdicion();
            _btnGuardar = new Button { Text = "Guardar", Left = 210, Top = top, Width = 90 };
            _btnGuardar.Click += (s, e) => Guardar();
            _btnEliminar = new Button { Text = "Eliminar", Left = 310, Top = top, Width = 90 };
            _btnEliminar.Click += (s, e) => Eliminar();
            _btnCancelar = new Button { Text = "Cancelar", Left = 410, Top = top, Width = 90 };
            _btnCancelar.Click += (s, e) => Limpiar();

            Controls.Add(_btnNuevo);
            Controls.Add(_btnEditar);
            Controls.Add(_btnGuardar);
            Controls.Add(_btnEliminar);
            Controls.Add(_btnCancelar);
        }

        private void CargarGrid()
        {
            _grid.DataSource = null;
            _grid.DataSource = _context.Conductores
                .Select(c => new { c.ConductorId, c.Nombre, c.Licencia, c.Telefono })
                .ToList();
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _idSeleccionado = (int)row.Cells["ConductorId"].Value;
            _txtNombre.Text = row.Cells["Nombre"].Value?.ToString();
            _txtLicencia.Text = row.Cells["Licencia"].Value?.ToString();
            _txtTelefono.Text = row.Cells["Telefono"].Value?.ToString();
        }

        private void IniciarNuevo()
        {
            _modoEdicion = false;
            _idSeleccionado = null;
            _txtNombre.Clear();
            _txtLicencia.Clear();
            _txtTelefono.Clear();
            _txtNombre.Focus();
        }

        private void IniciarEdicion()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un conductor de la lista primero.");
                return;
            }
            _modoEdicion = true;
        }

        private void Guardar()
        {
            if (string.IsNullOrWhiteSpace(_txtNombre.Text) || string.IsNullOrWhiteSpace(_txtLicencia.Text))
            {
                MessageBox.Show("Nombre y Licencia son obligatorios.");
                return;
            }

            if (_modoEdicion && _idSeleccionado != null)
            {
                var conductor = _context.Conductores.Find(_idSeleccionado);
                if (conductor != null)
                {
                    conductor.Nombre = _txtNombre.Text.Trim();
                    conductor.Licencia = _txtLicencia.Text.Trim();
                    conductor.Telefono = _txtTelefono.Text.Trim();
                    _context.SaveChanges();
                }
            }
            else
            {
                var conductor = new Conductor
                {
                    Nombre = _txtNombre.Text.Trim(),
                    Licencia = _txtLicencia.Text.Trim(),
                    Telefono = _txtTelefono.Text.Trim()
                };
                _context.Conductores.Add(conductor);
                _context.SaveChanges();
            }

            Limpiar();
            CargarGrid();
        }

        private void Eliminar()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un conductor de la lista primero.");
                return;
            }

            if (MessageBox.Show("¿Está seguro de eliminar este conductor?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var conductor = _context.Conductores.Find(_idSeleccionado);
            if (conductor != null)
            {
                _context.Conductores.Remove(conductor);
                _context.SaveChanges();
            }
            Limpiar();
            CargarGrid();
        }

        private void Limpiar()
        {
            _modoEdicion = false;
            _idSeleccionado = null;
            _txtNombre.Clear();
            _txtLicencia.Clear();
            _txtTelefono.Clear();
        }
    }
}
