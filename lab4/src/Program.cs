using System.Windows.Forms;
using System.Drawing;
namespace TwoForms;
static class Program
{
    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        var first = new Form { Text="ТЦ — аренда", ClientSize=new Size(350,150), StartPosition=FormStartPosition.CenterScreen };
        var label = new Label { Text="Информационная система торгового центра", AutoSize=true, Left=20, Top=20 };
        var next = new Button { Text="Далее", Left=20, Top=60, Width=130 };
        next.Click += (s,e) => {
            using var second = new Form { Text="Свободные торговые площади", ClientSize=new Size(350,150), StartPosition=FormStartPosition.CenterParent };
            var back = new Button { Text="Назад", Left=20, Top=60, Width=130 };
            back.Click += (a,b) => second.Close();
            second.Controls.Add(new Label { Text="B-205 • 35 м² • 2400 руб./день", AutoSize=true, Left=20, Top=20 });
            second.Controls.Add(back);
            second.ShowDialog(first);
        };
        first.Controls.Add(label); first.Controls.Add(next);
        Application.Run(first);
    }
}
