using SistemaTransporteEscolar.Models;

namespace SistemaTransporteEscolar.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            // Crea la base de datos si no existe (sin necesidad de migraciones)
            context.Database.EnsureCreated();

            if (context.Conductores.Any())
                return; // Ya hay datos, no se vuelve a sembrar

            var conductor1 = new Conductor { Nombre = "Carlos Pérez", Licencia = "LIC-001", Telefono = "0991234567" };
            var conductor2 = new Conductor { Nombre = "María Torres", Licencia = "LIC-002", Telefono = "0987654321" };
            context.Conductores.AddRange(conductor1, conductor2);
            context.SaveChanges();

            var vehiculo1 = new Vehiculo { Placa = "GYE-1234", Modelo = "Hino AK 2020", Capacidad = 30, ConductorId = conductor1.ConductorId };
            var vehiculo2 = new Vehiculo { Placa = "GYE-5678", Modelo = "Chevrolet NPR 2019", Capacidad = 25, ConductorId = conductor2.ConductorId };
            context.Vehiculos.AddRange(vehiculo1, vehiculo2);
            context.SaveChanges();

            var ruta1 = new Ruta { Nombre = "Ruta Norte", Descripcion = "Cubre el sector norte de la ciudad", VehiculoId = vehiculo1.VehiculoId };
            var ruta2 = new Ruta { Nombre = "Ruta Sur", Descripcion = "Cubre el sector sur de la ciudad", VehiculoId = vehiculo2.VehiculoId };
            context.Rutas.AddRange(ruta1, ruta2);
            context.SaveChanges();

            context.Estudiantes.AddRange(
                new Estudiante { Nombre = "Ana Gómez", Grado = "5to Básica", Direccion = "Av. Norte 123", RutaId = ruta1.RutaId },
                new Estudiante { Nombre = "Luis Salazar", Grado = "6to Básica", Direccion = "Av. Norte 456", RutaId = ruta1.RutaId },
                new Estudiante { Nombre = "Sofía Ramírez", Grado = "4to Básica", Direccion = "Av. Sur 789", RutaId = ruta2.RutaId }
            );
            context.SaveChanges();
        }
    }
}
