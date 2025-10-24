Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class Sign_in
    'UI Logic
    Private Sub Sign_in_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        con = New MySqlConnection(connectionString)
        ShowPasswordIcon.Image = My.Resources.unhide
        ShowPasswordIcon.Visible = False
        ErrorLbl.Visible = False
    End Sub

    Private isContentUnhidden As Boolean = False
    Private Sub UsernameTxtBx_GotFocus(sender As Object, e As EventArgs) Handles UsernameTxtBx.GotFocus
        UsernameIcon.Visible = False
    End Sub

    Private Sub PasswordTxtBx_GotFocus(sender As Object, e As EventArgs) Handles PasswordTxtBx.GotFocus
        PasswordIcon.Visible = False
    End Sub

    Private Sub Username_LostFocus(sender As Object, e As EventArgs) Handles UsernameTxtBx.LostFocus

        If String.IsNullOrWhiteSpace(UsernameTxtBx.Text) Then

            UsernameIcon.Visible = True
        Else

            UsernameIcon.Visible = False
        End If
    End Sub

    Private Sub Password_LostFocus(sender As Object, e As EventArgs) Handles PasswordTxtBx.LostFocus

        If String.IsNullOrWhiteSpace(PasswordTxtBx.Text) Then

            PasswordIcon.Visible = True
        Else

            PasswordIcon.Visible = False
        End If
    End Sub

    Private Sub ShowPasswordIcon_Click(sender As Object, e As EventArgs) Handles ShowPasswordIcon.Click

        If isContentUnhidden Then


            ShowPasswordIcon.Image = My.Resources.unhide


            isContentUnhidden = False


            PasswordTxtBx.PasswordChar = "*"

        Else

            ShowPasswordIcon.Image = My.Resources.hide


            isContentUnhidden = True


            PasswordTxtBx.PasswordChar = ""
        End If
    End Sub

    Private Sub PasswordTxtBx_TextChanged(sender As Object, e As EventArgs) Handles PasswordTxtBx.TextChanged
        If Not String.IsNullOrEmpty(PasswordTxtBx.Text) Then

            ShowPasswordIcon.Visible = True
        Else

            ShowPasswordIcon.Visible = False
        End If
    End Sub

    Private Sub LoginBttn_Click(sender As Object, e As EventArgs) Handles LoginBttn.Click
        Login()
    End Sub
    'Login Function
    Private Sub Login()
        Dim selectQuery As String = "SELECT * FROM users WHERE username = @u"
        Try
            If UsernameTxtBx.Text = "" Or PasswordTxtBx.Text = "" Then
                MessageBox.Show("Please fill the empty boxes.", "Missing Field", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else
            End If

            con.Open()
            Dim mysqlTable As New DataTable
            Dim mysqlAdapter As New MySqlDataAdapter
            Using selectCmd As New MySqlCommand(selectQuery, con)
                With selectCmd
                    .Parameters.Clear()
                    .Parameters.AddWithValue("@u", UsernameTxtBx.Text)
                    .ExecuteNonQuery()
                End With
                mysqlAdapter.SelectCommand = selectCmd
                mysqlAdapter.Fill(mysqlTable)
            End Using

            Dim username, password As String

            username = mysqlTable.Rows(0).Item("username")
            password = mysqlTable.Rows(0).Item("password")
            currentUserID = mysqlTable.Rows(0).Item("user_id")

            If UsernameTxtBx.Text = username And PasswordTxtBx.Text = password Then
                currentUser = username
                UserDashboard.WelcomeLbl.Text = "Welcome, " + currentUser
                ErrorLbl.Visible = False
                UserDashboard.Show()
                Me.Hide()
                UsernameTxtBx.Clear()
                PasswordTxtBx.Clear()
                mysqlAdapter.Dispose()
            ElseIf UsernameTxtBx.Text <> username Then
                ErrorLbl.Visible = True
            ElseIf PasswordTxtBx.Text <> password Then
                ErrorLbl.Visible = True
            End If
        Catch ex As Exception
            ErrorLbl.Visible = True
        Finally
            con.Close()
        End Try
    End Sub

    Private Sub Sign_upLbl_Click(sender As Object, e As EventArgs) Handles Sign_upLbl.Click
        Sign_up.Show()
        Me.Hide()
    End Sub
    Private Sub FocusOnFirstEmptyField()
        If String.IsNullOrWhiteSpace(UsernameTxtBx.Text) Then
            UsernameTxtBx.Focus()
        ElseIf String.IsNullOrWhiteSpace(PasswordTxtBx.Text) Then
            PasswordTxtBx.Focus()
        End If
    End Sub
    Private Function IsAnyFieldEmpty() As Boolean
        If String.IsNullOrWhiteSpace(UsernameTxtBx.Text) Then
            Return True
        ElseIf String.IsNullOrWhiteSpace(PasswordTxtBx.Text) Then
            Return True
        End If
        Return False
    End Function
    Private Sub Txt_KeyDown(sender As Object, e As KeyEventArgs) Handles UsernameTxtBx.KeyDown, PasswordTxtBx.KeyDown
        ' Check if the pressed key is the Enter key
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True

            If IsAnyFieldEmpty() Then

                FocusOnFirstEmptyField()
            Else

                Login()
            End If
        End If
    End Sub

End Class
