Option Strict On

Public Class Person
    Private Name1 As String
    Private Name2 As String

    Public Property FirstName As String
        Get
            Return Name1
        End Get
        Set(value As String)
            Name1 = value
        End Set
    End Property

    Public Property LastName As String
        Get
            Return Name2
        End Get
        Set(value As String)
            Name2 = value
        End Set
    End Property

    Public Function Age(Birthday As Date) As Integer
        Dim result As Integer = Date.Today.Year - Birthday.Year

        If Birthday.Date > Date.Today.AddYears(-result) Then
            result -= 1
        End If

        Return result
    End Function
End Class
