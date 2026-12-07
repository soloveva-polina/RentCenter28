using Microsoft.EntityFrameworkCore;
namespace AuthLab;
public class FinanceRow {
    public int LeaseId {get;set;}
    public string ClientName {get;set;} = "";
    public string SpaceNumber {get;set;} = "";
    public decimal DailyRate {get;set;}
    public decimal TotalPaid {get;set;}
}
public static class SeedData {
    public const string ViewSql = @"CREATE OR ALTER VIEW dbo.v_RentalFinance AS
SELECT l.Id AS LeaseId, c.Name AS ClientName, s.Number AS SpaceNumber, s.DailyRate,
CAST(COALESCE(SUM(p.Amount),0) AS decimal(18,2)) AS TotalPaid
FROM dbo.Договор l JOIN dbo.Клиент c ON c.Id=l.ClientId
JOIN dbo.ТорговаяТочка s ON s.Id=l.SpaceId
LEFT JOIN dbo.Платеж p ON p.LeaseId=l.Id
GROUP BY l.Id,c.Name,s.Number,s.DailyRate";
    public static void Initialize(AuthContext db) {
        if (!db.Users.Any(u=>u.Role=="Admin")) {
            db.Users.Add(new User {FirstName="Администратор",LastName="Учебный",Email="admin@example.test",Role="Admin",QuestionId=db.Questions.First().Id,
            PasswordHash=PasswordTools.Hash("DemoAdmin28!"),CodeWordHash=PasswordTools.Hash("demo"),AnswerHash=PasswordTools.Hash("demo")});
        }
        if (!db.Spaces.Any()) {
            var s1=new ShopSpace {Number="A-101",Floor=1,Area=24,AirConditioner=true,DailyRate=1800};
            var s2=new ShopSpace {Number="B-205",Floor=2,Area=35,AirConditioner=false,DailyRate=2400};
            var s3=new ShopSpace {Number="A-103",Floor=1,Area=18,AirConditioner=true,DailyRate=1200};
            var c=new Client {Name="ООО Пример",Address="Санкт-Петербург",Phone="0000000000",Details="Учебные реквизиты",Contact="Иванов И.И."};
            var start=new DateTime(DateTime.Today.Year,DateTime.Today.Month,1);
            var lease=new Lease {Space=s1,Client=c,StartDate=start,EndDate=start.AddMonths(3).AddDays(-1)};
            var second=new Lease {Space=s3,Client=c,StartDate=start,EndDate=start.AddMonths(3).AddDays(-1)};
            db.Spaces.AddRange(s1,s2,s3); db.Clients.Add(c); db.Leases.AddRange(lease,second);
            db.Payments.Add(new Payment {Lease=lease,Month=start,PaidAt=start,Amount=54000});
            db.Payments.Add(new Payment {Lease=second,Month=start,PaidAt=start,Amount=36000});
        }
        db.SaveChanges();
        db.Database.ExecuteSqlRaw(ViewSql);
    }
}
