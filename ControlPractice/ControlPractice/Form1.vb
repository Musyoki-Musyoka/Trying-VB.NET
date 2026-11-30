Public Class Form1
    Private Sub radTea_CheckedChanged(sender As Object, e As EventArgs) Handles radTea.CheckedChanged
        If radTea.Checked Then
            lblDrink.Text = "Tea selected"
        End If
        UpdateWelcome()
    End Sub

    Private Sub radCoffee_CheckedChanged(sender As Object, e As EventArgs) Handles radCoffee.CheckedChanged
        If radCoffee.Checked Then
            lblDrink.Text = "Coffee selected"
        End If
        UpdateWelcome()
    End Sub

    Private Sub chkSugar_CheckedChanged(sender As Object, e As EventArgs) Handles chkSugar.CheckedChanged
        If chkSugar.Checked Then
            lblSugar.Text = "Sugar added"
        Else
            lblSugar.Text = "No sugar"
        End If
        UpdateWelcome()
    End Sub

    Private Sub cboSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSize.SelectedIndexChanged
        If cboSize.SelectedItem IsNot Nothing Then
            lblSize.Text = "Size: " & cboSize.SelectedItem.ToString()
        End If
        UpdateWelcome()
    End Sub

    Private Sub trkTemperature_ValueChanged(sender As Object, e As EventArgs) Handles trkTemperature.ValueChanged
        lblTemperature.Text = "Temperature level: " & trkTemperature.Value.ToString()
        UpdateWelcome()
    End Sub

    Private Sub UpdateWelcome()
        If (radTea.Checked OrElse radCoffee.Checked) AndAlso cboSize.SelectedItem IsNot Nothing Then

            Dim drink As String

            If radCoffee.Checked Then
                drink = "coffee"
            Else
                drink = "tea"
            End If

            lblOutput.Text = "Please wait in the lounge while your " & drink & " is being prepared." & vbCrLf & "Thank you for choosing Musyoka's Cafe!"
        Else
            lblOutput.Text = "Welcome to Musyoka's Cafe"
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If Not (radTea.Checked OrElse radCoffee.Checked) Then
            MessageBox.Show("Please choose a drink.")
        ElseIf cboSize.SelectedItem Is Nothing Then
            MessageBox.Show("Please choose a size.")
        Else

            Dim drink_selected As String

            If radCoffee.Checked Then
                drink_selected = "coffee"
            Else
                drink_selected = "tea"
            End If
            Dim sugar_check As String
            If chkSugar.Checked Then
                sugar_check = "Sugar: ✅"
            Else
                sugar_check = "Sugar: ❌"
            End If
            MessageBox.Show("Chosen drink: " & drink_selected)
            MessageBox.Show("Chosen size: " & cboSize.SelectedItem.ToString())
            MessageBox.Show(sugar_check)
            MessageBox.Show("Temperature: " & trkTemperature.Value.ToString())
        End If
    End Sub
End Class


