using SistemaTransporteEscolar.Data;

namespace SistemaTransporteEscolar.Forms
{
    public class FormReporte : Form
    {
        private readonly AppDbContext _context = new();
        private TreeView _tree = null!;
        private Label _lblResumen = null!;
        private Button _btnActualizar = null!;

        public FormReporte()
        {
            Text = "Reporte: Estudiantes por Ruta";
            Width = 700;
            Height = 600;

            ConstruirUI();
            GenerarReporte();
        }

        private void ConstruirUI()
        {
            _lblResumen = new Label { Left = 10, Top = 10, Width = 650, Height = 25, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            Controls.Add(_lblResumen);

            _btnActualizar = new Button { Text = "Actualizar", Left = 10, Top = 40, Width = 100 };
            _btnActualizar.Click += (s, e) => GenerarReporte();
            Controls.Add(_btnActualizar);

            _tree = new TreeView { Left = 10, Top = 80, Width = 650, Height = 460, Font = new Font("Segoe UI", 10) };
            Controls.Add(_tree);
        }

        private void GenerarReporte()
        {
            _tree.Nodes.Clear();

            // Se incluyen todas las rutas, incluso las que no tienen estudiantes asignados
            var rutas = _context.Rutas
                .Select(r => new
                {
                    r.RutaId,
                    r.Nombre,
                    Vehiculo = r.Vehiculo != null ? r.Vehiculo.Placa : "Sin vehículo",
                    Conductor = r.Vehiculo != null && r.Vehiculo.Conductor != null ? r.Vehiculo.Conductor.Nombre : "Sin conductor",
                    Estudiantes = r.Estudiantes.Select(e => new { e.Nombre, e.Grado }).ToList()
                })
                .ToList();

            int totalEstudiantes = 0;

            foreach (var ruta in rutas)
            {
                var nodoRuta = new TreeNode($"{ruta.Nombre}  (Vehículo: {ruta.Vehiculo} | Conductor: {ruta.Conductor})  -  {ruta.Estudiantes.Count} estudiante(s)");

                foreach (var estudiante in ruta.Estudiantes)
                {
                    nodoRuta.Nodes.Add(new TreeNode($"{estudiante.Nombre} - {estudiante.Grado}"));
                    totalEstudiantes++;
                }

                if (ruta.Estudiantes.Count == 0)
                    nodoRuta.Nodes.Add(new TreeNode("(Sin estudiantes asignados)"));

                _tree.Nodes.Add(nodoRuta);
            }

            // También se muestran los estudiantes sin ruta asignada
            var sinRuta = _context.Estudiantes.Where(e => e.RutaId == null)
                .Select(e => new { e.Nombre, e.Grado }).ToList();

            if (sinRuta.Count > 0)
            {
                var nodoSinRuta = new TreeNode($"(Sin ruta asignada)  -  {sinRuta.Count} estudiante(s)");
                foreach (var estudiante in sinRuta)
                {
                    nodoSinRuta.Nodes.Add(new TreeNode($"{estudiante.Nombre} - {estudiante.Grado}"));
                    totalEstudiantes++;
                }
                _tree.Nodes.Add(nodoSinRuta);
            }

            _tree.ExpandAll();
            _lblResumen.Text = $"Total de rutas: {rutas.Count}   |   Total de estudiantes: {totalEstudiantes}";
        }
    }
}
