Public Class Form1
    Private Sub radTea_CheckedChanged(sender As Object, e As EventArgs) Handles radTea.CheckedChanged
        If radTea.Checked Then
            lblOutput.Text = "Tea selected"
        End If
    End Sub

    Private Sub radCoffee_CheckedChanged(sender As Object, e As EventArgs) Handles radCoffee.CheckedChanged
        If radCoffee.Checked Then
            lblOutput.Text = "Coffee selected"
        End If
    End Sub

    Private Sub chkSugar_CheckedChanged(sender As Object, e As EventArgs) Handles chkSugar.CheckedChanged
        If chkSugar.Checked Then
            lblOutput.Text = "Sugar added"
        Else
            lblOutput.Text = "No sugar"
        End If
    End Sub

    Private Sub cboSize_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSize.SelectedIndexChanged
        If cboSize.SelectedItem IsNot Nothing Then
            lblOutput.Text = "Size: " & cboSize.SelectedItem.ToString()
        End If
    End Sub

    Private Sub trkTemperature_ValueChanged(sender As Object, e As EventArgs) Handles trkTemperature.ValueChanged
        lblOutput.Text = "Temperature level: " & trkTemperature.Value.ToString()
    End Sub
End Class


