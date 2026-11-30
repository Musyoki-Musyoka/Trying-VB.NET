Public Class Form1
    ' Global varibale to hold the full expression string
    Dim currentInput As String = ""

    ' A single sub-procedure to handle ALL numeric button clicks (0-9) and dots (.)

    Private Sub Number_Click(sender As Object, e As EventArgs) Handles _
            Button0.Click, Button0.Click, Button1.Click, Button4.Click, Button7.Click,
            Button2.Click, Button5.Click, Button8.Click, Button3.Click, Button6.Click, ButtonDot.Click

        Dim btn As Button = CType(sender, Button)

        ' Append the button's text to our expression tracker
        currentInput &= btn.Text
        txtDisplay.Text = currentInput
    End Sub

    ' A single sub-procedure to handle All operator clicks (+, -, *, /)
    Private Sub Operator_Click(sender As Object, e As EventArgs) Handles _
                ButtonAdd.Click, ButtonSub.Click, ButtonMult.Click, ButtonDiv.Click

        Dim btn As Button = CType(sender, Button)

        ' Append the operator surrounded by spaces for clean parsing
        currentInput &= " " & btn.Text & " "
        txtDisplay.Text = currentInput

    End Sub

    ' The Equals button computes the string expression cleanly using a DataTable
    Private Sub btnEquals_Click(sender As Object, e As EventArgs) Handles btnEquals.Click
        Try
            If String.IsNullOrWhiteSpace(currentInput) Then Return

            ' DataTable.Compute natively handles math order of operations (PEMDAS)
            Dim dt As New System.Data.DataTable()
            Dim result As Object = dt.Compute(currentInput, "")

            ' Display the final result and update the input pointer
            txtDisplay.Text = result.ToString()
            currentInput = result.ToString()

        Catch ex As Exception
            txtDisplay.Text = "Error"
            currentInput = ""

        End Try
    End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs)

    End Sub
End Class