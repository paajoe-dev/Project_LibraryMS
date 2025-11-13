Public Class SignUp
    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim SOFTCOPY_ As New Login()
        Login.Show()
        Me.Hide()
    End Sub
End Class