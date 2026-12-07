Public Class Person
    Private Name1 As String = ""
    Private Name2 As String = ""
    Public Property FirstName As String
        Get
            Return Name1
        End Get
        Set(value As String)
            Name1 = value.Trim()
        End Set
    End Property
    Public Property LastName As String
        Get
            Return Name2
        End Get
        Set(value As String)
            Name2 = value.Trim()
        End Set
    End Property
    Public Property Birthday As Date
    Public Function Age(birthday As Date) As Integer
        Return AgeOn(birthday, Date.Today)
    End Function
    Public Shared Function AgeOn(birthday As Date, today As Date) As Integer
        birthday = birthday.Date
        today = today.Date
        If birthday > today Then Throw New ArgumentException("Future birthday")
        Dim years As Integer = today.Year - birthday.Year
        If birthday.AddYears(years) > today Then years -= 1
        Return years
    End Function
End Class
