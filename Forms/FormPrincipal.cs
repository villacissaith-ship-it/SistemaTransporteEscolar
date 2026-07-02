namespace SistemaTransporteEscolar.Forms
{
    public class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            IsMdiContainer = true;
            Text = "Sistema de Control de Transporte Escolar";
            Width = 1100;
            Height = 700;
            StartPosition = FormStartPosition.CenterScreen;

            var menu = new MenuStrip();

            var menuEstudiantes = new ToolStripMenuItem("Estudiantes");
            menuEstudiantes.Click += (s, e) => AbrirHijo(new FormEstudiantes());

            var menuRutas = new ToolStripMenuItem("Rutas");
            menuRutas.Click += (s, e) => AbrirHijo(new FormRutas());

            var menuConductores = new ToolStripMenuItem("Conductores");
            menuConductores.Click += (s, e) => AbrirHijo(new FormConductores());

            var menuVehiculos = new ToolStripMenuItem("Vehículos");
            menuVehiculos.Click += (s, e) => AbrirHijo(new FormVehiculos());

            var menuReporte = new ToolStripMenuItem("Reporte: Estudiantes por Ruta");
            menuReporte.Click += (s, e) => AbrirHijo(new FormReporte());

            var menuSalir = new ToolStripMenuItem("Salir");
            menuSalir.Click += (s, e) => Close();

            menu.Items.Add(menuEstudiantes);
            menu.Items.Add(menuRutas);
            menu.Items.Add(menuConductores);
            menu.Items.Add(menuVehiculos);
            menu.Items.Add(menuReporte);
            menu.Items.Add(menuSalir);

            MainMenuStrip = menu;
            Controls.Add(menu);

            var lblBienvenida = new Label
            {
                Text = "Bienvenido al Sistema de Control de Transporte Escolar\n\nUse el menú superior para gestionar Estudiantes, Rutas,\nConductores, Vehículos y ver el reporte de estudiantes por ruta.",
                AutoSize = false,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 12)
            };
            Controls.Add(lblBienvenida);
            lblBienvenida.BringToFront();
        }

        private void AbrirHijo(Form hijo)
        {
            hijo.MdiParent = this;
            hijo.WindowState = FormWindowState.Maximized;
            hijo.Show();
        }
    }
}
