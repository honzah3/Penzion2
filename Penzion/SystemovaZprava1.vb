Public Class SystemovaZprava1

    Private Sub SystemovaZprava1_Load(sender As Object, e As EventArgs) Handles Me.Load

        Me.Timer1.Start()

    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick

        Me.Close()

    End Sub

    Private Sub SystemovaZprava1_Activated(sender As Object, e As EventArgs) Handles Me.Activated

        Cursor = Cursors.Default

    End Sub

End Class