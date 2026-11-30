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
        grpDrink = New GroupBox()
        radCoffee = New RadioButton()
        radTea = New RadioButton()
        chkSugar = New CheckBox()
        cboSize = New ComboBox()
        trkTemperature = New TrackBar()
        lblOutput = New Label()
        lblDrink = New Label()
        lblSugar = New Label()
        lblSize = New Label()
        lblTemperature = New Label()
        Button1 = New Button()
        grpDrink.SuspendLayout()
        CType(trkTemperature, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' grpDrink
        ' 
        grpDrink.Controls.Add(radCoffee)
        grpDrink.Controls.Add(radTea)
        grpDrink.Location = New Point(84, 161)
        grpDrink.Name = "grpDrink"
        grpDrink.Size = New Size(300, 150)
        grpDrink.TabIndex = 0
        grpDrink.TabStop = False
        grpDrink.Text = "Drink"
        ' 
        ' radCoffee
        ' 
        radCoffee.AutoSize = True
        radCoffee.Location = New Point(60, 105)
        radCoffee.Name = "radCoffee"
        radCoffee.Size = New Size(89, 29)
        radCoffee.TabIndex = 1
        radCoffee.TabStop = True
        radCoffee.Text = "Coffee"
        radCoffee.UseVisualStyleBackColor = True
        ' 
        ' radTea
        ' 
        radTea.AutoSize = True
        radTea.Location = New Point(55, 57)
        radTea.Name = "radTea"
        radTea.Size = New Size(62, 29)
        radTea.TabIndex = 0
        radTea.TabStop = True
        radTea.Text = "Tea"
        radTea.UseVisualStyleBackColor = True
        ' 
        ' chkSugar
        ' 
        chkSugar.AutoSize = True
        chkSugar.Location = New Point(453, 205)
        chkSugar.Name = "chkSugar"
        chkSugar.Size = New Size(121, 29)
        chkSugar.TabIndex = 1
        chkSugar.Text = "Add sugar"
        chkSugar.UseVisualStyleBackColor = True
        ' 
        ' cboSize
        ' 
        cboSize.FormattingEnabled = True
        cboSize.Items.AddRange(New Object() {"Small", "Medium", "Large"})
        cboSize.Location = New Point(453, 274)
        cboSize.Name = "cboSize"
        cboSize.Size = New Size(182, 33)
        cboSize.TabIndex = 2
        ' 
        ' trkTemperature
        ' 
        trkTemperature.Location = New Point(453, 369)
        trkTemperature.Name = "trkTemperature"
        trkTemperature.Size = New Size(156, 69)
        trkTemperature.TabIndex = 3
        ' 
        ' lblOutput
        ' 
        lblOutput.Location = New Point(241, 9)
        lblOutput.Name = "lblOutput"
        lblOutput.Size = New Size(413, 111)
        lblOutput.TabIndex = 4
        lblOutput.Text = "Welcome to Musyoka's Cafe"
        ' 
        ' lblDrink
        ' 
        lblDrink.AutoSize = True
        lblDrink.Location = New Point(84, 133)
        lblDrink.Name = "lblDrink"
        lblDrink.Size = New Size(159, 25)
        lblDrink.TabIndex = 5
        lblDrink.Text = "Drink: not selected"
        ' 
        ' lblSugar
        ' 
        lblSugar.AutoSize = True
        lblSugar.Location = New Point(453, 161)
        lblSugar.Name = "lblSugar"
        lblSugar.Size = New Size(88, 25)
        lblSugar.TabIndex = 6
        lblSugar.Text = "Sugar: no"
        ' 
        ' lblSize
        ' 
        lblSize.AutoSize = True
        lblSize.Location = New Point(453, 246)
        lblSize.Name = "lblSize"
        lblSize.Size = New Size(148, 25)
        lblSize.TabIndex = 7
        lblSize.Text = "Size: not selected"
        ' 
        ' lblTemperature
        ' 
        lblTemperature.AutoSize = True
        lblTemperature.Location = New Point(453, 329)
        lblTemperature.Name = "lblTemperature"
        lblTemperature.Size = New Size(169, 25)
        lblTemperature.TabIndex = 8
        lblTemperature.Text = "Temperature level: 0"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(173, 340)
        Button1.Name = "Button1"
        Button1.Size = New Size(112, 34)
        Button1.TabIndex = 9
        Button1.Text = "Place order"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button1)
        Controls.Add(lblTemperature)
        Controls.Add(lblSize)
        Controls.Add(lblSugar)
        Controls.Add(lblDrink)
        Controls.Add(lblOutput)
        Controls.Add(trkTemperature)
        Controls.Add(cboSize)
        Controls.Add(chkSugar)
        Controls.Add(grpDrink)
        Name = "Form1"
        Text = "Form1"
        grpDrink.ResumeLayout(False)
        grpDrink.PerformLayout()
        CType(trkTemperature, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents grpDrink As GroupBox
    Friend WithEvents radCoffee As RadioButton
    Friend WithEvents radTea As RadioButton
    Friend WithEvents chkSugar As CheckBox
    Friend WithEvents cboSize As ComboBox
    Friend WithEvents trkTemperature As TrackBar
    Friend WithEvents lblOutput As Label
    Friend WithEvents lblDrink As Label
    Friend WithEvents lblSugar As Label
    Friend WithEvents lblSize As Label
    Friend WithEvents lblTemperature As Label
    Friend WithEvents Button1 As Button

End Class
