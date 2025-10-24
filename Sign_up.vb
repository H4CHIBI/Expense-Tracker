Imports MySql.Data.MySqlClient

Public Class Sign_up
    Private isContentUnhidden As Boolean = False
    Private isContentUnhidden1 As Boolean = False
    Dim signUpDate As DateTime = DateTime.Now
    Private Sub Sign_upLbl_Click(sender As Object, e As EventArgs) Handles Sign_upLbl.Click
        Sign_in.Show()
        Me.Hide()
    End Sub
    Private Sub Sign_in_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowPasswordIcon.Image = My.Resources.unhide
        ShowCnfrmPassIcon.Image = My.Resources.unhide
        ShowPasswordIcon.Visible = False
        ShowCnfrmPassIcon.Visible = False
    End Sub

    Private Sub UsernameTxtBx_GotFocus(sender As Object, e As EventArgs) Handles UsernameTxtBx.GotFocus
        UsernameIcon.Visible = False
    End Sub

    Private Sub PasswordTxtBx_GotFocus(sender As Object, e As EventArgs) Handles PasswordTxtBx.GotFocus
        PasswordIcon.Visible = False
    End Sub
    Private Sub CnfrmPassTxtBx_GotFocus(sender As Object, e As EventArgs) Handles CnfrmPassTxtBx.GotFocus
        CnfrmLogo.Visible = False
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
    Private Sub CnfrmPassword_LostFocus(sender As Object, e As EventArgs) Handles CnfrmPassTxtBx.LostFocus

        If String.IsNullOrWhiteSpace(CnfrmPassTxtBx.Text) Then

            CnfrmLogo.Visible = True
        Else

            CnfrmLogo.Visible = False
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
    Private Sub ShowCnfrmPasswordIcon_Click(sender As Object, e As EventArgs) Handles ShowCnfrmPassIcon.Click

        If isContentUnhidden1 Then


            ShowCnfrmPassIcon.Image = My.Resources.unhide


            isContentUnhidden1 = False



            CnfrmPassTxtBx.PasswordChar = "*"

        Else

            ShowCnfrmPassIcon.Image = My.Resources.hide


            isContentUnhidden1 = True


            CnfrmPassTxtBx.PasswordChar = ""
        End If
    End Sub

    Private Sub PasswordTxtBx_TextChanged(sender As Object, e As EventArgs) Handles PasswordTxtBx.TextChanged
        If Not String.IsNullOrEmpty(PasswordTxtBx.Text) Then

            ShowPasswordIcon.Visible = True
        Else

            ShowPasswordIcon.Visible = False
        End If
    End Sub
    Private Sub CnfrmPassTxtBx_TextChanged(sender As Object, e As EventArgs) Handles CnfrmPassTxtBx.TextChanged
        If Not String.IsNullOrEmpty(CnfrmPassTxtBx.Text) Then

            ShowCnfrmPassIcon.Visible = True
        Else

            ShowCnfrmPassIcon.Visible = False
        End If
    End Sub

    Private Sub LoginBttn_Click(sender As Object, e As EventArgs) Handles SignUpBttn.Click

        Dim password As String = PasswordTxtBx.Text
        Dim confirmPassword As String = CnfrmPassTxtBx.Text


        If password <> confirmPassword Then
            PassError_Lbl.Visible = True
            Return
        End If
        If String.IsNullOrWhiteSpace(UsernameTxtBx.Text) Then
            MessageBox.Show("Please enter a username.")
            Return
        End If

        Dim query As String = "INSERT INTO users (username, password, created_at) VALUES (@u, @p, @c)"

        Try
            con.Open()
            Using cmd As New MySqlCommand(query, con)
                With cmd
                    .Parameters.AddWithValue("@u", UsernameTxtBx.Text)
                    .Parameters.AddWithValue("@p", PasswordTxtBx.Text)
                    .Parameters.AddWithValue("@c", signUpDate)
                    .ExecuteNonQuery()
                End With
            End Using
            MessageBox.Show("Signing Up Successful")
            UsernameTxtBx.Clear()
            PasswordTxtBx.Clear()
            CnfrmPassTxtBx.Clear()
            Sign_in.Show()
            Me.Hide()
        Catch ex As Exception
            MessageBox.Show("Error!" & ex.Message)
        Finally
            con.Close()
        End Try
    End Sub

End Class