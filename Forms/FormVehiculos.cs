using SistemaTransporteEscolar.Data;
using SistemaTransporteEscolar.Models;

namespace SistemaTransporteEscolar.Forms
{
    public class FormVehiculos : Form
    {
        private readonly AppDbContext _context = new();
        private DataGridView _grid = null!;
        private TextBox _txtPlaca = null!, _txtModelo = null!, _txtCapacidad = null!;
        private ComboBox _cmbConductor = null!;
        private Button _btnNuevo = null!, _btnGuardar = null!, _btnEditar = null!, _btnEliminar = null!, _btnCancelar = null!;
        private int? _idSeleccionado = null;
        private bool _modoEdicion = false;

        public FormVehiculos()
        {
            Text = "Gestión de Vehículos";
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
            Controls.Add(new Label { Text = "Placa:", Left = 10, Top = top, Width = 100 });
            _txtPlaca = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtPlaca);

            top += 35;
            Controls.Add(new Label { Text = "Modelo:", Left = 10, Top = top, Width = 100 });
            _txtModelo = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtModelo);

            top += 35;
            Controls.Add(new Label { Text = "Capacidad:", Left = 10, Top = top, Width = 100 });
            _txtCapacidad = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtCapacidad);

            top += 35;
            Controls.Add(new Label { Text = "Conductor:", Left = 10, Top = top, Width = 100 });
            _cmbConductor = new ComboBox { Left = 120, Top = top, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Nombre", ValueMember = "ConductorId" };
            Controls.Add(_cmbConductor);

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
            var conductores = _context.Conductores.ToList();
            conductores.Insert(0, new Conductor { ConductorId = 0, Nombre = "(Sin asignar)" });
            _cmbConductor.DataSource = conductores;
        }

        private void CargarGrid()
        {
            _grid.DataSource = null;
            _grid.DataSource = _context.Vehiculos
                .Select(v => new
                {
                    v.VehiculoId,
                    v.Placa,
                    v.Modelo,
                    v.Capacidad,
                    Conductor = v.Conductor != null ? v.Conductor.Nombre : "(Sin asignar)"
                })
                .ToList();
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _idSeleccionado = (int)row.Cells["VehiculoId"].Value;
            var vehiculo = _context.Vehiculos.Find(_idSeleccionado);
            if (vehiculo == null) return;

            _txtPlaca.Text = vehiculo.Placa;
            _txtModelo.Text = vehiculo.Modelo;
            _txtCapacidad.Text = vehiculo.Capacidad.ToString();
            _cmbConductor.SelectedValue = vehiculo.ConductorId ?? 0;
        }

        private void IniciarNuevo()
        {
            _modoEdicion = false;
            _idSeleccionado = null;
            _txtPlaca.Clear();
            _txtModelo.Clear();
            _txtCapacidad.Clear();
            _cmbConductor.SelectedIndex = 0;
            _txtPlaca.Focus();
        }

        private void IniciarEdicion()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un vehículo de la lista primero.");
                return;
            }
            _modoEdicion = true;
        }

        private void Guardar()
        {
            if (string.IsNullOrWhiteSpace(_txtPlaca.Text) || string.IsNullOrWhiteSpace(_txtModelo.Text))
            {
                MessageBox.Show("Placa y Modelo son obligatorios.");
                return;
            }
            if (!int.TryParse(_txtCapacidad.Text, out int capacidad) || capacidad <= 0)
            {
                MessageBox.Show("Ingrese una capacidad válida (número mayor a 0).");
                return;
            }

            int? conductorId = (int)(_cmbConductor.SelectedValue ?? 0) == 0 ? null : (int)_cmbConductor.SelectedValue!;

            if (_modoEdicion && _idSeleccionado != null)
            {
                var vehiculo = _context.Vehiculos.Find(_idSeleccionado);
                if (vehiculo != null)
                {
                    vehiculo.Placa = _txtPlaca.Text.Trim();
                    vehiculo.Modelo = _txtModelo.Text.Trim();
                    vehiculo.Capacidad = capacidad;
                    vehiculo.ConductorId = conductorId;
                    _context.SaveChanges();
                }
            }
            else
            {
                var vehiculo = new Vehiculo
                {
                    Placa = _txtPlaca.Text.Trim(),
                    Modelo = _txtModelo.Text.Trim(),
                    Capacidad = capacidad,
                    ConductorId = conductorId
                };
                _context.Vehiculos.Add(vehiculo);
                _context.SaveChanges();
            }

            Limpiar();
            CargarGrid();
        }

        private void Eliminar()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un vehículo de la lista primero.");
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar este vehículo?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var vehiculo = _context.Vehiculos.Find(_idSeleccionado);
            if (vehiculo != null)
            {
                _context.Vehiculos.Remove(vehiculo);
                _context.SaveChanges();
            }
            Limpiar();
            CargarGrid();
        }

        private void Limpiar()
        {
            _modoEdicion = false;
            _idSeleccionado = null;
            _txtPlaca.Clear();
            _txtModelo.Clear();
            _txtCapacidad.Clear();
            if (_cmbConductor.Items.Count > 0) _cmbConductor.SelectedIndex = 0;
        }
    }
}
