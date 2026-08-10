namespace ProyectoEcoCycle.Components.Data
{
    using Microsoft.EntityFrameworkCore;
    using ProyectoEcoCycle.Shared.Domain;

    public class EcocycleDBContext : DbContext
    {
        public EcocycleDBContext(DbContextOptions<EcocycleDBContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<EmpresaRecolectora> EmpresasRecolectoras { get; set; }
        public DbSet<PuntoRecoleccion> PuntosRecoleccion { get; set; }
        public DbSet<MaterialReciclable> MaterialesReciclables { get; set; }
        public DbSet<Entrega> Entregas { get; set; }
        public DbSet<SolicitudRecogida> SolicitudesRecogida { get; set; }
        public DbSet<Recompensa> Recompensas { get; set; }
        public DbSet<UsuarioRecompensa> UsuariosRecompensas { get; set; }
        public DbSet<Notificacion> Notificaciones { get; set; }
        public DbSet<TarifaMaterial> TarifasMateriales { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Tabla Usuario
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.ToTable("Usuario");

                entity.HasKey(e => e.IdUsuario)
                      .HasName("pk_usuario");

                entity.Property(e => e.IdUsuario)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Nombre)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Correo)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.HasIndex(e => e.Correo)
                      .IsUnique();

                entity.Property(e => e.Contrasena)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.Puntos)
                      .HasDefaultValue(0);

                entity.Property(e => e.Rol)
                      .HasMaxLength(30)
                      .IsRequired()
                      .HasDefaultValue(UsuarioRoles.Usuario);

                entity.Property(e => e.FotoPerfil)
                      .HasMaxLength(255);

                entity.Property(e => e.FechaRegistro)
                      .HasColumnType("datetime2")
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.NotificarAprobadas)
                      .HasDefaultValue(true);

                entity.Property(e => e.NotificarRechazadas)
                      .HasDefaultValue(true);

                entity.Property(e => e.NotificarRecompensas)
                      .HasDefaultValue(true);

                entity.Property(e => e.NotificarSistema)
                      .HasDefaultValue(true);

                entity.Property(e => e.IdPuntoFavorito)
                      .IsRequired(false);
            });

            // Tabla EmpresaRecolectora
            modelBuilder.Entity<EmpresaRecolectora>(entity =>
            {
                entity.ToTable("EmpresaRecolectora");

                entity.HasKey(e => e.IdEmpresa)
                      .HasName("pk_empresa_recolectora");

                entity.Property(e => e.IdEmpresa)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Nombre)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Capacidad)
                      .IsRequired();
            });

            // Tabla PuntoRecoleccion
            modelBuilder.Entity<PuntoRecoleccion>(entity =>
            {
                entity.ToTable("PuntoRecoleccion");

                entity.HasKey(e => e.IdPunto)
                      .HasName("pk_punto_recoleccion");

                entity.Property(e => e.IdPunto)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Direccion)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.Latitud)
                      .IsRequired();

                entity.Property(e => e.Longitud)
                      .IsRequired();

                entity.Property(e => e.IdEmpresa)
                      .IsRequired();

                entity.HasOne<EmpresaRecolectora>()
                      .WithMany()
                      .HasForeignKey(e => e.IdEmpresa)
                      .HasConstraintName("fk_punto_empresa");

                entity.Property(e => e.Estado)
                      .HasMaxLength(100)
                      .IsRequired();

                entity.Property(e => e.Municipio)
                      .HasMaxLength(100)
                      .IsRequired();
            });
            // Tabla MaterialReciclable
            modelBuilder.Entity<MaterialReciclable>(entity =>
            {
                entity.ToTable("MaterialReciclable");

                entity.HasKey(e => e.IdMaterial)
                      .HasName("pk_material_reciclable");

                entity.Property(e => e.IdMaterial)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Tipo)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.Peso)
                      .IsRequired();
            });

            // Tabla Entrega
            modelBuilder.Entity<Entrega>(entity =>
            {
                entity.ToTable("Entrega");

                entity.HasKey(e => e.IdEntrega)
                      .HasName("pk_entrega");

                entity.Property(e => e.IdEntrega)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Fecha)
                      .HasColumnType("datetime2")
                      .IsRequired();

                entity.Property(e => e.Estado)
                      .HasMaxLength(50)
                      .IsRequired()
                      .HasDefaultValue(EntregaEstados.Pendiente);

                entity.Property(e => e.PuntosCalculados)
                      .IsRequired()
                      .HasDefaultValue(0);

                entity.Property(e => e.Observaciones)
                      .HasMaxLength(300)
                      .HasDefaultValue(string.Empty);

                entity.Property(e => e.FechaRevision)
                      .HasColumnType("datetime2");

                entity.Property(e => e.IdAdministradorRevision)
                      .IsRequired(false);

                entity.Property(e => e.ComentarioRevision)
                      .HasMaxLength(300)
                      .HasDefaultValue(string.Empty);

                entity.Property(e => e.IdUsuario)
                      .IsRequired();

                entity.Property(e => e.IdMaterial)
                      .IsRequired();

                entity.Property(e => e.IdPunto)
                      .IsRequired();

                entity.HasOne<PuntoRecoleccion>()
                      .WithMany()
                      .HasForeignKey(e => e.IdPunto)
                      .HasConstraintName("fk_entrega_punto");

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.IdUsuario)
                      .HasConstraintName("fk_entrega_usuario");

                entity.HasOne<MaterialReciclable>()
                      .WithMany()
                      .HasForeignKey(e => e.IdMaterial)
                      .HasConstraintName("fk_entrega_material");
            });

            // Tabla SolicitudRecogida
            modelBuilder.Entity<SolicitudRecogida>(entity =>
            {
                entity.ToTable("SolicitudRecogida");

                entity.HasKey(e => e.IdSolicitud)
                      .HasName("pk_solicitud_recogida");

                entity.Property(e => e.IdSolicitud)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.IdUsuario)
                      .IsRequired();

                entity.Property(e => e.Direccion)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.TipoMaterial)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.FechaHoraSolicitada)
                      .HasColumnType("datetime2")
                      .IsRequired();

                entity.Property(e => e.Observaciones)
                      .HasMaxLength(300)
                      .HasDefaultValue(string.Empty);

                entity.Property(e => e.Estado)
                      .HasMaxLength(50)
                      .IsRequired()
                      .HasDefaultValue(SolicitudRecogidaEstados.Pendiente);

                entity.Property(e => e.FechaCreacion)
                      .HasColumnType("datetime2")
                      .HasDefaultValueSql("GETDATE()");

                entity.Property(e => e.FechaHoraAgendada)
                      .HasColumnType("datetime2");

                entity.Property(e => e.FechaCompletada)
                      .HasColumnType("datetime2");

                entity.Property(e => e.IdRecolectorAsignado)
                      .IsRequired(false);

                entity.Property(e => e.ComentarioRecolector)
                      .HasMaxLength(300)
                      .HasDefaultValue(string.Empty);

                entity.Property(e => e.PesoKg)
                      .HasColumnType("float")
                      .HasDefaultValue(0);

                entity.Property(e => e.PuntosOtorgados)
                      .HasDefaultValue(0);

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.IdUsuario)
                      .HasConstraintName("fk_solicitudrecogida_usuario");
            });

            // Tabla Recompensa
            modelBuilder.Entity<Recompensa>(entity =>
            {
                entity.ToTable("Recompensa");

                entity.HasKey(e => e.IdRecompensa)
                      .HasName("pk_recompensa");

                entity.Property(e => e.IdRecompensa)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Nombre)
                      .HasMaxLength(120)
                      .IsRequired();

                entity.Property(e => e.Descripcion)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.CodigoCupon)
                      .HasMaxLength(50)
                      .IsRequired(false);

                entity.Property(e => e.PuntosNecesarios)
                      .IsRequired();

                entity.Property(e => e.Activa)
                      .HasDefaultValue(true);

                entity.Property(e => e.Imagen)
                      .HasMaxLength(255);
            });
            // Tabla UsuarioRecompensa
            modelBuilder.Entity<UsuarioRecompensa>(entity =>
            {
                entity.ToTable("UsuarioRecompensa");

                entity.HasKey(e => new { e.IdUsuario, e.IdRecompensa })
                      .HasName("pk_usuario_recompensa");

                entity.Property(e => e.FechaCanje)
                      .HasColumnType("date")
                      .IsRequired();

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.IdUsuario)
                      .HasConstraintName("fk_usuariorecompensa_usuario");

                entity.HasOne<Recompensa>()
                      .WithMany()
                      .HasForeignKey(e => e.IdRecompensa)
                      .HasConstraintName("fk_usuariorecompensa_recompensa");
            });

            // Tabla Notificacion
            modelBuilder.Entity<Notificacion>(entity =>
            {
                entity.ToTable("Notificacion");

                entity.HasKey(e => e.IdNotificacion)
                      .HasName("pk_notificacion");

                entity.Property(e => e.IdNotificacion)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Mensaje)
                      .HasMaxLength(255)
                      .IsRequired();

                entity.Property(e => e.Tipo)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.Property(e => e.Fecha)
                      .HasColumnType("datetime2")
                      .IsRequired();

                entity.Property(e => e.Leida)
                      .HasDefaultValue(false);

                entity.Property(e => e.IdUsuario)
                      .IsRequired();

                entity.HasOne<Usuario>()
                      .WithMany()
                      .HasForeignKey(e => e.IdUsuario)
                      .HasConstraintName("fk_notificacion_usuario");
            });

            // Tabla TarifaMaterial
            modelBuilder.Entity<TarifaMaterial>(entity =>
            {
                entity.ToTable("TarifaMaterial");

                entity.HasKey(e => e.IdTarifa)
                      .HasName("pk_tarifa_material");

                entity.Property(e => e.IdTarifa)
                      .ValueGeneratedOnAdd();

                entity.Property(e => e.Tipo)
                      .HasMaxLength(50)
                      .IsRequired();

                entity.HasIndex(e => e.Tipo)
                      .IsUnique();

                entity.Property(e => e.PuntosPorKg)
                      .IsRequired();

                entity.Property(e => e.Activo)
                      .HasDefaultValue(true);
            });
        }
    }
}