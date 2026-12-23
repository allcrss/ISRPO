Option Strict On
Imports System.Windows.Forms

Public Partial Class Form1
    Public Sub New()
        InitializeComponent()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim firstName As String = TextBox1.Text.Trim()
        Dim lastName As String = TextBox2.Text.Trim()
        Dim birthday As Date = DateTimePicker1.Value.Date

        If firstName = "" Then
            MessageBox.Show("Введите имя сотрудника.", "Проверка данных")
            TextBox1.Focus()
            Return
        End If

        If lastName = "" Then
            MessageBox.Show("Введите фамилию сотрудника.", "Проверка данных")
            TextBox2.Focus()
            Return
        End If

        Dim Employee As New Person()
        Employee.FirstName = firstName
        Employee.LastName = lastName

        Dim employeeAge As Integer = Employee.Age(birthday)

        MessageBox.Show("Имя: " & Employee.FirstName & Environment.NewLine &
                        "Фамилия: " & Employee.LastName & Environment.NewLine &
                        "Возраст: " & employeeAge.ToString() & " лет",
                        "Запись сотрудника")
    End Sub
End Class
