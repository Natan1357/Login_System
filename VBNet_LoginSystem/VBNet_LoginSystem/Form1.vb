Imports System.IO

Public Class Form1

    ''' <summary>
    ''' Step 3: The Function that reads the CSV file using StreamReader 
    ''' and checks if the credentials match any row.
    ''' </summary>
    Private Function ValidateLogin(ByVal username As String, ByVal password As String) As String
        ' AppDomain.CurrentDomain.BaseDirectory automatically references the bin\Debug folder path
        Dim filePath As String = AppDomain.CurrentDomain.BaseDirectory & "credentials.csv"

        ' Step 5: Handle Errors gracefully using Try...Catch
        Try
            ' Explicit check to see if the file exists before attempting to read it
            If Not File.Exists(filePath) Then
                Throw New FileNotFoundException("The system configuration file could not be found.")
            End If

            ' Initialize StreamReader to safely read file data
            Using reader As New StreamReader(filePath)

                ' Skip the first row containing column headers (username,password,role)
                If Not reader.EndOfStream Then
                    reader.ReadLine()
                End If

                ' Read the file line by line until reaching the end
                While Not reader.EndOfStream
                    Dim line As String = reader.ReadLine()

                    ' Split the line using the comma character as a delimiter
                    Dim data() As String = line.Split(","c)

                    ' Ensure the array contains exactly 3 parts to prevent crash errors
                    If data.Length = 3 Then
                        Dim csvUser As String = data(0).Trim()
                        Dim csvPass As String = data(1).Trim()
                        Dim csvRole As String = data(2).Trim()

                        ' Check if the input username matches (ignoring capitalizations) 
                        ' and if the password matches perfectly (case-sensitive)
                        If csvUser.Equals(username, StringComparison.OrdinalIgnoreCase) AndAlso csvPass = password Then
                            Return csvRole ' Returns "Admin" or "User" back to the click event
                        End If
                    End If
                End While
            End Using

        Catch ex As FileNotFoundException
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "File Error: credentials.csv is missing from bin\Debug!"
            Return "Error"
        Catch ex As Exception
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "System Error: " & ex.Message
            Return "Error"
        End Try

        ' If the whole file was checked and no matching credentials were found
        Return ""
    End Function

    ''' <summary>
    ''' Action sequence triggered when the user clicks the login button.
    ''' </summary>
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        ' Grab data from textboxes and trim trailing white spaces
        Dim inputUser As String = txtUsername.Text.Trim()
        Dim inputPass As String = txtPassword.Text

        ' Validation Check: Prevent empty submissions
        If String.IsNullOrEmpty(inputUser) OrElse String.IsNullOrEmpty(inputPass) Then
            lblMessage.ForeColor = Color.OrangeRed
            lblMessage.Text = "Fields cannot be blank. Please enter credentials."
            Return
        End If

        ' Send the entered text over to our function to test validation
        Dim userRole As String = ValidateLogin(inputUser, inputPass)

        ' Step 4: Implement Role Navigation paths
        If userRole.Equals("Admin", StringComparison.OrdinalIgnoreCase) Then
            lblMessage.ForeColor = Color.Green
            lblMessage.Text = "Access Granted. Loading Management System..."

            ' Launch Admin interface, then hide the login window
            AdminForm.Show()
            Me.Hide()

        ElseIf userRole.Equals("User", StringComparison.OrdinalIgnoreCase) Then
            lblMessage.ForeColor = Color.Green
            lblMessage.Text = "Access Granted. Loading Dashboard..."

            ' Launch standard User interface, then hide the login window
            UserForm.Show()
            Me.Hide()

        ElseIf userRole = "Error" Then
            ' If the validation system caught an internal exception, stop execution.
            Return
        Else
            ' Handled situation where username/password combination isn't in the CSV
            lblMessage.ForeColor = Color.Red
            lblMessage.Text = "Incorrect username or password. Try again."
        End If
    End Sub

End Class