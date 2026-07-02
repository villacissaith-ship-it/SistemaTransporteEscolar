using SistemaTransporteEscolar.Data;
using SistemaTransporteEscolar.Models;

namespace SistemaTransporteEscolar.Forms
{
    public class FormEstudiantes : Form
    {
        private readonly AppDbContext _context = new();
        private DataGridView _grid = null!;
        private TextBox _txtNombre = null!, _txtGrado = null!, _txtDireccion = null!;
        private ComboBox _cmbRuta = null!;
        private Button _btnNuevo = null!, _btnGuardar = null!, _btnEditar = null!, _btnEliminar = null!, _btnCancelar = null!;
        private int? _idSeleccionado = null;
        private bool _modoEdicion = false;

        public FormEstudiantes()
        {
            Text = "Gestión de Estudiantes";
            Width = 900;
            Height = 620;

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
            Controls.Add(new Label { Text = "Grado:", Left = 10, Top = top, Width = 100 });
            _txtGrado = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtGrado);

            top += 35;
            Controls.Add(new Label { Text = "Dirección:", Left = 10, Top = top, Width = 100 });
            _txtDireccion = new TextBox { Left = 120, Top = top, Width = 300 };
            Controls.Add(_txtDireccion);

            top += 35;
            Controls.Add(new Label { Text = "Ruta:", Left = 10, Top = top, Width = 100 });
            _cmbRuta = new ComboBox { Left = 120, Top = top, Width = 300, DropDownStyle = ComboBoxStyle.DropDownList, DisplayMember = "Nombre", ValueMember = "RutaId" };
            Controls.Add(_cmbRuta);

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
            var rutas = _context.Rutas.ToList();
            rutas.Insert(0, new Ruta { RutaId = 0, Nombre = "(Sin asignar)" });
            _cmbRuta.DataSource = rutas;
        }

        private void CargarGrid()
        {
            _grid.DataSource = null;
            _grid.DataSource = _context.Estudiantes
                .Select(e => new
                {
                    e.EstudianteId,
                    e.Nombre,
                    e.Grado,
                    e.Direccion,
                    Ruta = e.Ruta != null ? e.Ruta.Nombre : "(Sin asignar)"
                })
                .ToList();
        }

        private void Grid_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _grid.Rows[e.RowIndex];
            _idSeleccionado = (int)row.Cells["EstudianteId"].Value;
            var estudiante = _context.Estudiantes.Find(_idSeleccionado);
            if (estudiante == null) return;

            _txtNombre.Text = estudiante.Nombre;
            _txtGrado.Text = estudiante.Grado;
            _txtDireccion.Text = estudiante.Direccion;
            _cmbRuta.SelectedValue = estudiante.RutaId ?? 0;
        }

        private void IniciarNuevo()
        {
            _modoEdicion = false;
            _idSeleccionado = null;
            _txtNombre.Clear();
            _txtGrado.Clear();
            _txtDireccion.Clear();
            _cmbRuta.SelectedIndex = 0;
            _txtNombre.Focus();
        }

        private void IniciarEdicion()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un estudiante de la lista primero.");
                return;
            }
            _modoEdicion = true;
        }

        private void Guardar()
        {
            if (string.IsNullOrWhiteSpace(_txtNombre.Text) || string.IsNullOrWhiteSpace(_txtGrado.Text))
            {
                MessageBox.Show("Nombre y Grado son obligatorios.");
                return;
            }

            int? rutaId = (int)(_cmbRuta.SelectedValue ?? 0) == 0 ? null : (int)_cmbRuta.SelectedValue!;

            if (_modoEdicion && _idSeleccionado != null)
            {
                var estudiante = _context.Estudiantes.Find(_idSeleccionado);
                if (estudiante != null)
                {
                    estudiante.Nombre = _txtNombre.Text.Trim();
                    estudiante.Grado = _txtGrado.Text.Trim();
                    estudiante.Direccion = _txtDireccion.Text.Trim();
                    estudiante.RutaId = rutaId;
                    _context.SaveChanges();
                }
            }
            else
            {
                var estudiante = new Estudiante
                {
                    Nombre = _txtNombre.Text.Trim(),
                    Grado = _txtGrado.Text.Trim(),
                    Direccion = _txtDireccion.Text.Trim(),
                    RutaId = rutaId
                };
                _context.Estudiantes.Add(estudiante);
                _context.SaveChanges();
            }

            Limpiar();
            CargarGrid();
        }

        private void Eliminar()
        {
            if (_idSeleccionado == null)
            {
                MessageBox.Show("Seleccione un estudiante de la lista primero.");
                return;
            }
            if (MessageBox.Show("¿Está seguro de eliminar este estudiante?", "Confirmar", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            var estudiante = _context.Estudiantes.Find(_idSeleccionado);
            if (estudiante != null)
            {
                _context.Estudiantes.Remove(estudiante);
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
            _txtGrado.Clear();
            _txtDireccion.Clear();
            if (_cmbRuta.Items.Count > 0) _cmbRuta.SelectedIndex = 0;
        }
    }
}
