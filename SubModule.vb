Module SubModule

    Friend count As Integer = 0

    Friend Sub IncrementCount(ByVal Id As String)

        For i As Integer = 1 To 5
            count += 1
            Console.WriteLine($"Id: {Id}, Count: {count}")
            Threading.Thread.Sleep(1000)
        Next

    End Sub

End Module
