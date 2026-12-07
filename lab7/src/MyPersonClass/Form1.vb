Imports System.Windows.Forms
Imports System.Drawing
Public Class Form1
    Inherits Form
    Private ReadOnly TextBox1 As New TextBox()
    Private ReadOnly TextBox2 As New TextBox()
    Private ReadOnly DateTimePicker1 As New DateTimePicker()
    Private ReadOnly Button1 As New Button()
    Public Sub New()
        Text = "ТЦ — класс Person"
        ClientSize = New Size(650, 250)
        StartPosition = FormStartPosition.CenterScreen
        Font = New Font("Segoe UI", 11)
        Dim title As New Label With {.Text="Введите имя, фамилию и дату рождения сотрудника торгового центра.", .AutoSize=True, .Location=New Point(18,18)}
        TextBox1.SetBounds(18,55,470,28)
        TextBox1.PlaceholderText = "Имя"
        TextBox2.SetBounds(18,94,470,28)
        TextBox2.PlaceholderText = "Фамилия"
        DateTimePicker1.SetBounds(18,133,470,28)
        DateTimePicker1.MaxDate = Date.Today
        DateTimePicker1.Format = DateTimePickerFormat.Short
        Button1.SetBounds(18,180,470,40)
        Button1.Text = "Отобразить запись"
        Controls.AddRange(New Control() {title, TextBox1, TextBox2, DateTimePicker1, Button1})
        AddHandler Button1.Click, AddressOf Button1_Click
    End Sub
    Private Sub Button1_Click(sender As Object, e As EventArgs)
        If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MessageBox.Show("Введите имя и фамилию.", "Проверка данных")
            Return
        End If
        Dim Employee As New Person With {.FirstName=TextBox1.Text, .LastName=TextBox2.Text, .Birthday=DateTimePicker1.Value.Date}
        Dim DOB As Date = Employee.Birthday
        Dim years As Integer = Employee.Age(DOB)
        MessageBox.Show($"Имя: {Employee.FirstName}{Environment.NewLine}Фамилия: {Employee.LastName}{Environment.NewLine}Возраст: {years}", "Запись сотрудника")
    End Sub
End Class
