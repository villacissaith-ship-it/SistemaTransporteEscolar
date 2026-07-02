using SistemaTransporteEscolar.Data;
using SistemaTransporteEscolar.Forms;

namespace SistemaTransporteEscolar
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var context = new AppDbContext())
            {
                DbInitializer.Initialize(context);
            }

            Application.Run(new FormPrincipal());
        }
    }
}
