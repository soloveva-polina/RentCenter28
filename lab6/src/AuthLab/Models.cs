using Microsoft.EntityFrameworkCore;
namespace AuthLab;
public class SecretQuestion
{
    public int Id { get; set; }
    public string Text { get; set; } = "";
}
public class User
{
    public int Id { get; set; }
    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string CodeWordHash { get; set; } = "";
    public string AnswerHash { get; set; } = "";
    public int QuestionId { get; set; }
    public string Role { get; set; } = "User";
    public SecretQuestion? Question { get; set; }
}
public class AuthContext : DbContext
{
    public DbSet<ShopSpace> Spaces => Set<ShopSpace>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Lease> Leases => Set<Lease>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<User> Users => Set<User>();
    public DbSet<SecretQuestion> Questions => Set<SecretQuestion>();
    protected override void OnConfiguring(DbContextOptionsBuilder b) => b.UseSqlServer(
        Environment.GetEnvironmentVariable("LAB6_CONNECTION") ??
        @"Server=(localdb)\MSSQLLocalDB;Database=RentCenter28;Integrated Security=true;TrustServerCertificate=true;");
    protected override void OnModelCreating(ModelBuilder b)
    {
        var q = b.Entity<SecretQuestion>();
        q.ToTable("СекретныйВопрос");
        q.Property(x=>x.Id).HasColumnName("КодСекретногоВопроса");
        q.Property(x=>x.Text).HasColumnName("СекретныйВопрос").HasMaxLength(100);
        var u = b.Entity<User>();
        u.ToTable("Пользователь");
        u.Property(x=>x.Id).HasColumnName("КодПользователя");
        u.Property(x=>x.LastName).HasColumnName("Фамилия").HasMaxLength(50);
        u.Property(x=>x.FirstName).HasColumnName("Имя").HasMaxLength(50);
        u.Property(x=>x.Email).HasColumnName("ЭлектроннаяПочта").HasMaxLength(100);
        u.Property(x=>x.PasswordHash).HasColumnName("Пароль").HasMaxLength(200);
        u.Property(x=>x.CodeWordHash).HasColumnName("КодовоеСлово").HasMaxLength(200);
        u.Property(x=>x.AnswerHash).HasColumnName("ОтветНаСекретныйВопрос").HasMaxLength(200);
        u.Property(x=>x.QuestionId).HasColumnName("КодСекретногоВопроса");
        u.Property(x=>x.Role).HasMaxLength(20);
        b.Entity<ShopSpace>().ToTable("ТорговаяТочка");
        b.Entity<Client>().ToTable("Клиент");
        b.Entity<Lease>().ToTable("Договор");
        b.Entity<Payment>().ToTable("Платеж");
        b.Entity<ShopSpace>().Property(x=>x.Area).HasPrecision(10,2);
        b.Entity<ShopSpace>().Property(x=>x.DailyRate).HasPrecision(12,2);
        b.Entity<Payment>().Property(x=>x.Amount).HasPrecision(12,2);
        b.Entity<Lease>().HasOne(x=>x.Space).WithMany().HasForeignKey(x=>x.SpaceId);
        b.Entity<Lease>().HasOne(x=>x.Client).WithMany().HasForeignKey(x=>x.ClientId);
        b.Entity<Payment>().HasOne(x=>x.Lease).WithMany().HasForeignKey(x=>x.LeaseId);
        u.HasIndex(x=>x.Email).IsUnique();
        u.HasOne(x=>x.Question).WithMany().HasForeignKey(x=>x.QuestionId);
    }
}

public class ShopSpace {
    public int Id {get;set;}
    public string Number {get;set;} = "";
    public int Floor {get;set;}
    public decimal Area {get;set;}
    public bool AirConditioner {get;set;}
    public decimal DailyRate {get;set;}
}
public class Client {
    public int Id {get;set;}
    public string Name {get;set;} = "";
    public string Address {get;set;} = "";
    public string Phone {get;set;} = "";
    public string Details {get;set;} = "";
    public string Contact {get;set;} = "";
}
public class Lease {
    public int Id {get;set;}
    public int SpaceId {get;set;}
    public ShopSpace? Space {get;set;}
    public int ClientId {get;set;}
    public Client? Client {get;set;}
    public DateTime StartDate {get;set;}
    public DateTime EndDate {get;set;}
}
public class Payment {
    public int Id {get;set;}
    public int LeaseId {get;set;}
    public Lease? Lease {get;set;}
    public DateTime Month {get;set;}
    public DateTime PaidAt {get;set;}
    public decimal Amount {get;set;}
}
