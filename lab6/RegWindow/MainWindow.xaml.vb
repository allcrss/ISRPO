Imports System.Linq
Imports System.Windows

Namespace RegWindow
    Partial Public Class MainWindow
        Inherits Window

        Public Sub New()
            InitializeComponent()
            LoadQuestions()
        End Sub

        Private Sub LoadQuestions()
            Using context As New Lepehina_EmploymentBuroEntities1()
                QuestionBox.ItemsSource = context.СекретныйВопрос.ToList()
                QuestionBox.DisplayMemberPath = "СекретныйВопрос1"
                QuestionBox.SelectedValuePath = "КодСекретногоВопроса"
            End Using
        End Sub

        Private Sub RegisterButton_Click(sender As Object, e As RoutedEventArgs) Handles RegisterButton.Click
            If String.IsNullOrWhiteSpace(LastNameBox.Text) OrElse
               String.IsNullOrWhiteSpace(FirstNameBox.Text) OrElse
               String.IsNullOrWhiteSpace(EmailBox.Text) OrElse
               String.IsNullOrWhiteSpace(PasswordBox.Password) OrElse
               String.IsNullOrWhiteSpace(CodeWordBox.Text) OrElse
               String.IsNullOrWhiteSpace(AnswerBox.Text) OrElse
               QuestionBox.SelectedValue Is Nothing Then
                MessageBox.Show("Заполните все поля!")
                Return
            End If

            If PasswordBox.Password <> RepeatPasswordBox.Password Then
                MessageBox.Show("Пароли не совпадают!")
                Return
            End If

            If AgreementBox.IsChecked <> True Then
                MessageBox.Show("Необходимо принять условия!")
                Return
            End If

            Try
                Using context As New Lepehina_EmploymentBuroEntities1()
                    Dim emailToCheck As String = EmailBox.Text
                    If context.Пользователь.Any(Function(p) p.ЭлектроннаяПочта = emailToCheck) Then
                        MessageBox.Show("Пользователь с такой почтой уже существует!")
                        Return
                    End If

                    Dim user As New Пользователь With {
                        .Фамилия = LastNameBox.Text,
                        .Имя = FirstNameBox.Text,
                        .ЭлектроннаяПочта = EmailBox.Text,
                        .Пароль = PasswordBox.Password,
                        .КодовоеСлово = CodeWordBox.Text,
                        .ОтветНаСекретныйВопрос = AnswerBox.Text,
                        .КодСекретногоВопроса = Convert.ToInt32(QuestionBox.SelectedValue)
                    }

                    context.Пользователь.Add(user)
                    context.SaveChanges()
                    MessageBox.Show("Регистрация успешно завершена!")
                End Using
            Catch ex As Exception
                MessageBox.Show("Ошибка: " & ex.Message)
            End Try
        End Sub

    End Class
End Namespace