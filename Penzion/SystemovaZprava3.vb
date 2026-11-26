Public Class SystemovaZprava3
    Private Sub SystemovaZprava3_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.Timer2.Start()
    End Sub

    Private Sub Timer2_Tick(sender As Object, e As EventArgs) Handles Timer2.Tick
        Me.Close()
    End Sub

    Private Sub SystemovaZprava3_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub
End Class