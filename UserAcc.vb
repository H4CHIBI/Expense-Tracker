Public Class UserAcc
    Private originalLabelForeColor As Color
    Private isContentUnhidden1 As Boolean = False
    Private isContentUnhidden2 As Boolean = False
    Private isContentUnhidden3 As Boolean = False
    Private Sub UserAcc_Load(sender As Object, e As EventArgs) Handles MyBase.Load, MyBase.Activated
        ShowPassIconsDefault()
        Log_outLogo.Image = My.Resources.log_out_green
        originalLabelForeColor = Log_outLbl.ForeColor
        LoadUserAccData()
    End Sub
    Private Sub LoadUserAccData()
        Dim budgetBalance As Decimal = GetCurrentBudget(currentUserID)
        CurrentBalanceTxtBx.ReadOnly = True
        CurrentBalanceTxtBx.Text = budgetBalance.ToString("N2")

        UsernameTxtBx.Text = GetUsernameByUserID(currentUserID)

        BEditBttn.Visible = True
        BUpdateBttn.Visible = False


        UsernameTxtBx.ReadOnly = True
        CrrntPassTxtBx.ReadOnly = True
        NewPassTxtBx.ReadOnly = True
        CnfrmPassTxtBx.ReadOnly = True


        CrrntPassTxtBx.Text = "**********"
        NewPassTxtBx.Text = ""
        CnfrmPassTxtBx.Text = ""

        UEditBttn.Visible = True
        UUpdateBttn.Visible = False
    End Sub
    Private Sub ResetToViewMode()

        Dim currentBalance As Decimal = GetCurrentBudget(currentUserID)
        CurrentBalanceTxtBx.Text = currentBalance.ToString("N2")

        CurrentBalanceTxtBx.ReadOnly = True

        BEditBttn.Visible = True
        BUpdateBttn.Visible = False

        UsernameTxtBx.ReadOnly = True
        CrrntPassTxtBx.ReadOnly = True
        NewPassTxtBx.ReadOnly = True
        CnfrmPassTxtBx.ReadOnly = True

        ' 2. Reset Text
        UsernameTxtBx.Text = GetUsernameByUserID(currentUserID) ' Reload to ensure new username is shown
        CrrntPassTxtBx.Text = "**********"
        NewPassTxtBx.Clear()
        CnfrmPassTxtBx.Clear()

        ' 3. Toggle Buttons
        UEditBttn.Visible = True
        UUpdateBttn.Visible = False
    End Sub

    Private Sub ShowPassIconsDefault()
        ShowCnfrmPassIcon.Image = My.Resources.unhide
        ShowCnfrmPassIcon.Visible = False
        ShowNewPassIcon.Image = My.Resources.unhide
        ShowNewPassIcon.Visible = False
        ShowCrrntPasswordIcon.Image = My.Resources.unhide
        ShowCrrntPasswordIcon.Visible = False
    End Sub
    Private Sub Categories_MouseEnter(sender As Object, e As EventArgs) Handles CategoriesLbl.MouseEnter, CAndTtLogo.MouseEnter, CAndTtBttn.MouseEnter
        CAndTtBttn.BackColor = Color.LightGray
    End Sub

    Private Sub Categories_MouseLeave(sender As Object, e As EventArgs) Handles CategoriesLbl.MouseLeave, CAndTtLogo.MouseLeave, CAndTtBttn.MouseLeave
        CAndTtBttn.BackColor = originalPanelColor
    End Sub

    Private Sub TransactionBttn_MouseEnter(sender As Object, e As EventArgs) Handles TransactionsLogo.MouseEnter, TransactionBttn.MouseEnter, TransactionsLbl.MouseEnter
        TransactionBttn.BackColor = Color.LightGray
    End Sub

    Private Sub TransactionBttn_MouseLeave(sender As Object, e As EventArgs) Handles TransactionsLogo.MouseLeave, TransactionBttn.MouseLeave, TransactionsLbl.MouseLeave
        TransactionBttn.BackColor = originalPanelColor
    End Sub

    Private Sub DashboardtBttn_MouseEnter(sender As Object, e As EventArgs) Handles DashboardBttn.MouseEnter, DashboardLogo.MouseEnter, DashboardLbl.MouseEnter
        DashboardBttn.BackColor = Color.LightGray
    End Sub

    Private Sub DashboardtBttn_MouseLeave(sender As Object, e As EventArgs) Handles DashboardBttn.MouseLeave, DashboardLogo.MouseLeave, DashboardLbl.MouseLeave
        UserAccntBttn.BackColor = originalPanelColor
    End Sub

    Private Sub Log_outBttn_MouseEnter(sender As Object, e As EventArgs) Handles Log_outLogo.MouseEnter, Log_outBttn.MouseEnter, Log_outLbl.MouseEnter
        Log_outLogo.Image = My.Resources.logout
        Log_outLbl.ForeColor = Color.White
        Log_outBttn.BackColor = Color.FromArgb(4, 100, 74)
    End Sub

    Private Sub Log_outBttn_MouseLeave(sender As Object, e As EventArgs) Handles Log_outLogo.MouseLeave, Log_outBttn.MouseLeave, Log_outLbl.MouseLeave
        Log_outLogo.Image = My.Resources.log_out_green
        Log_outLbl.ForeColor = originalLabelForeColor
        Log_outBttn.BackColor = originalPanelColor
    End Sub
    Private Sub Log_outBttn_Click(sender As Object, e As EventArgs) Handles Log_outBttn.Click, Log_outLbl.Click, Log_outLogo.Click
        Dim confirmResult As DialogResult
        confirmResult = MessageBox.Show(
            "Are you sure you want to log out?",
            "Confirm Logout",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        )
        If confirmResult = DialogResult.Yes Then
            Sign_in.Show()
            Me.Hide()
        End If
    End Sub

    Private Sub CAndTtBttn_Click(sender As Object, e As EventArgs) Handles CategoriesLbl.Click, CAndTtLogo.Click, CAndTtBttn.Click
        CategoriesPage.Show()
        Me.Hide()
    End Sub
    Private Sub DashboardBttn_Click(sender As Object, e As EventArgs) Handles DashboardBttn.Click, DashboardLogo.Click, DashboardLbl.Click
        UserDashboard.Show()
        Me.Hide()
    End Sub
    Private Sub ShowPasswordIcon_Click(sender As Object, e As EventArgs) Handles ShowCrrntPasswordIcon.Click

        If isContentUnhidden1 Then


            ShowCrrntPasswordIcon.Image = My.Resources.unhide


            isContentUnhidden1 = False


            CrrntPassTxtBx.PasswordChar = "*"

        Else

            ShowCrrntPasswordIcon.Image = My.Resources.hide


            isContentUnhidden1 = True


            CrrntPassTxtBx.PasswordChar = ""
        End If
    End Sub
    Private Sub NewPassTxtBx_Click(sender As Object, e As EventArgs) Handles ShowNewPassIcon.Click

        If isContentUnhidden2 Then


            ShowNewPassIcon.Image = My.Resources.unhide


            isContentUnhidden2 = False


            NewPassTxtBx.PasswordChar = "*"

        Else

            ShowNewPassIcon.Image = My.Resources.hide


            isContentUnhidden2 = True


            NewPassTxtBx.PasswordChar = ""
        End If
    End Sub
    Private Sub CnfrmPassTxtBxIcon_Click(sender As Object, e As EventArgs) Handles ShowCnfrmPassIcon.Click

        If isContentUnhidden3 Then


            ShowCnfrmPassIcon.Image = My.Resources.unhide


            isContentUnhidden3 = False


            CnfrmPassTxtBx.PasswordChar = "*"

        Else

            ShowCnfrmPassIcon.Image = My.Resources.hide


            isContentUnhidden3 = True


            CnfrmPassTxtBx.PasswordChar = ""
        End If
    End Sub

    Private Sub PasswordTxtBx_TextChanged(sender As Object, e As EventArgs) Handles CrrntPassTxtBx.TextChanged
        If Not String.IsNullOrEmpty(CrrntPassTxtBx.Text) Then

            ShowCrrntPasswordIcon.Visible = True
        Else

            ShowCrrntPasswordIcon.Visible = False
        End If
    End Sub

    Private Sub NewPassTxtBx_TextChanged(sender As Object, e As EventArgs) Handles NewPassTxtBx.TextChanged
        If Not String.IsNullOrEmpty(NewPassTxtBx.Text) Then

            ShowNewPassIcon.Visible = True
        Else

            ShowNewPassIcon.Visible = False
        End If
    End Sub

    Private Sub CnfrmPassTxtBx_TextChanged(sender As Object, e As EventArgs) Handles CnfrmPassTxtBx.TextChanged
        If Not String.IsNullOrEmpty(CnfrmPassTxtBx.Text) Then

            ShowCnfrmPassIcon.Visible = True
        Else

            ShowCnfrmPassIcon.Visible = False
        End If
    End Sub

    Private Sub CreateCategoryBttn_Click(sender As Object, e As EventArgs) Handles UEditBttn.Click

        UsernameTxtBx.ReadOnly = False
        CrrntPassTxtBx.ReadOnly = False
        NewPassTxtBx.ReadOnly = False
        CnfrmPassTxtBx.ReadOnly = False


        CrrntPassTxtBx.Clear()
        NewPassTxtBx.Clear()
        CnfrmPassTxtBx.Clear()


        CrrntPassTxtBx.Focus()


        UEditBttn.Visible = False
        UUpdateBttn.Visible = True
    End Sub

    Private Sub UUpdateBttn_Click(sender As Object, e As EventArgs) Handles UUpdateBttn.Click
        Dim newUsername As String = UsernameTxtBx.Text.Trim()
        Dim currentPass As String = CrrntPassTxtBx.Text
        Dim newPass As String = NewPassTxtBx.Text
        Dim confirmPass As String = CnfrmPassTxtBx.Text

        ' 1. Essential Validation
        If String.IsNullOrWhiteSpace(newUsername) Then
            MessageBox.Show("Username cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            UsernameTxtBx.Focus()
            Return
        End If
        If String.IsNullOrWhiteSpace(currentPass) Then
            MessageBox.Show("You must enter your Current Password to make any changes.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CrrntPassTxtBx.Focus()
            Return
        End If

        ' 2. Password Change Logic
        If Not String.IsNullOrWhiteSpace(newPass) Then
            ' Password fields are mandatory only if the New Password field is used
            If newPass <> confirmPass Then
                MessageBox.Show("New Password and Confirm Password do not match.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                NewPassTxtBx.Focus()
                Return
            End If
        End If

        ' 3. Confirmation Message Box
        Dim dialogResult As DialogResult = MessageBox.Show("Are you sure you want to save these changes?", "Confirm Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If dialogResult = DialogResult.Yes Then
            ' 4. Execute Update
            If UpdateUserAccount(currentUserID, newUsername, currentPass, newPass) Then
                MessageBox.Show("Account updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ResetToViewMode() ' Reverts the form state (read-only, buttons toggled)
            Else
                ' Check specific error case: Incorrect Current Password
                If UpdateUserAccount(currentUserID, UsernameTxtBx.Text, currentPass, "") = False Then
                    MessageBox.Show("Update failed. Please check your Current Password.", "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End If
        End If
    End Sub

    Private Sub BEditBttn_Click(sender As Object, e As EventArgs) Handles BEditBttn.Click
        ' 1. Enable Editing
        CurrentBalanceTxtBx.ReadOnly = False

        ' 2. Focus and select all text
        CurrentBalanceTxtBx.Focus()
        CurrentBalanceTxtBx.SelectAll()

        ' 3. Toggle Button Visibility
        BEditBttn.Visible = False
        BUpdateBttn.Visible = True
    End Sub

    Private Sub BUpdateBttn_Click(sender As Object, e As EventArgs) Handles BUpdateBttn.Click
        Dim newAmount As Decimal

        ' 1. Validation: Ensure the input is a valid decimal number
        If Not Decimal.TryParse(CurrentBalanceTxtBx.Text, newAmount) Then
            MessageBox.Show("Please enter a valid monetary amount.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CurrentBalanceTxtBx.Focus()
            CurrentBalanceTxtBx.SelectAll()
            Return
        End If

        ' 2. Confirmation Message Box
        Dim dialogResult As DialogResult = MessageBox.Show("Are you sure you want to set the current balance to P" & newAmount.ToString("N2") & "?", "Confirm Balance Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If dialogResult = DialogResult.Yes Then
            ' 3. Execute Save
            If SaveCurrentBalance(currentUserID, newAmount) Then
                MessageBox.Show("Current Balance updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                ResetToViewMode() ' Revert to read-only state and reload
            Else
                MessageBox.Show("Balance update failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub

    Private Sub TransactionBttn_Click(sender As Object, e As EventArgs) Handles TransactionsLogo.Click, TransactionsLbl.Click, TransactionBttn.Click
        Transactions.Show()
        Me.Hide()
    End Sub
End Class