Public Class MainProc

    Private Shared _semaphore As New System.Threading.SemaphoreSlim(1, 1)

    Friend Async Sub RunMainProc(ByVal Id As String)

        Await LogTimeMethodAsync()

        ' SemaphoreSlimでスレッドセーフにSubProcを呼び出す
        Await _semaphore.WaitAsync()
        Try
            Dim subProc As New SubProc()
            subProc.RunSubProc(Id)
        Finally
            _semaphore.Release()
        End Try

        '' SemaphoreSlimを使用せずにSubProcを呼び出す（スレッドセーフではない）
        'Dim subProc2 As New SubProc()
        'subProc2.RunSubProc(Id)

    End Sub

    Private Async Function LogTimeMethodAsync() As Task(Of Integer)

        Await Task.Delay(1000)
        Return 0

    End Function


End Class
