Imports System.Data.SqlClient
Imports MySql.Data.MySqlClient
Imports System.Data ' Needed for DataRowView

Public Class Transactions
    Private SelectedTransactionID As Integer = 0
    Private originalLabelForeColor As Color
    ' NOTE: connectionString, currentUserID, originalPanelColor, Sign_in, CategoriesPage, UserAcc, UserDashboard 
    ' are assumed to be accessible class-level or global variables/forms.


    Private Sub Transactions_Load(sender As Object, e As EventArgs) Handles MyBase.Load, MyBase.Activated
        LoadComboBoxes()
        LoadTransactionsGrid()
        ClearFormAndResetButtons()
    End Sub

    ' --- Navigation Mouse Events (Kept for completeness) ---
    Private Sub Categories_MouseEnter(sender As Object, e As EventArgs) Handles CategoriesLbl.MouseEnter, CAndTtLogo.MouseEnter, CAndTtBttn.MouseEnter
        CAndTtBttn.BackColor = Color.LightGray
    End Sub

    Private Sub Categories_MouseLeave(sender As Object, e As EventArgs) Handles CategoriesLbl.MouseLeave, CAndTtLogo.MouseLeave, CAndTtBttn.MouseLeave
        CAndTtBttn.BackColor = originalPanelColor
    End Sub

    Private Sub DashBoardBttn_MouseEnter(sender As Object, e As EventArgs) Handles DashboardLogo.MouseEnter, DashboardBttn.MouseEnter, DashboardLbl.MouseEnter
        DashboardBttn.BackColor = Color.LightGray
    End Sub

    Private Sub DashBoardBttn_MouseLeave(sender As Object, e As EventArgs) Handles DashboardLogo.MouseLeave, DashboardBttn.MouseLeave, DashboardLbl.MouseLeave
        DashboardBttn.BackColor = originalPanelColor
    End Sub

    Private Sub UserAccntBttn_MouseEnter(sender As Object, e As EventArgs) Handles UserAccntBttn.MouseEnter, UserAccLogo.MouseEnter, UserAccLbl.MouseEnter
        UserAccntBttn.BackColor = Color.LightGray
    End Sub

    Private Sub UserAccntBttn_MouseLeave(sender As Object, e As EventArgs) Handles UserAccntBttn.MouseLeave, UserAccLogo.MouseLeave, UserAccLbl.MouseLeave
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

    ' --- Navigation Click Events (Kept for completeness) ---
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

    Private Sub UserAccntBttn_Click(sender As Object, e As EventArgs) Handles UserAccntBttn.Click, UserAccLogo.Click, UserAccLbl.Click
        UserAcc.Show()
        Me.Hide()
    End Sub

    Private Sub DashBoardBttn_Click(sender As Object, e As EventArgs) Handles DashboardLogo.Click, DashboardLbl.Click, DashboardBttn.Click
        UserDashboard.Show()
        Me.Hide()
    End Sub

    ' --- Data Loading and Form Management ---
    Private Sub LoadComboBoxes()
        ' Load Transaction Types
        Using conn As New MySqlConnection(connectionString)
            Dim sql As String = "SELECT transaction_type_id, transaction_type_name FROM transaction_types;"
            Dim da As New MySqlDataAdapter(sql, conn)
            Dim dt As New DataTable()
            da.Fill(dt)

            TTypeCmbBx.DataSource = dt
            TTypeCmbBx.DisplayMember = "transaction_type_name"
            TTypeCmbBx.ValueMember = "transaction_type_id"
            TTypeCmbBx.SelectedIndex = -1
        End Using

        ' Load User Categories
        Using conn As New MySqlConnection(connectionString)
            Dim sql As String = "SELECT category_id, category_name FROM categories WHERE user_id = @UserID;"
            Dim da As New MySqlDataAdapter(sql, conn)
            da.SelectCommand.Parameters.AddWithValue("@UserID", currentUserID)
            Dim dt As New DataTable()
            da.Fill(dt)

            CategoryCmbBx.DataSource = dt
            CategoryCmbBx.DisplayMember = "category_name"
            CategoryCmbBx.ValueMember = "category_id"
            CategoryCmbBx.SelectedIndex = -1
        End Using
    End Sub

    Private Sub TransactionDataGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles TransactionDataGrid.CellClick
        ' This is simplified. It only retrieves the ID, but the form won't switch to update mode.
        If e.RowIndex >= 0 Then
            SelectedTransactionID = CInt(TransactionDataGrid.Rows(e.RowIndex).Cells("transaction_id").Value)
            ' Since Update/Cancel are removed, we do not populate the fields or change button visibility here.
        End If
    End Sub

    Public Sub LoadTransactionsGrid()
        Dim sqlQuery As String = "SELECT t.transaction_id, t.amount, tt.transaction_type_name AS 'Transaction Type', c.category_name AS 'Category Name', t.transaction_description, t.created_at AS 'DATE AND TIME' " &
                                 "FROM transactions As t " &
                                 "INNER JOIN transaction_types As tt ON t.transaction_type_id = tt.transaction_type_id " &
                                 "LEFT JOIN categories As c ON t.category_id = c.category_id " &
                                 "WHERE t.user_id = @UserID " &
                                 "ORDER BY t.created_at DESC;"
        TransactionDataGrid.AutoGenerateColumns = False

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@UserID", currentUserID)

                    Dim da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    TransactionDataGrid.DataSource = dt
                    TransactionDataGrid.Columns("transaction_id").DataPropertyName = "transaction_id"
                    TransactionDataGrid.Columns("amount").DataPropertyName = "amount"
                    TransactionDataGrid.Columns("transaction_type").DataPropertyName = "Transaction Type"
                    TransactionDataGrid.Columns("category_name").DataPropertyName = "Category Name"
                    TransactionDataGrid.Columns("transaction_description").DataPropertyName = "transaction_description"
                    TransactionDataGrid.Columns("created_at").DataPropertyName = "DATE AND TIME"

                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error loading transactions: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Private Sub ClearFormAndResetButtons()
        AmountTxtBx.Text = String.Empty
        DescriptionTxtBx.Text = String.Empty
        TTypeCmbBx.SelectedIndex = -1
        CategoryCmbBx.SelectedIndex = -1
        SelectedTransactionID = 0

        ' Only show Add button
        AddBttn.Visible = True
        ' UpdateBttn and CancelBttn logic removed as requested.
    End Sub

    ' *** REMOVED: Private Sub CancelBttn_Click(sender As Object, e As EventArgs) Handles CancelBttn.Click ***
    ' *** REMOVED: Private Sub UpdateBttn_Click(sender As Object, e As EventArgs) Handles UpdateBttn.Click ***

    ' --- Add Transaction and Budget Logic (Updated to reference CurrentUserID correctly) ---
    Private Sub AddBttn_Click(sender As Object, e As EventArgs) Handles AddBttn.Click
        ' --- Input Validation Start ---
        If TTypeCmbBx.SelectedValue Is Nothing OrElse String.IsNullOrEmpty(AmountTxtBx.Text) Then
            MessageBox.Show("Amount and Transaction Type are required.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If Not Decimal.TryParse(AmountTxtBx.Text, Nothing) OrElse Decimal.Parse(AmountTxtBx.Text) <= 0 Then
            MessageBox.Show("Please enter a valid amount greater than zero.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        ' --- Input Validation End ---

        ' Get values
        Dim newAmount As Decimal = Decimal.Parse(AmountTxtBx.Text)
        Dim newTypeID As Integer = CInt(TTypeCmbBx.SelectedValue)
        ' Use DBNull.Value if no category is selected (Category_id is nullable in DB)
        Dim newCategoryID As Object = IIf(CategoryCmbBx.SelectedValue Is Nothing, DBNull.Value, CInt(CategoryCmbBx.SelectedValue))
        Dim newDescription As String = DescriptionTxtBx.Text

        ' *** GET TRANSACTION TYPE NAME - DEFINITIVE FIX ***
        Dim transactionTypeName As String = String.Empty

        If TTypeCmbBx.SelectedItem IsNot Nothing Then
            Try
                ' This is the most reliable way to get the display text from a data-bound ComboBox
                Dim selectedRow As DataRowView = CType(TTypeCmbBx.SelectedItem, DataRowView)
                transactionTypeName = selectedRow.Item("transaction_type_name").ToString()
            Catch ex As Exception
                ' Fallback: Use .Text if the DataRowView method fails (less reliable, but safe)
                transactionTypeName = TTypeCmbBx.Text
            End Try
        End If
        ' *** END GET TRANSACTION TYPE NAME ***

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                ' SQL to insert the new transaction
                Dim sqlInsert As String = "INSERT INTO transactions (user_id, transaction_type_id, category_id, amount, transaction_description, created_at) " &
                                          "VALUES (@UserID, @TypeID, @CategoryID, @Amount, @Description, NOW());"
                Dim cmdInsert As New MySqlCommand(sqlInsert, conn)

                cmdInsert.Parameters.AddWithValue("@UserID", currentUserID)
                cmdInsert.Parameters.AddWithValue("@TypeID", newTypeID)
                cmdInsert.Parameters.AddWithValue("@CategoryID", newCategoryID) ' MySql handles DBNull mapping
                cmdInsert.Parameters.AddWithValue("@Amount", newAmount)
                cmdInsert.Parameters.AddWithValue("@Description", newDescription)

                cmdInsert.ExecuteNonQuery()
                MessageBox.Show("Transaction added successfully!")

                ' *** BUDGET UPDATE LOGIC CALL ***
                UpdateUserBudget(newAmount, transactionTypeName)
                ' *** END BUDGET UPDATE LOGIC CALL ***

            Catch ex As MySqlException
                MessageBox.Show("Database Error during insert: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As Exception
                MessageBox.Show("An unexpected error occurred: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using

        LoadTransactionsGrid()
        ClearFormAndResetButtons()
    End Sub

    Private Sub UpdateUserBudget(ByVal amount As Decimal, ByVal transactionType As String)

        Dim signedAmount As Decimal

        If transactionType.Trim().ToLower() = "income" Then
            ' Income must be positive (e.g., 50), regardless of the input sign.
            signedAmount = Math.Abs(amount)
        Else ' Assumes expense or anything else
            ' Expense must be negative (e.g., -50), regardless of the input sign.
            signedAmount = -Math.Abs(amount)
        End If

        ' *** DEBUGGING STEP 1: Log the values used in the update. ***
        Console.WriteLine($"Attempting update for UserID: {currentUserID}")
        Console.WriteLine($"Transaction Type: {transactionType}, Initial Amount: {amount}")
        Console.WriteLine($"Signed Update Amount: {signedAmount}")
        ' **********************************************************

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()

                ' The SQL always ADDS the signed amount.
                Dim sqlUpdateBudget As String = "UPDATE budgets SET current_amount = current_amount + @Amount WHERE user_id = @UserID;"
                Dim cmdUpdateBudget As New MySqlCommand(sqlUpdateBudget, conn)

                cmdUpdateBudget.Parameters.AddWithValue("@Amount", signedAmount)
                cmdUpdateBudget.Parameters.AddWithValue("@UserID", currentUserID)

                Dim rowsAffected As Integer = cmdUpdateBudget.ExecuteNonQuery()

                ' *** DEBUGGING STEP 2: Check the result of the query. ***
                Console.WriteLine($"Rows Affected: {rowsAffected}")

                If rowsAffected = 0 Then
                    MessageBox.Show("Budget update failed: No rows were found for the user ID. Check currentUserID and the budgets table.", "Update Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    Console.WriteLine("Budget updated successfully.")
                End If
                ' ******************************************************

            Catch ex As MySqlException
                MessageBox.Show("Error updating budget: " & ex.Message, "Budget Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
End Class