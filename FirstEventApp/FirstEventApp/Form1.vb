Public Class Form1
    Private divisionCount As Integer = 0
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim name As String = TextBox1.Text.Trim()

        If name = "" Then
            Label1.Text = "Please enter a name."
        Else
            Label1.Text = "Hello, " & name & "!"
        End If

    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim firstNumber As Decimal
        Dim secondNumber As Decimal
        If Decimal.TryParse(TextBox1.Text, firstNumber) AndAlso Decimal.TryParse(TextBox2.Text, secondNumber) Then
            Try
                Dim total As Decimal = AddNumbers(firstNumber, secondNumber)
                results.Add(total)
                Label1.Text = "Total: " & total.ToString() & " | Results stored: " & results.Count.ToString()
            Catch ex As OverflowException
                Label1.Text = "The result is too large or too small."
            End Try
        Else
                Label1.Text = "Please enter two valid numbers."
        End If
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Dim firstNumber As Decimal
        Dim secondNumber As Decimal
        If Decimal.TryParse(TextBox1.Text, firstNumber) AndAlso Decimal.TryParse(TextBox2.Text, secondNumber) Then
            Dim difference As Decimal = SubtractNumbers(firstNumber, secondNumber)

            Label1.Text = "Difference: " & difference.ToString()
        Else
            Label1.Text = "Please enter two valid numbers."
        End If
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Dim firstNumber As Decimal
        Dim secondNumber As Decimal

        If Decimal.TryParse(TextBox1.Text, firstNumber) AndAlso Decimal.TryParse(TextBox2.Text, secondNumber) Then
            If secondNumber = 0 Then
                Label1.Text = "Any number divided by zero is undefined"
            Else
                Dim quotient As Decimal = firstNumber / secondNumber
                Label1.Text = "Quotient: " & quotient.ToString()

                divisionCount = divisionCount + 1
                lblCount.Text = "Successful divsions: " & divisionCount.ToString()
            End If
        Else
            Label1.Text = "Please enter a valid number"
        End If
    End Sub


    Private Function SubtractNumbers(first As Decimal, second As Decimal) As Decimal
        Return first - second
    End Function

    Private Function AddNumbers(first As Decimal, second As Decimal) As Decimal
        Return first + second
    End Function

    Private results As New List(Of Decimal)

    Private Sub ListBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles lstHistory.SelectedIndexChanged

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        lstHistory.Items.Clear()

        For Each result As Decimal In results
            lstHistory.Items.Add(result.ToString())
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim firstNumber As Decimal
        Dim secondNumber As Decimal

        If Decimal.TryParse(TextBox1.Text, firstNumber) AndAlso Decimal.TryParse(TextBox2.Text, secondNumber) Then
            Dim product As Decimal = firstNumber * secondNumber
            Label1.Text = "Product: " & product.ToString()
        Else
            Label1.Text = "Please enter valid numbers"
        End If
    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged
        If TextBox1.Text.Trim() = "" Then
            lblInputStatus.Text = "First input is empty"
        Else
            lblInputStatus.Text = "First input has text"
        End If
    End Sub

    Private tickCount As Integer = 0

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click
        Timer1.Start()
    End Sub

    Private Sub Timer1_Tick(sender As Object, e As EventArgs) Handles Timer1.Tick
        tickCount = tickCount + 1
        lblTicks.Text = "Ticks: " & tickCount.ToString()
    End Sub

    Private Sub Button8_Click(sender As Object, e As EventArgs) Handles Button8.Click
        Timer1.Stop()
    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click
        Timer1.Stop()
        tickCount = 0
        lblTicks.Text = "Ticks: " & tickCount.ToString()
    End Sub

    Private Sub Button10_Click(sender As Object, e As EventArgs) Handles Button10.Click
        If results.Count > 0 Then
            Dim latest As Decimal = results(results.Count - 1)
            Label1.Text = "Latest result: " & latest.ToString()
        Else
            Label1.Text = "No results stored yet."
        End If
    End Sub
End Class
