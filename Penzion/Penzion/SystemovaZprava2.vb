Public Class SystemovaZprava2
    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Me.Close()

    End Sub

    Private Sub SystemovaZprava2_Load(sender As Object, e As EventArgs) Handles Me.Load

        Me.Timer1.Start()

    End Sub

    Private Sub SystemovaZprava2_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub
End Class