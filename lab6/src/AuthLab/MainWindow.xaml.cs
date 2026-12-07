using System.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System.Net.Mail;
using System.Windows;
namespace AuthLab;
public partial class MainWindow : Window
{
    private string? signedRole;
    public MainWindow()
    {
        InitializeComponent();
        try
        {
            using var db = new AuthContext();
            db.Database.EnsureCreated();
            if (!db.Questions.Any())
            {
                db.Questions.AddRange(new SecretQuestion { Text="Название любимого города?" },
                    new SecretQuestion { Text="Любимый цвет?" });
                db.SaveChanges();
            }
            SeedData.Initialize(db);
            QuestionBox.ItemsSource = db.Questions.OrderBy(q=>q.Id).ToList();
            QuestionBox.SelectedIndex = 0;
            StatusText.Text = "База данных подключена.";
        }
        catch (Exception ex) { Debug.WriteLine(ex); StatusText.Text = "Ошибка базы: " + ex.Message; }
    }
    private void Register_Click(object sender, RoutedEventArgs e)
    {
        string email = EmailBox.Text.Trim().ToLowerInvariant();
        string firstName = FirstNameBox.Text.Trim();
        string lastName = LastNameBox.Text.Trim();
        if (firstName.Length == 0 || lastName.Length == 0 || !MailAddress.TryCreate(email, out var address) ||
            address.Address != email || PasswordInput.Password.Length < 8 || PasswordInput.Password != RepeatInput.Password ||
            string.IsNullOrWhiteSpace(CodeBox.Password) || string.IsNullOrWhiteSpace(AnswerBox.Password) ||
            QuestionBox.SelectedItem is not SecretQuestion question || AgreeBox.IsChecked != true)
        { StatusText.Text = "Проверьте заполнение полей, пароль и согласие."; return; }
        try
        {
            using var db = new AuthContext();
            if (db.Users.Any(u=>u.Email == email)) { StatusText.Text="Логин уже занят."; return; }
            var user = new User { FirstName=firstName, LastName=lastName, Email=email,
                PasswordHash=PasswordTools.Hash(PasswordInput.Password), CodeWordHash=PasswordTools.Hash(CodeBox.Password),
                AnswerHash=PasswordTools.Hash(AnswerBox.Password), QuestionId=question.Id };
            Debug.WriteLine($"Registration: {firstName}, question={question.Id}");
            db.Users.Add(user); // breakpoint: email, firstName, user.QuestionId
            int saved = db.SaveChanges();
            Debug.Assert(saved == 1);
            Trace.WriteLine($"Registration saved: {saved}");
            StatusText.Text = "Пользователь добавлен. Код: " + user.Id;
        }
        catch (Exception ex) { Debug.WriteLine(ex); StatusText.Text = "Ошибка сохранения: " + ex.Message; }
    }
    private void Login_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            using var db = new AuthContext();
            string email = EmailBox.Text.Trim().ToLowerInvariant();
            var user = db.Users.SingleOrDefault(u=>u.Email==email);
            signedRole = null;
            if (user != null && PasswordTools.Verify(PasswordInput.Password,user.PasswordHash)) {
                signedRole = user.Role;
                StatusText.Text = "Вход выполнен: " + user.FirstName + " (" + user.Role + ")";
                Show_Click(sender, e);
            } else StatusText.Text = "Неверный логин или пароль.";
        }
        catch (Exception ex) { Debug.WriteLine(ex); StatusText.Text = "Ошибка входа: " + ex.Message; }
    }
    private void Show_Click(object sender, RoutedEventArgs e)
    {
        if (signedRole == null) { StatusText.Text="Сначала войдите."; return; }
        try {
            using var db = new AuthContext();
            var tabs = new System.Windows.Controls.TabControl();
            void Add(string name, System.Collections.IEnumerable rows) {
                var grid = new System.Windows.Controls.DataGrid { ItemsSource=rows, IsReadOnly=true, AutoGenerateColumns=true };
                tabs.Items.Add(new System.Windows.Controls.TabItem { Header=name, Content=grid });
            }
            var today = DateTime.Today;
            Add("Свободные площади", db.Spaces.Where(s=>!db.Leases.Any(l=>l.SpaceId==s.Id && l.StartDate<=today && l.EndDate>=today)).ToList());
            if (signedRole == "Admin") {
                Add("Все площади", db.Spaces.ToList());
                Add("Клиенты", db.Clients.ToList());
                Add("Договоры", db.Leases.Select(l=>new {l.Id, Клиент=l.Client!.Name, Точка=l.Space!.Number, l.StartDate,l.EndDate}).ToList());
                Add("Платежи", db.Payments.Select(p=>new {p.Id,p.LeaseId,p.Month,p.PaidAt,p.Amount}).ToList());
                Add("Финансы", db.Database.SqlQueryRaw<FinanceRow>("SELECT LeaseId, ClientName, SpaceNumber, DailyRate, TotalPaid FROM dbo.v_RentalFinance").ToList());
                Add("Пользователи", db.Users.Select(u=>new {u.Id,u.LastName,u.FirstName,u.Email,u.Role}).ToList());
                Add("Секретные вопросы", db.Questions.ToList());
            }
            new Window {Title="Торговый центр — " + signedRole, Width=1000,Height=500,Content=tabs,Owner=this}.ShowDialog();
        } catch(Exception ex) { Debug.WriteLine(ex); StatusText.Text=ex.Message; }
    }
}
