using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace ApiClient.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Brigade> Brigades { get; set; }

    public virtual DbSet<Equipment> Equipments { get; set; }

    public virtual DbSet<EquipmentStatusHistory> EquipmentStatusHistories { get; set; }

    public virtual DbSet<MaintenanceSchedule> MaintenanceSchedules { get; set; }

    public virtual DbSet<MaintenanceType> MaintenanceTypes { get; set; }

    public virtual DbSet<Material> Materials { get; set; }

    public virtual DbSet<MaterialWriteoff> MaterialWriteoffs { get; set; }

    public virtual DbSet<OrderStatusLog> OrderStatusLogs { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<StandartTime> StandartTimes { get; set; }

    public virtual DbSet<TransactionLog> TransactionLogs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<WorkBrigade> WorkBrigades { get; set; }

    public virtual DbSet<WorkOrder> WorkOrders { get; set; }

    public virtual DbSet<Workshop> Workshops { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=chempionship_db;user=root;password=0305ramazan", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.5.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Brigade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("brigades");

            entity.HasIndex(e => e.Code, "brigades_code_unique").IsUnique();

            entity.HasIndex(e => e.Title, "brigades_title_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.IsMobile).HasColumnName("is_mobile");
            entity.Property(e => e.Specialization)
                .HasMaxLength(100)
                .HasColumnName("specialization");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Equipment>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("equipments");

            entity.HasIndex(e => e.InventoryNumber, "equipments_unique").IsUnique();

            entity.HasIndex(e => e.CreatedBy, "equipments_users_FK");

            entity.HasIndex(e => e.UpdateBy, "equipments_users_FK_1");

            entity.HasIndex(e => e.IdWork, "equipments_workshops_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CommissionDate).HasColumnName("commission_date");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.CreatedDate)
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.DecommissionDate).HasColumnName("decommission_date");
            entity.Property(e => e.IdWork).HasColumnName("id_work");
            entity.Property(e => e.InventoryNumber)
                .HasMaxLength(100)
                .HasColumnName("inventory_number");
            entity.Property(e => e.IsDelete).HasColumnName("is_delete");
            entity.Property(e => e.Manufacturer)
                .HasMaxLength(100)
                .HasColumnName("manufacturer");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");
            entity.Property(e => e.OperationStartDate).HasColumnName("operation_start_date");
            entity.Property(e => e.PassportUrl)
                .HasMaxLength(500)
                .HasColumnName("passport_url");
            entity.Property(e => e.SerialNumber)
                .HasMaxLength(100)
                .HasColumnName("serial_number");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'в работе'")
                .HasColumnType("enum('в работе','в простое','в ремонте','выведено из эксплуатации')")
                .HasColumnName("status");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
            entity.Property(e => e.UpdateBy).HasColumnName("update_by");
            entity.Property(e => e.UpdateDate)
                .ValueGeneratedOnAddOrUpdate()
                .HasColumnType("datetime")
                .HasColumnName("update_date");
            entity.Property(e => e.WarrantyPeriod).HasColumnName("warranty_period");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.EquipmentCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .HasConstraintName("equipments_users_FK");

            entity.HasOne(d => d.IdWorkNavigation).WithMany(p => p.Equipment)
                .HasForeignKey(d => d.IdWork)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("equipments_workshops_FK");

            entity.HasOne(d => d.UpdateByNavigation).WithMany(p => p.EquipmentUpdateByNavigations)
                .HasForeignKey(d => d.UpdateBy)
                .HasConstraintName("equipments_users_FK_1");
        });

        modelBuilder.Entity<EquipmentStatusHistory>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("equipment_status_histories");

            entity.HasIndex(e => e.IdEquipment, "equipment_status_histories_equipments_FK");

            entity.HasIndex(e => e.IdUser, "equipment_status_histories_users_FK");

            entity.HasIndex(e => e.IdOrder, "equipment_status_histories_work_orders_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdEquipment).HasColumnName("id_equipment");
            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.NewStatus)
                .HasColumnType("enum('в работе','в простое','в ремонте','выведено из эксплуатации')")
                .HasColumnName("new_status");
            entity.Property(e => e.OldStatus)
                .HasColumnType("enum('в работе','в простое','в ремонте','выведено из эксплуатации')")
                .HasColumnName("old_status");
            entity.Property(e => e.Reason)
                .HasColumnType("text")
                .HasColumnName("reason");
            entity.Property(e => e.UpdateDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("update_date");

            entity.HasOne(d => d.IdEquipmentNavigation).WithMany(p => p.EquipmentStatusHistories)
                .HasForeignKey(d => d.IdEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("equipment_status_histories_equipments_FK");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.EquipmentStatusHistories)
                .HasForeignKey(d => d.IdOrder)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("equipment_status_histories_work_orders_FK");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.EquipmentStatusHistories)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("equipment_status_histories_users_FK");
        });

        modelBuilder.Entity<MaintenanceSchedule>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("maintenance_schedules");

            entity.HasIndex(e => e.IdBrigade, "maintenance_schedules_brigades_FK");

            entity.HasIndex(e => e.IdEquipment, "maintenance_schedules_equipments_FK");

            entity.HasIndex(e => e.IdMaintenance, "maintenance_schedules_maintenance_types_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdBrigade).HasColumnName("id_brigade");
            entity.Property(e => e.IdEquipment).HasColumnName("id_equipment");
            entity.Property(e => e.IdMaintenance).HasColumnName("id_maintenance");
            entity.Property(e => e.IsDelete).HasColumnName("is_delete");
            entity.Property(e => e.PlannedDate).HasColumnName("planned_date");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'запланировано'")
                .HasColumnType("enum('запланировано','назначено','выполняется','выполнено','отменено','просрочено')")
                .HasColumnName("status");

            entity.HasOne(d => d.IdBrigadeNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.IdBrigade)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("maintenance_schedules_brigades_FK");

            entity.HasOne(d => d.IdEquipmentNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.IdEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("maintenance_schedules_equipments_FK");

            entity.HasOne(d => d.IdMaintenanceNavigation).WithMany(p => p.MaintenanceSchedules)
                .HasForeignKey(d => d.IdMaintenance)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("maintenance_schedules_maintenance_types_FK");
        });

        modelBuilder.Entity<MaintenanceType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("maintenance_types");

            entity.HasIndex(e => e.Code, "maintenance_types_code_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(100)
                .HasColumnName("code");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.IntervalType)
                .HasColumnType("enum('дни','моточасы')")
                .HasColumnName("interval_type");
            entity.Property(e => e.IntervalValue).HasColumnName("interval_value");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.NeedStop)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("need_stop");
            entity.Property(e => e.PlannedTime).HasColumnName("planned_time");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
        });

        modelBuilder.Entity<Material>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("materials");

            entity.HasIndex(e => e.Article, "materials_article_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Article)
                .HasMaxLength(100)
                .HasColumnName("article");
            entity.Property(e => e.MinQuantity)
                .HasPrecision(12, 3)
                .HasColumnName("min_quantity");
            entity.Property(e => e.Price)
                .HasPrecision(12, 2)
                .HasColumnName("price");
            entity.Property(e => e.StockQuantity)
                .HasPrecision(12, 3)
                .HasColumnName("stock_quantity");
            entity.Property(e => e.StorageLocation)
                .HasMaxLength(100)
                .HasColumnName("storage_location");
            entity.Property(e => e.Supplier)
                .HasMaxLength(200)
                .HasColumnName("supplier");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasColumnName("unit");
        });

        modelBuilder.Entity<MaterialWriteoff>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("material_writeoffs");

            entity.HasIndex(e => e.IdMaterial, "material_writeoffs_materials_FK");

            entity.HasIndex(e => e.IdUser, "material_writeoffs_users_FK");

            entity.HasIndex(e => e.IdOrder, "material_writeoffs_work_orders_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdMaterial).HasColumnName("id_material");
            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.Price)
                .HasPrecision(12, 2)
                .HasColumnName("price");
            entity.Property(e => e.Quantity)
                .HasPrecision(12, 3)
                .HasColumnName("quantity");
            entity.Property(e => e.WriteoffDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("writeoff_date");

            entity.HasOne(d => d.IdMaterialNavigation).WithMany(p => p.MaterialWriteoffs)
                .HasForeignKey(d => d.IdMaterial)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("material_writeoffs_materials_FK");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.MaterialWriteoffs)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("material_writeoffs_work_orders_FK");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.MaterialWriteoffs)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("material_writeoffs_users_FK");
        });

        modelBuilder.Entity<OrderStatusLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("order_status_logs");

            entity.HasIndex(e => e.IdUser, "order_status_logs_users_FK");

            entity.HasIndex(e => e.IdOrder, "order_status_logs_work_orders_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ChangedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("changed_date");
            entity.Property(e => e.Comment)
                .HasColumnType("text")
                .HasColumnName("comment");
            entity.Property(e => e.IdOrder).HasColumnName("id_order");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.NewStatus)
                .HasColumnType("enum('создана','назначена','в работе','ожидает материалов','выполнена','закрыта','отменена')")
                .HasColumnName("new_status");
            entity.Property(e => e.OldStatus)
                .HasColumnType("enum('создана','назначена','в работе','ожидает материалов','выполнена','закрыта','отменена')")
                .HasColumnName("old_status");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.OrderStatusLogs)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("order_status_logs_work_orders_FK");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.OrderStatusLogs)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("order_status_logs_users_FK");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("roles");

            entity.HasIndex(e => e.Title, "roles_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
        });

        modelBuilder.Entity<StandartTime>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("standart_times");

            entity.HasIndex(e => e.IdMaintenance, "standart_times_maintenance_types_FK");

            entity.HasIndex(e => new { e.Model, e.IdMaintenance }, "standart_times_model_maint_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdMaintenance).HasColumnName("id_maintenance");
            entity.Property(e => e.MaxHour).HasColumnName("max_hour");
            entity.Property(e => e.MinHour).HasColumnName("min_hour");
            entity.Property(e => e.Model)
                .HasMaxLength(100)
                .HasColumnName("model");

            entity.HasOne(d => d.IdMaintenanceNavigation).WithMany(p => p.StandartTimes)
                .HasForeignKey(d => d.IdMaintenance)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("standart_times_maintenance_types_FK");
        });

        modelBuilder.Entity<TransactionLog>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("transaction_logs");

            entity.HasIndex(e => new { e.EntityType, e.IdEntity }, "idx_transaction_entity");

            entity.HasIndex(e => e.IdUser, "transaction_logs_users_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.ActionType)
                .HasColumnType("enum('создание','обновление','удаление','изменение статуса')")
                .HasColumnName("action_type");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.EntityType)
                .HasColumnType("enum('заявка','оборудование','график_то','вид_то','материал','бригада','пользователь','цех')")
                .HasColumnName("entity_type");
            entity.Property(e => e.IdEntity).HasColumnName("id_entity");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.NewValue)
                .HasColumnType("text")
                .HasColumnName("new_value");
            entity.Property(e => e.OldValue)
                .HasColumnType("text")
                .HasColumnName("old_value");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.TransactionLogs)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("transaction_logs_users_FK");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("users");

            entity.HasIndex(e => e.IdBrigade, "users_brigades_FK");

            entity.HasIndex(e => e.Email, "users_email_unique").IsUnique();

            entity.HasIndex(e => e.Phone, "users_phone_unique").IsUnique();

            entity.HasIndex(e => e.IdRole, "users_roles_FK");

            entity.HasIndex(e => e.IdWork, "users_workshops_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.IdBrigade).HasColumnName("id_brigade");
            entity.Property(e => e.IdRole).HasColumnName("id_role");
            entity.Property(e => e.IdWork).HasColumnName("id_work");
            entity.Property(e => e.IsActive)
                .IsRequired()
                .HasDefaultValueSql("'1'")
                .HasColumnName("is_active");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Patronymic)
                .HasMaxLength(100)
                .HasColumnName("patronymic");
            entity.Property(e => e.Phone)
                .HasMaxLength(100)
                .HasColumnName("phone");
            entity.Property(e => e.Post)
                .HasMaxLength(100)
                .HasColumnName("post");
            entity.Property(e => e.RegisterDate)
                .HasColumnType("datetime")
                .HasColumnName("register_date");
            entity.Property(e => e.Surname)
                .HasMaxLength(100)
                .HasColumnName("surname");

            entity.HasOne(d => d.IdBrigadeNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdBrigade)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_brigades_FK");

            entity.HasOne(d => d.IdRoleNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdRole)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("users_roles_FK");

            entity.HasOne(d => d.IdWorkNavigation).WithMany(p => p.Users)
                .HasForeignKey(d => d.IdWork)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("users_workshops_FK");
        });

        modelBuilder.Entity<WorkBrigade>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("work_brigades");

            entity.HasIndex(e => e.IdBrigade, "work_brigades_brigades_FK");

            entity.HasIndex(e => new { e.IdWork, e.IdBrigade }, "work_brigades_unique").IsUnique();

            entity.HasIndex(e => e.IdWork, "work_brigades_workshops_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IdBrigade).HasColumnName("id_brigade");
            entity.Property(e => e.IdWork).HasColumnName("id_work");

            entity.HasOne(d => d.IdBrigadeNavigation).WithMany(p => p.WorkBrigades)
                .HasForeignKey(d => d.IdBrigade)
                .HasConstraintName("work_brigades_brigades_FK");

            entity.HasOne(d => d.IdWorkNavigation).WithMany(p => p.WorkBrigades)
                .HasForeignKey(d => d.IdWork)
                .HasConstraintName("work_brigades_workshops_FK");
        });

        modelBuilder.Entity<WorkOrder>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("work_orders");

            entity.HasIndex(e => e.IdBrigade, "work_orders_brigades_FK");

            entity.HasIndex(e => e.IdEquipment, "work_orders_equipments_FK");

            entity.HasIndex(e => e.IdSchedules, "work_orders_maintenance_schedules_FK");

            entity.HasIndex(e => e.IdMaintenance, "work_orders_maintenance_types_FK");

            entity.HasIndex(e => e.OrderNumber, "work_orders_unique").IsUnique();

            entity.HasIndex(e => e.IdUser, "work_orders_users_FK");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("datetime")
                .HasColumnName("created_date");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Downtime)
                .HasPrecision(8, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("downtime");
            entity.Property(e => e.FactEndDate)
                .HasColumnType("datetime")
                .HasColumnName("fact_end_date");
            entity.Property(e => e.FactStartDate)
                .HasColumnType("datetime")
                .HasColumnName("fact_start_date");
            entity.Property(e => e.IdBrigade).HasColumnName("id_brigade");
            entity.Property(e => e.IdEquipment).HasColumnName("id_equipment");
            entity.Property(e => e.IdMaintenance).HasColumnName("id_maintenance");
            entity.Property(e => e.IdSchedules).HasColumnName("id_schedules");
            entity.Property(e => e.IdUser).HasColumnName("id_user");
            entity.Property(e => e.OrderNumber)
                .HasMaxLength(100)
                .HasColumnName("order_number");
            entity.Property(e => e.PlannedEndDate)
                .HasColumnType("datetime")
                .HasColumnName("planned_end_date");
            entity.Property(e => e.PlannedStartDate)
                .HasColumnType("datetime")
                .HasColumnName("planned_start_date");
            entity.Property(e => e.Priority)
                .HasDefaultValueSql("'средний'")
                .HasColumnType("enum('низкий','средний','высокий','критический')")
                .HasColumnName("priority");
            entity.Property(e => e.Reason)
                .HasColumnType("text")
                .HasColumnName("reason");
            entity.Property(e => e.Report)
                .HasColumnType("text")
                .HasColumnName("report");
            entity.Property(e => e.Status)
                .HasDefaultValueSql("'создана'")
                .HasColumnType("enum('создана','назначена','в работе','ожидает материалов','выполнена','закрыта','отменена')")
                .HasColumnName("status");
            entity.Property(e => e.Type)
                .HasColumnType("enum('плановая','аварийная','текущая')")
                .HasColumnName("type");

            entity.HasOne(d => d.IdBrigadeNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.IdBrigade)
                .HasConstraintName("work_orders_brigades_FK");

            entity.HasOne(d => d.IdEquipmentNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.IdEquipment)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("work_orders_equipments_FK");

            entity.HasOne(d => d.IdMaintenanceNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.IdMaintenance)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("work_orders_maintenance_types_FK");

            entity.HasOne(d => d.IdSchedulesNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.IdSchedules)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("work_orders_maintenance_schedules_FK");

            entity.HasOne(d => d.IdUserNavigation).WithMany(p => p.WorkOrders)
                .HasForeignKey(d => d.IdUser)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("work_orders_users_FK");
        });

        modelBuilder.Entity<Workshop>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("workshops");

            entity.HasIndex(e => e.Title, "workshops_unique").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Description)
                .HasColumnType("text")
                .HasColumnName("description");
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .HasColumnName("title");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
