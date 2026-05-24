using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Tut7.Api.Data;

#nullable disable

namespace Tut7.Api.Migrations;

[DbContext(typeof(AppDbContext))]
public partial class AppDbContextModelSnapshot : ModelSnapshot
{
    protected override void BuildModel(ModelBuilder modelBuilder)
    {
        modelBuilder
            .HasAnnotation("ProductVersion", "8.0.8")
            .HasAnnotation("Relational:MaxIdentifierLength", 128);

        SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

        modelBuilder.Entity("Tut7.Api.Entities.Component", b =>
        {
            b.Property<string>("Code")
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnType("char(10)");

            b.Property<int>("ComponentManufacturerId")
                .HasColumnType("int");

            b.Property<int>("ComponentTypeId")
                .HasColumnType("int");

            b.Property<string>("Description")
                .HasColumnType("nvarchar(max)");

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnType("nvarchar(300)");

            b.HasKey("Code");

            b.HasIndex("ComponentManufacturerId");
            b.HasIndex("ComponentTypeId");

            b.ToTable("Components");

            b.HasData(
                new { Code = "CPU0000001", ComponentManufacturerId = 1, ComponentTypeId = 1, Description = "8-core gaming processor", Name = "Ryzen 7 7800X3D" },
                new { Code = "GPU0000001", ComponentManufacturerId = 2, ComponentTypeId = 2, Description = "High-end gaming graphics card", Name = "RTX 4080 Super" },
                new { Code = "RAM0000001", ComponentManufacturerId = 3, ComponentTypeId = 3, Description = "DDR5 RAM module 16GB", Name = "Corsair Vengeance DDR5 16GB" });
        });

        modelBuilder.Entity("Tut7.Api.Entities.ComponentManufacturer", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<string>("Abbreviation")
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnType("nvarchar(30)");

            b.Property<DateOnly>("FoundationDate")
                .HasColumnType("date");

            b.Property<string>("FullName")
                .IsRequired()
                .HasMaxLength(300)
                .HasColumnType("nvarchar(300)");

            b.HasKey("Id");

            b.ToTable("ComponentManufacturers");

            b.HasData(
                new { Id = 1, Abbreviation = "AMD", FoundationDate = new DateOnly(1969, 5, 1), FullName = "Advanced Micro Devices" },
                new { Id = 2, Abbreviation = "NV", FoundationDate = new DateOnly(1993, 4, 5), FullName = "NVIDIA Corporation" },
                new { Id = 3, Abbreviation = "COR", FoundationDate = new DateOnly(1994, 1, 1), FullName = "Corsair Gaming Inc." });
        });

        modelBuilder.Entity("Tut7.Api.Entities.ComponentType", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<string>("Abbreviation")
                .IsRequired()
                .HasMaxLength(30)
                .HasColumnType("nvarchar(30)");

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(150)
                .HasColumnType("nvarchar(150)");

            b.HasKey("Id");

            b.ToTable("ComponentTypes");

            b.HasData(
                new { Id = 1, Abbreviation = "CPU", Name = "Processor" },
                new { Id = 2, Abbreviation = "GPU", Name = "Graphics Card" },
                new { Id = 3, Abbreviation = "RAM", Name = "Memory" });
        });

        modelBuilder.Entity("Tut7.Api.Entities.Pc", b =>
        {
            b.Property<int>("Id")
                .ValueGeneratedOnAdd()
                .HasColumnType("int");

            SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

            b.Property<DateTime>("CreatedAt")
                .HasColumnType("datetime");

            b.Property<string>("Name")
                .IsRequired()
                .HasMaxLength(50)
                .HasColumnType("nvarchar(50)");

            b.Property<int>("Stock")
                .HasColumnType("int");

            b.Property<int>("Warranty")
                .HasColumnType("int");

            b.Property<double>("Weight")
                .HasColumnType("float(5)");

            b.HasKey("Id");

            b.ToTable("PCs");

            b.HasData(
                new { Id = 1, CreatedAt = new DateTime(2026, 5, 8, 9, 0, 0), Name = "Gaming Beast X", Stock = 5, Warranty = 36, Weight = 12.5 },
                new { Id = 2, CreatedAt = new DateTime(2026, 4, 15, 13, 30, 0), Name = "Office Mini Pro", Stock = 12, Warranty = 24, Weight = 4.2 },
                new { Id = 3, CreatedAt = new DateTime(2026, 3, 21, 10, 15, 0), Name = "Creator Station S", Stock = 3, Warranty = 36, Weight = 9.8 });
        });

        modelBuilder.Entity("Tut7.Api.Entities.PcComponent", b =>
        {
            b.Property<int>("PcId")
                .HasColumnType("int");

            b.Property<string>("ComponentCode")
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnType("char(10)");

            b.Property<int>("Amount")
                .HasColumnType("int");

            b.HasKey("PcId", "ComponentCode");

            b.HasIndex("ComponentCode");

            b.ToTable("PCComponents");

            b.HasData(
                new { PcId = 1, ComponentCode = "CPU0000001", Amount = 1 },
                new { PcId = 1, ComponentCode = "GPU0000001", Amount = 1 },
                new { PcId = 1, ComponentCode = "RAM0000001", Amount = 2 },
                new { PcId = 2, ComponentCode = "CPU0000001", Amount = 1 },
                new { PcId = 2, ComponentCode = "RAM0000001", Amount = 1 },
                new { PcId = 3, ComponentCode = "CPU0000001", Amount = 1 },
                new { PcId = 3, ComponentCode = "GPU0000001", Amount = 1 },
                new { PcId = 3, ComponentCode = "RAM0000001", Amount = 4 });
        });

        modelBuilder.Entity("Tut7.Api.Entities.Component", b =>
        {
            b.HasOne("Tut7.Api.Entities.ComponentManufacturer", "Manufacturer")
                .WithMany("Components")
                .HasForeignKey("ComponentManufacturerId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("Tut7.Api.Entities.ComponentType", "Type")
                .WithMany("Components")
                .HasForeignKey("ComponentTypeId")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.Navigation("Manufacturer");
            b.Navigation("Type");
        });

        modelBuilder.Entity("Tut7.Api.Entities.PcComponent", b =>
        {
            b.HasOne("Tut7.Api.Entities.Component", "Component")
                .WithMany("PcComponents")
                .HasForeignKey("ComponentCode")
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            b.HasOne("Tut7.Api.Entities.Pc", "Pc")
                .WithMany("PcComponents")
                .HasForeignKey("PcId")
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            b.Navigation("Component");
            b.Navigation("Pc");
        });

        modelBuilder.Entity("Tut7.Api.Entities.Component", b =>
        {
            b.Navigation("PcComponents");
        });

        modelBuilder.Entity("Tut7.Api.Entities.ComponentManufacturer", b =>
        {
            b.Navigation("Components");
        });

        modelBuilder.Entity("Tut7.Api.Entities.ComponentType", b =>
        {
            b.Navigation("Components");
        });

        modelBuilder.Entity("Tut7.Api.Entities.Pc", b =>
        {
            b.Navigation("PcComponents");
        });
    }
}
