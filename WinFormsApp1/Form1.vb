Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Button

Public Class Form1



    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Form2.Show()
        Me.Hide()

    End Sub

    Private Sub txtPassword_CheckedChanged(sender As Object, e As EventArgs) Handles checkbox.CheckedChanged
        If checkbox.Checked Then
            TextBox1.PasswordChar = ""
        Else
            TextBox1.PasswordChar = "*"c
        End If
    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        signupForm2.Show()
        Me.Hide()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        Dim p As New Drawing2D.GraphicsPath()
        Dim r As New Rectangle(0, 0, Panel1.Width, Panel1.Height)
        Dim d As Integer = 20 ' درجة الانحناء، كل ما زاد الرقم زاد الشكل البيضاوي
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.X + r.Width - d, r.Y, d, d, 270, 90)
        p.AddArc(r.X + r.Width - d, r.Y + r.Height - d, d, d, 0, 90)
        p.AddArc(r.X, r.Y + r.Height - d, d, d, 90, 90)
        Panel1.Region = New Region(p)
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint
        Dim p As New Drawing2D.GraphicsPath()
        Dim r As New Rectangle(0, 0, Panel2.Width, Panel2.Height)
        Dim d As Integer = 20 ' درجة الانحناء، كل ما زاد الرقم زاد الشكل البيضاوي
        p.AddArc(r.X, r.Y, d, d, 180, 90)
        p.AddArc(r.X + r.Width - d, r.Y, d, d, 270, 90)
        p.AddArc(r.X + r.Width - d, r.Y + r.Height - d, d, d, 0, 90)
        p.AddArc(r.X, r.Y + r.Height - d, d, d, 90, 90)
        Panel2.Region = New Region(p)
    End Sub




End Class
