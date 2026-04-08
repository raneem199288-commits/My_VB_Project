Imports Microsoft.VisualBasic.Devices

Public Class Form2



    Private Sub Panel1_Click(sender As Object, e As EventArgs) Handles Panel1.Click, Label1.Click, Label2.Click
        Dim frm As New saleForm3
        frm.Show
        Hide
    End Sub


    Private Sub Panel2_Click(sender As Object, e As EventArgs) Handles Panel2.Click
        Dim frm As New clientForm3
        frm.Show
        Hide
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click

    End Sub


End Class