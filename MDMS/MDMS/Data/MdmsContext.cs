using System;
using System.Collections.Generic;
using MDMS.Models;
using Microsoft.EntityFrameworkCore;

namespace MDMS.Data;

public partial class MdmsContext : DbContext
{
    public MdmsContext()
    {
    }

    public MdmsContext(DbContextOptions<MdmsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Billing> Billings { get; set; }

    public virtual DbSet<Consumer> Consumers { get; set; }

    public virtual DbSet<ConsumerMeterDatum> ConsumerMeterData { get; set; }

    public virtual DbSet<Dtr> Dtrs { get; set; }

    public virtual DbSet<Feeder> Feeders { get; set; }

    public virtual DbSet<OrgUnit> OrgUnits { get; set; }

    public virtual DbSet<Request> Requests { get; set; }

    public virtual DbSet<SmartMeter> SmartMeters { get; set; }

    public virtual DbSet<Substation> Substations { get; set; }

    public virtual DbSet<Tariff> Tariffs { get; set; }

    public virtual DbSet<TariffList> TariffLists { get; set; }

    public virtual DbSet<TariffSlab> TariffSlabs { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Wallet> Wallets { get; set; }

    public virtual DbSet<Zone> Zones { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=OSWALD\\SQLEXPRESS;Initial Catalog=mdms2;Integrated Security=True;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Billing>(entity =>
        {
            entity.HasKey(e => e.BillNo).HasName("PK__Billing__11F28419938C9D7E");

            entity.ToTable("Billing");

            entity.Property(e => e.BaseRate).HasColumnType("money");
            entity.Property(e => e.BillingMonth)
                .HasMaxLength(7)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.MeterSerialNo).HasMaxLength(50);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Pending");
            entity.Property(e => e.TariffRate).HasColumnType("money");
            entity.Property(e => e.TotalBill).HasColumnType("money");
            entity.Property(e => e.TypeOfMeter).HasMaxLength(100);

            entity.HasOne(d => d.Consumer).WithMany(p => p.Billings)
                .HasForeignKey(d => d.ConsumerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Billing__Consume__339FAB6E");

            entity.HasOne(d => d.MeterSerialNoNavigation).WithMany(p => p.Billings)
                .HasForeignKey(d => d.MeterSerialNo)
                .HasConstraintName("FK__Billing__MeterSe__32AB8735");
        });

        modelBuilder.Entity<Consumer>(entity =>
        {
            entity.HasKey(e => e.ConsumerId).HasName("PK__Consumer__63BBE9BA2EC6673C");

            entity.HasIndex(e => e.UserId, "UQ__Consumer__1788CCAD03F28977").IsUnique();

            entity.HasIndex(e => e.Phone, "UQ__Consumer__5C7E359EB32CAB58").IsUnique();

            entity.HasIndex(e => e.Email, "UQ__Consumer__A9D105343C5F2FA5").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.CreatedBy)
                .HasMaxLength(100)
                .HasDefaultValue("system");
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Phone).HasMaxLength(30);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Active");
            entity.Property(e => e.UpdatedBy)
                .HasMaxLength(100)
                .HasDefaultValue("Admin");
            entity.Property(e => e.UserId)
                .HasMaxLength(128)
                .HasColumnName("UserID");

            entity.HasOne(d => d.User).WithOne(p => p.Consumer)
                .HasForeignKey<Consumer>(d => d.UserId)
                .HasConstraintName("FK__Consumers__UserI__4F7CD00D");
        });

        modelBuilder.Entity<ConsumerMeterDatum>(entity =>
        {
            entity.HasKey(e => e.SerialNo).HasName("PK__Consumer__5E5A535F5CE9AD01");

            entity.Property(e => e.SerialNo).ValueGeneratedNever();
            entity.Property(e => e.MeterSerialNo).HasMaxLength(50);

            entity.HasOne(d => d.Consumer).WithMany(p => p.ConsumerMeterData)
                .HasForeignKey(d => d.ConsumerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ConsumerM__Consu__2A164134");

            entity.HasOne(d => d.MeterSerialNoNavigation).WithMany(p => p.ConsumerMeterData)
                .HasForeignKey(d => d.MeterSerialNo)
                .HasConstraintName("FK__ConsumerM__Meter__29221CFB");
        });

        modelBuilder.Entity<Dtr>(entity =>
        {
            entity.HasKey(e => e.Dtr1).HasName("PK__DTR__C0366980B942E138");

            entity.ToTable("DTR");

            entity.Property(e => e.Dtr1)
                .HasMaxLength(50)
                .HasColumnName("DTR");
            entity.Property(e => e.Feeder).HasMaxLength(50);

            entity.HasOne(d => d.FeederNavigation).WithMany(p => p.Dtrs)
                .HasForeignKey(d => d.Feeder)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__DTR__Feeder__6E01572D");
        });

        modelBuilder.Entity<Feeder>(entity =>
        {
            entity.HasKey(e => e.Feeder1).HasName("PK__Feeder__15863BF0DD2DBBFF");

            entity.ToTable("Feeder");

            entity.Property(e => e.Feeder1)
                .HasMaxLength(50)
                .HasColumnName("Feeder");
            entity.Property(e => e.Substation).HasMaxLength(50);

            entity.HasOne(d => d.SubstationNavigation).WithMany(p => p.Feeders)
                .HasForeignKey(d => d.Substation)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Feeder__Substati__6B24EA82");
        });

        modelBuilder.Entity<OrgUnit>(entity =>
        {
            entity.HasKey(e => e.OrgUnitId).HasName("PK__OrgUnit__4A793BEED7B4BA58");

            entity.ToTable("OrgUnit");

            entity.HasIndex(e => e.MeterSerialNo, "UQ__OrgUnit__5C498B0E73732DA9").IsUnique();

            entity.Property(e => e.Dtr)
                .HasMaxLength(50)
                .HasColumnName("DTR");
            entity.Property(e => e.Feeder).HasMaxLength(50);
            entity.Property(e => e.MeterSerialNo).HasMaxLength(50);
            entity.Property(e => e.Substation).HasMaxLength(50);
            entity.Property(e => e.Zone).HasMaxLength(50);

            entity.HasOne(d => d.MeterSerialNoNavigation).WithOne(p => p.OrgUnit)
                .HasForeignKey<OrgUnit>(d => d.MeterSerialNo)
                .HasConstraintName("FK__OrgUnit__MeterSe__14270015");
        });

        modelBuilder.Entity<Request>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__Request__33A8517A24A0E4AD");

            entity.ToTable("Request");

            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.UserId)
                .HasMaxLength(128)
                .HasColumnName("UserID");
            entity.Property(e => e.Zone).HasMaxLength(50);

            entity.HasOne(d => d.Consumer).WithMany(p => p.Requests)
                .HasForeignKey(d => d.ConsumerId)
                .HasConstraintName("FK__Request__Consume__58D1301D");

            entity.HasOne(d => d.User).WithMany(p => p.Requests)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Request__UserID__59C55456");

            entity.HasOne(d => d.ZoneNavigation).WithMany(p => p.Requests)
                .HasForeignKey(d => d.Zone)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Request__Zone__5AB9788F");
        });

        modelBuilder.Entity<SmartMeter>(entity =>
        {
            entity.HasKey(e => e.MeterSerialNo).HasName("PK__SmartMet__5C498B0F12F34EBD");

            entity.HasIndex(e => e.IpAddress, "UQ__SmartMet__30C707A35768E986").IsUnique();

            entity.HasIndex(e => e.Iccid, "UQ__SmartMet__8A69BC4C386B9298").IsUnique();

            entity.HasIndex(e => e.Imsi, "UQ__SmartMet__8DF3A70E469E58F4").IsUnique();

            entity.Property(e => e.MeterSerialNo).HasMaxLength(50);
            entity.Property(e => e.Category).HasMaxLength(50);
            entity.Property(e => e.Dtr)
                .HasMaxLength(50)
                .HasColumnName("DTR");
            entity.Property(e => e.Firmware).HasMaxLength(50);
            entity.Property(e => e.Iccid)
                .HasMaxLength(30)
                .HasColumnName("ICCID");
            entity.Property(e => e.Imsi)
                .HasMaxLength(30)
                .HasColumnName("IMSI");
            entity.Property(e => e.IpAddress).HasMaxLength(45);
            entity.Property(e => e.Manufacturer).HasMaxLength(100);
            entity.Property(e => e.Status)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Consumer).WithMany(p => p.SmartMeters)
                .HasForeignKey(d => d.ConsumerId)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__SmartMete__Consu__10566F31");

            entity.HasOne(d => d.DtrNavigation).WithMany(p => p.SmartMeters)
                .HasForeignKey(d => d.Dtr)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__SmartMeters__DTR__0C85DE4D");

            entity.HasOne(d => d.Tariff).WithMany(p => p.SmartMeters)
                .HasForeignKey(d => d.TariffId)
                .HasConstraintName("FK__SmartMete__Tarif__0D7A0286");
        });

        modelBuilder.Entity<Substation>(entity =>
        {
            entity.HasKey(e => e.Substation1).HasName("PK__Substati__D2633F460B28D7B8");

            entity.ToTable("Substation");

            entity.Property(e => e.Substation1)
                .HasMaxLength(50)
                .HasColumnName("Substation");
            entity.Property(e => e.Zone).HasMaxLength(50);

            entity.HasOne(d => d.ZoneNavigation).WithMany(p => p.Substations)
                .HasForeignKey(d => d.Zone)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__Substation__Zone__68487DD7");
        });

        modelBuilder.Entity<Tariff>(entity =>
        {
            entity.HasKey(e => e.TariffId).HasName("PK__Tariff__EBAF9DB30CED4478");

            entity.ToTable("Tariff");

            entity.HasIndex(e => e.Name, "UK_Tariff_Name").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<TariffList>(entity =>
        {
            entity.HasKey(e => e.TariffListId).HasName("PK__TariffLi__951050CB866577A8");

            entity.ToTable("TariffList");

            entity.Property(e => e.BaseRate).HasColumnType("decimal(18, 4)");
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.TaxRate).HasColumnType("decimal(18, 4)");

            entity.HasOne(d => d.TariffTypeNavigation).WithMany(p => p.TariffLists)
                .HasForeignKey(d => d.TariffType)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK__TariffLis__Tarif__59063A47");
        });

        modelBuilder.Entity<TariffSlab>(entity =>
        {
            entity.HasKey(e => e.TariffSlabId).HasName("PK__TariffSl__64EAAA2231261A98");

            entity.ToTable("TariffSlab");

            entity.HasIndex(e => new { e.TariffId, e.FromKwh, e.ToKwh }, "UQ_TariffSlab_Ranges").IsUnique();

            entity.Property(e => e.FromKwh).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.RatePerKwh).HasColumnType("decimal(18, 6)");
            entity.Property(e => e.ToKwh).HasColumnType("decimal(18, 6)");

            entity.HasOne(d => d.Tariff).WithMany(p => p.TariffSlabs)
                .HasForeignKey(d => d.TariffId)
                .HasConstraintName("FK__TariffSla__Tarif__619B8048");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C9DE42A69");

            entity.Property(e => e.UserId).HasMaxLength(128);
            entity.Property(e => e.Password).HasMaxLength(255);
            entity.Property(e => e.Role).HasMaxLength(20);
            entity.Property(e => e.UserName).HasMaxLength(128);
        });

        modelBuilder.Entity<Wallet>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__wallet__3213E83FE16FC5AC");

            entity.ToTable("wallet");

            entity.HasIndex(e => e.UserId, "UQ__wallet__1788CCADFD77E185").IsUnique();

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.UserId)
                .HasMaxLength(128)
                .HasColumnName("UserID");
            entity.Property(e => e.Wallet1)
                .HasColumnType("money")
                .HasColumnName("wallet");

            entity.HasOne(d => d.User).WithOne(p => p.Wallet)
                .HasForeignKey<Wallet>(d => d.UserId)
                .HasConstraintName("FK__wallet__UserID__65370702");
        });

        modelBuilder.Entity<Zone>(entity =>
        {
            entity.HasKey(e => e.Zone1).HasName("PK__Zone__DE9E648A0F3116D9");

            entity.ToTable("Zone");

            entity.Property(e => e.Zone1)
                .HasMaxLength(50)
                .HasColumnName("Zone");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
