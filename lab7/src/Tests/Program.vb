Module Program
    Sub Main()
        Dim today As New Date(2026, 12, 7)
        Dim dates As Date() = {New Date(2000,12,7), New Date(2000,12,8), New Date(2000,12,6), today, New Date(2004,2,29)}
        Dim expected As Integer() = {26,25,26,0,22}
        For i As Integer = 0 To dates.Length-1
            Dim age As Integer = Person.AgeOn(dates(i), today)
            Console.WriteLine($"{dates(i):yyyy-MM-dd}: {age}")
            If age <> expected(i) Then Throw New Exception("Test failed")
        Next
        Try
            Person.AgeOn(today.AddDays(1),today)
            Throw New Exception("Future date was accepted")
        Catch ex As ArgumentException
            Console.WriteLine("Future date: rejected")
        End Try
        Console.WriteLine("All 6 checks passed")
    End Sub
End Module
