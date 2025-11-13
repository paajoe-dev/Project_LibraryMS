Public Class Login
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        MsgBox("WELCOME TO MY ONLINE LIBRARY")
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim Form2 As New SOFTCOPY_()
        SOFTCOPY_.Show()
        Me.Hide()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim SignUp As New SignUp()
        SignUp.Show()
        Me.Hide()
    End Sub
End Class
