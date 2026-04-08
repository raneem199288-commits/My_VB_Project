<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Button1 = New Button()
        TextBox1 = New TextBox()
        TextBox2 = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Button2 = New Button()
        Label3 = New Label()
        checkbox = New CheckBox()
        Panel1 = New Panel()
        Panel2 = New Panel()
        Panel3 = New Panel()
        Panel1.SuspendLayout()
        Panel2.SuspendLayout()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.BackColor = SystemColors.AppWorkspace
        Button1.BackgroundImageLayout = ImageLayout.Stretch
        Button1.FlatAppearance.BorderSize = 0
        Button1.FlatStyle = FlatStyle.Popup
        Button1.ImageAlign = ContentAlignment.MiddleRight
        Button1.Location = New Point(561, 393)
        Button1.Name = "Button1"
        Button1.Size = New Size(121, 29)
        Button1.TabIndex = 0
        Button1.Text = "login"
        Button1.UseVisualStyleBackColor = False
        ' 
        ' TextBox1
        ' 
        TextBox1.BackColor = Color.DarkGray
        TextBox1.BorderStyle = BorderStyle.None
        TextBox1.Location = New Point(3, 4)
        TextBox1.Name = "TextBox1"
        TextBox1.PasswordChar = "*"c
        TextBox1.Size = New Size(219, 20)
        TextBox1.TabIndex = 1
        ' 
        ' TextBox2
        ' 
        TextBox2.BackColor = Color.DarkGray
        TextBox2.BorderStyle = BorderStyle.None
        TextBox2.Location = New Point(3, 3)
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(219, 20)
        TextBox2.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Location = New Point(486, 249)
        Label1.Name = "Label1"
        Label1.Size = New Size(51, 20)
        Label1.TabIndex = 3
        Label1.Text = "Email "
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Location = New Point(486, 305)
        Label2.Name = "Label2"
        Label2.Size = New Size(76, 20)
        Label2.TabIndex = 4
        Label2.Text = "Password"
        ' 
        ' Button2
        ' 
        Button2.BackColor = SystemColors.AppWorkspace
        Button2.FlatAppearance.BorderSize = 0
        Button2.FlatStyle = FlatStyle.Popup
        Button2.Location = New Point(679, 454)
        Button2.Name = "Button2"
        Button2.Size = New Size(106, 29)
        Button2.TabIndex = 5
        Button2.Text = "sign up"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Location = New Point(486, 458)
        Label3.Name = "Label3"
        Label3.Size = New Size(196, 20)
        Label3.TabIndex = 6
        Label3.Text = "Don't have an account yet?"
        ' 
        ' checkbox
        ' 
        checkbox.BackColor = Color.Transparent
        checkbox.Font = New Font("Segoe UI Light", 9F, FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        checkbox.Location = New Point(486, 361)
        checkbox.Name = "checkbox"
        checkbox.Size = New Size(132, 29)
        checkbox.TabIndex = 7
        checkbox.Text = "show password"
        checkbox.UseVisualStyleBackColor = False
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.DarkGray
        Panel1.Controls.Add(TextBox2)
        Panel1.Location = New Point(486, 272)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(250, 30)
        Panel1.TabIndex = 8
        ' 
        ' Panel2
        ' 
        Panel2.BackColor = Color.DarkGray
        Panel2.Controls.Add(Panel3)
        Panel2.Controls.Add(TextBox1)
        Panel2.Location = New Point(486, 328)
        Panel2.Name = "Panel2"
        Panel2.Size = New Size(250, 29)
        Panel2.TabIndex = 9
        ' 
        ' Panel3
        ' 
        Panel3.Location = New Point(50, 30)
        Panel3.Name = "Panel3"
        Panel3.Size = New Size(128, 29)
        Panel3.TabIndex = 10
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(9F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Pink_Salt_Trick_Recipe_for_Weight_Loss_42
        ClientSize = New Size(1201, 618)
        Controls.Add(Button1)
        Controls.Add(Button2)
        Controls.Add(Panel2)
        Controls.Add(Panel1)
        Controls.Add(checkbox)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Font = New Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Name = "Form1"
        Text = "form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        Panel2.ResumeLayout(False)
        Panel2.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents checkbox As CheckBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Panel3 As Panel

End Class
