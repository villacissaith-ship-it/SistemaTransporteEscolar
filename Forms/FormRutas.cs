using SistemaTransporteEscolar.Data;
using SistemaTransporteEscolar.Models;

namespace SistemaTransporteEscolar.Forms
{
    public class FormRutas : Form
    {
        private readonly AppDbContext _context = new();
        private DataGridView _grid = null!;
        private TextBox _txtNombre = null!, _txtDescripcion = null!;
        private ComboBox _cmbVehiculo = null!;
        private Button _btnNuevo = null!, _btnGuardar = null!, _btnEditar = null!, _btnEliminar = null!, _btnCancelar = null!;
        private int? _idSeleccionado = null;
        private bool _modoEdicion = false;

        public FormRutas()
        {
            Text = "Gestión de Rutas";
            Width = 900;
            Height = 600;

            ConstruirUI();
            CargarCombos();
            CargarGrid();
        }

        private void ConstruirUI()
        {
            _grid = new DataGridView
            {
                Top = 10, Left = 10, Width = 860, Height = 280,
                ReadOnly = true, AllowUserToAddRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _grid.CellClick += Grid_CellClick;
            Controls.Add(_grid);

            int top = 310;
            Controls.Add(new Label { Text = "Nombre:", Left = 10, Top = top, Width = 100 });
            _txtNombre = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtNombre);

            top += 35;
            Controls.Add(new Label { Text = "Descripción:", Left = 10, Top = top, Width = 100 });
            _txtDescripcion = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtDescripcion);

            top += 35;
            Controls.Add(new Label { Text = "Vehículo:", Left = 10, Top = top, Width = 100 });
            _cmbVehiculo = new ComboBox { Left = 120, Top = top, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Placa", ValueMember = "VehiculoId" };
            Controls.Add(_cmbVehiculo);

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

        private void CargarCombos()
        {
            var vehiculos = _context.Vehiculos.ToList();
            vehiculos.Insert(0, new Vehiculo { VehiculoId = 0, Placa = "(Sin asignar)" });
            _cmbVehiculo.DataSource = vehiculos;
        }

        private void CargarGrid()
        {
            _grid.DataSource = null;
            _grid.DataSource = _context.Rutas
                .Select(r => new
                {
                    r.RutaId,
                    r.Nombre,
                    r.Descripcion,
                    Vehiculo = r.Vehiculo != null ? r.Vehiculo.Placa : "(Sin asignar)"
                })
                .ToList();
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _idSeleccionado = (int)row.Cells["RutaId"].Value;
            var ruta = _context.Rutas.Find(_idSeleccionado);
            if (ruta == null) return;

            _txtNombre.Text = ruta.Nombre;
            _txtDescripcion.Text = ruta.Descripcion;
            _cmbVehiculo.SelectedValue = ruta.VehiculoId ?? 0;
        }

        private void IniciarNuevo()
        {
            _modoEdicion = false;
            _idSeleccionado = null;
            _txtNombre.Clear();
            _txtDescripcion.Clear();
            _cmbVehiculo.SelectedIndex = 0;
            _txtNombre.Focus();
        }

        private void IniciarEdicion()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione una ruta de la lista primero.");
                return;
            }
            _modoEdicion = true;
        }

        private void Guardar()
        {
            if (string.IsNullOrWhiteSpace(_txtNombre.Text))
            {
                MessageBox.Show("El nombre de la ruta es obligatorio.");
                return;
            }

            int? vehiculoId = (int)(_cmbVehiculo.SelectedValue ?? 0) == 0 ? null : (int)_cmbVehiculo.SelectedValue!;

            if (_modoEdicion && _idSeleccionado != null)
            {
                var ruta = _context.Rutas.Find(_idSeleccionado);
                if (ruta != null)
                {
                    ruta.Nombre = _txtNombre.Text.Trim();
                    ruta.Descripcion = _txtDescripcion.Text.Trim();
                    ruta.VehiculoId = vehiculoId;
                    _context.SaveChanges();
                }
            }
            else
            {
                var ruta = new Ruta
                {
                    Nombre = _txtNombre.Text.Trim(),
                    Descripcion = _txtDescripcion.Text.Trim(),
                    VehiculoId = vehiculoId
                };
                _context.Rutas.Add(ruta);
                _context.SaveChanges();
            }

            Limpiar();
            CargarGrid();
        }

        private void Eliminar()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione una ruta de la lista primero.");
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar esta ruta?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var ruta = _context.Rutas.Find(_idSeleccionado);
            if (ruta != null)
            {
                _context.Rutas.Remove(ruta);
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
            _txtDescripcion.Clear();
            if (_cmbVehiculo.Items.Count > 0) _cmbVehiculo.SelectedIndex = 0;
        }
    }
}
