<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        txtDisplay = New TextBox()
        Button0 = New Button()
        Button1 = New Button()
        Button4 = New Button()
        Button7 = New Button()
        Button2 = New Button()
        Button5 = New Button()
        Button8 = New Button()
        Button3 = New Button()
        Button6 = New Button()
        Button9 = New Button()
        ButtonSub = New Button()
        ButtonAdd = New Button()
        ButtonDiv = New Button()
        ButtonMult = New Button()
        ButtonDot = New Button()
        btnEquals = New Button()
        SuspendLayout()
        ' 
        ' txtDisplay
        ' 
        txtDisplay.BackColor = Color.White
        txtDisplay.ForeColor = Color.Black
        txtDisplay.Location = New Point(255, 54)
        txtDisplay.Name = "txtDisplay"
        txtDisplay.Size = New Size(296, 31)
        txtDisplay.TabIndex = 3
        ' 
        ' Button0
        ' 
        Button0.Location = New Point(209, 378)
        Button0.Name = "Button0"
        Button0.Size = New Size(112, 60)
        Button0.TabIndex = 4
        Button0.Text = "0"
        Button0.UseVisualStyleBackColor = True
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(81, 302)
        Button1.Name = "Button1"
        Button1.Size = New Size(98, 57)
        Button1.TabIndex = 5
        Button1.Text = "1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(81, 230)
        Button4.Name = "Button4"
        Button4.Size = New Size(98, 57)
        Button4.TabIndex = 6
        Button4.Text = "4"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button7
        ' 
        Button7.Location = New Point(81, 159)
        Button7.Name = "Button7"
        Button7.Size = New Size(98, 54)
        Button7.TabIndex = 7
        Button7.Text = "7"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(209, 302)
        Button2.Name = "Button2"
        Button2.Size = New Size(112, 57)
        Button2.TabIndex = 8
        Button2.Text = "2"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(209, 230)
        Button5.Name = "Button5"
        Button5.Size = New Size(112, 57)
        Button5.TabIndex = 9
        Button5.Text = "5"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' Button8
        ' 
        Button8.Location = New Point(209, 159)
        Button8.Name = "Button8"
        Button8.Size = New Size(112, 54)
        Button8.TabIndex = 10
        Button8.Text = "8"
        Button8.UseVisualStyleBackColor = True
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(342, 302)
        Button3.Name = "Button3"
        Button3.Size = New Size(100, 57)
        Button3.TabIndex = 11
        Button3.Text = "3"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(342, 230)
        Button6.Name = "Button6"
        Button6.Size = New Size(100, 57)
        Button6.TabIndex = 12
        Button6.Text = "6"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' Button9
        ' 
        Button9.Location = New Point(342, 159)
        Button9.Name = "Button9"
        Button9.Size = New Size(100, 60)
        Button9.TabIndex = 13
        Button9.Text = "9"
        Button9.UseVisualStyleBackColor = True
        ' 
        ' ButtonSub
        ' 
        ButtonSub.Location = New Point(527, 233)
        ButtonSub.Name = "ButtonSub"
        ButtonSub.Size = New Size(120, 60)
        ButtonSub.TabIndex = 14
        ButtonSub.Text = "-"
        ButtonSub.UseVisualStyleBackColor = True
        ' 
        ' ButtonAdd
        ' 
        ButtonAdd.Location = New Point(527, 159)
        ButtonAdd.Name = "ButtonAdd"
        ButtonAdd.Size = New Size(120, 62)
        ButtonAdd.TabIndex = 15
        ButtonAdd.Text = "+"
        ButtonAdd.UseVisualStyleBackColor = True
        ' 
        ' ButtonDiv
        ' 
        ButtonDiv.Location = New Point(662, 233)
        ButtonDiv.Name = "ButtonDiv"
        ButtonDiv.Size = New Size(126, 57)
        ButtonDiv.TabIndex = 16
        ButtonDiv.Text = "/"
        ButtonDiv.UseVisualStyleBackColor = True
        ' 
        ' ButtonMult
        ' 
        ButtonMult.Location = New Point(662, 159)
        ButtonMult.Name = "ButtonMult"
        ButtonMult.Size = New Size(126, 62)
        ButtonMult.TabIndex = 17
        ButtonMult.Text = "*"
        ButtonMult.UseVisualStyleBackColor = True
        ' 
        ' ButtonDot
        ' 
        ButtonDot.Location = New Point(592, 302)
        ButtonDot.Name = "ButtonDot"
        ButtonDot.Size = New Size(139, 54)
        ButtonDot.TabIndex = 18
        ButtonDot.Text = "."
        ButtonDot.UseVisualStyleBackColor = True
        ' 
        ' btnEquals
        ' 
        btnEquals.Location = New Point(597, 372)
        btnEquals.Name = "btnEquals"
        btnEquals.Size = New Size(134, 50)
        btnEquals.TabIndex = 19
        btnEquals.Text = "="
        btnEquals.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.IndianRed
        ClientSize = New Size(800, 450)
        Controls.Add(btnEquals)
        Controls.Add(ButtonDot)
        Controls.Add(ButtonMult)
        Controls.Add(ButtonDiv)
        Controls.Add(ButtonAdd)
        Controls.Add(ButtonSub)
        Controls.Add(Button9)
        Controls.Add(Button6)
        Controls.Add(Button3)
        Controls.Add(Button8)
        Controls.Add(Button5)
        Controls.Add(Button2)
        Controls.Add(Button7)
        Controls.Add(Button4)
        Controls.Add(Button1)
        Controls.Add(Button0)
        Controls.Add(txtDisplay)
        ForeColor = Color.Black
        Name = "Form1"
        Text = "Arithmetic Calculator"
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtDisplay As TextBox
    Friend WithEvents Button0 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents ButtonSub As Button
    Friend WithEvents ButtonAdd As Button
    Friend WithEvents ButtonDiv As Button
    Friend WithEvents ButtonMult As Button
    Friend WithEvents ButtonDot As Button
    Friend WithEvents btnEquals As Button

End Class
