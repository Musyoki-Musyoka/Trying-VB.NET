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
        components = New ComponentModel.Container()
        Button1 = New Button()
        Label1 = New Label()
        TextBox1 = New TextBox()
        Button2 = New Button()
        TextBox2 = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        Button3 = New Button()
        Button4 = New Button()
        Button5 = New Button()
        lblCount = New Label()
        lstHistory = New ListBox()
        Button6 = New Button()
        lblInputStatus = New Label()
        Timer1 = New Timer(components)
        lblTicks = New Label()
        Button7 = New Button()
        Button8 = New Button()
        Button9 = New Button()
        Button10 = New Button()
        SuspendLayout()
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(273, 30)
        Button1.Name = "Button1"
        Button1.Size = New Size(207, 34)
        Button1.TabIndex = 0
        Button1.Text = "Button1"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Location = New Point(311, 88)
        Label1.Name = "Label1"
        Label1.Size = New Size(142, 25)
        Label1.TabIndex = 1
        Label1.Text = "Enter your name"
        ' 
        ' TextBox1
        ' 
        TextBox1.Location = New Point(131, 165)
        TextBox1.Multiline = True
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(207, 46)
        TextBox1.TabIndex = 2
        ' 
        ' Button2
        ' 
        Button2.Location = New Point(208, 312)
        Button2.Name = "Button2"
        Button2.Size = New Size(112, 34)
        Button2.TabIndex = 3
        Button2.Text = "Multiply"
        Button2.UseVisualStyleBackColor = True
        ' 
        ' TextBox2
        ' 
        TextBox2.Location = New Point(406, 165)
        TextBox2.Multiline = True
        TextBox2.Name = "TextBox2"
        TextBox2.Size = New Size(203, 46)
        TextBox2.TabIndex = 4
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Location = New Point(183, 126)
        Label2.Name = "Label2"
        Label2.Size = New Size(112, 25)
        Label2.TabIndex = 5
        Label2.Text = "First number"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Location = New Point(433, 126)
        Label3.Name = "Label3"
        Label3.Size = New Size(138, 25)
        Label3.TabIndex = 6
        Label3.Text = "Second number"
        ' 
        ' Button3
        ' 
        Button3.Location = New Point(66, 230)
        Button3.Name = "Button3"
        Button3.Size = New Size(112, 34)
        Button3.TabIndex = 7
        Button3.Text = "Add"
        Button3.UseVisualStyleBackColor = True
        ' 
        ' Button4
        ' 
        Button4.Location = New Point(208, 230)
        Button4.Name = "Button4"
        Button4.Size = New Size(112, 34)
        Button4.TabIndex = 8
        Button4.Text = "Subtract"
        Button4.UseVisualStyleBackColor = True
        ' 
        ' Button5
        ' 
        Button5.Location = New Point(66, 312)
        Button5.Name = "Button5"
        Button5.Size = New Size(112, 34)
        Button5.TabIndex = 9
        Button5.Text = "Divide"
        Button5.UseVisualStyleBackColor = True
        ' 
        ' lblCount
        ' 
        lblCount.AutoSize = True
        lblCount.Location = New Point(131, 375)
        lblCount.Name = "lblCount"
        lblCount.Size = New Size(186, 25)
        lblCount.TabIndex = 10
        lblCount.Text = "Successful divisions: 0"
        ' 
        ' lstHistory
        ' 
        lstHistory.FormattingEnabled = True
        lstHistory.Location = New Point(406, 230)
        lstHistory.Name = "lstHistory"
        lstHistory.Size = New Size(180, 79)
        lstHistory.TabIndex = 11
        ' 
        ' Button6
        ' 
        Button6.Location = New Point(592, 239)
        Button6.Name = "Button6"
        Button6.Size = New Size(112, 64)
        Button6.TabIndex = 12
        Button6.Text = "Show History"
        Button6.UseVisualStyleBackColor = True
        ' 
        ' lblInputStatus
        ' 
        lblInputStatus.AutoSize = True
        lblInputStatus.Location = New Point(462, 321)
        lblInputStatus.Name = "lblInputStatus"
        lblInputStatus.Size = New Size(164, 25)
        lblInputStatus.TabIndex = 13
        lblInputStatus.Text = "First input is empty"
        ' 
        ' Timer1
        ' 
        Timer1.Interval = 1000
        ' 
        ' lblTicks
        ' 
        lblTicks.AutoSize = True
        lblTicks.Location = New Point(109, 9)
        lblTicks.Name = "lblTicks"
        lblTicks.Size = New Size(69, 25)
        lblTicks.TabIndex = 14
        lblTicks.Text = "Ticks: 0"
        ' 
        ' Button7
        ' 
        Button7.Location = New Point(34, 37)
        Button7.Name = "Button7"
        Button7.Size = New Size(91, 38)
        Button7.TabIndex = 15
        Button7.Text = "Start timer"
        Button7.UseVisualStyleBackColor = True
        ' 
        ' Button8
        ' 
        Button8.Location = New Point(131, 37)
        Button8.Name = "Button8"
        Button8.Size = New Size(95, 38)
        Button8.TabIndex = 16
        Button8.Text = "Stop timer"
        Button8.UseVisualStyleBackColor = True
        ' 
        ' Button9
        ' 
        Button9.Location = New Point(66, 88)
        Button9.Name = "Button9"
        Button9.Size = New Size(112, 34)
        Button9.TabIndex = 17
        Button9.Text = "Reset"
        Button9.UseVisualStyleBackColor = True
        ' 
        ' Button10
        ' 
        Button10.Location = New Point(497, 370)
        Button10.Name = "Button10"
        Button10.Size = New Size(112, 34)
        Button10.TabIndex = 18
        Button10.Text = "Show latest"
        Button10.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button10)
        Controls.Add(Button9)
        Controls.Add(Button8)
        Controls.Add(Button7)
        Controls.Add(lblTicks)
        Controls.Add(lblInputStatus)
        Controls.Add(Button6)
        Controls.Add(lstHistory)
        Controls.Add(lblCount)
        Controls.Add(Button5)
        Controls.Add(Button4)
        Controls.Add(Button3)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(TextBox2)
        Controls.Add(Button2)
        Controls.Add(TextBox1)
        Controls.Add(Label1)
        Controls.Add(Button1)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents TextBox2 As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents lblCount As Label
    Friend WithEvents lstHistory As ListBox
    Friend WithEvents Button6 As Button
    Friend WithEvents lblInputStatus As Label
    Friend WithEvents Timer1 As Timer
    Friend WithEvents lblTicks As Label
    Friend WithEvents Button7 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button10 As Button

End Class
