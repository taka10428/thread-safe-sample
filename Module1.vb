Module Module1

    Sub Main()

        Dim main1 As New MainProc()
        main1.RunMainProc("Thread-1")

        Threading.Thread.Sleep(500)

        Dim main2 As New MainProc()
        main2.RunMainProc("Thread-2")

        Console.ReadKey()

    End Sub

End Module
