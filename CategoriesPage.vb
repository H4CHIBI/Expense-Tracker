Imports MySql.Data.MySqlClient

Public Class CategoriesPage
    Private originalLabelForeColor As Color
    Private editingCategoryID As Integer = 0
    Public editingTypeID As Integer = 0

    Private Sub CategoriesPage_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Log_outLogo.Image = My.Resources.log_out_green
        originalLabelForeColor = Log_outLbl.ForeColor
        LoadPageData()
        ResetCategoryForm()
    End Sub
    Private Sub LoadPageData()
        LoadCategoryList(currentUserID, CategoryDataGrid)
    End Sub
    Private Sub DashBoard_MouseEnter(sender As Object, e As EventArgs) Handles DashboardLogo.MouseEnter, DashboardBttn.MouseEnter, DashboardLbl.MouseEnter
        DashboardBttn.BackColor = Color.LightGray
    End Sub

    Private Sub DashBoard_MouseLeave(sender As Object, e As EventArgs) Handles DashboardLogo.MouseLeave, DashboardBttn.MouseLeave, DashboardLbl.MouseLeave
        DashboardBttn.BackColor = originalPanelColor
    End Sub

    Private Sub TransactionBttn_MouseEnter(sender As Object, e As EventArgs) Handles TransactionsLogo.MouseEnter, TransactionBttn.MouseEnter, TransactionsLbl.MouseEnter
        TransactionBttn.BackColor = Color.LightGray
    End Sub

    Private Sub TransactionBttn_MouseLeave(sender As Object, e As EventArgs) Handles TransactionsLogo.MouseLeave, TransactionBttn.MouseLeave, TransactionsLbl.MouseLeave
        TransactionBttn.BackColor = originalPanelColor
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

    Public Function CreateNewCategory(ByVal userID As Integer, ByVal categoryName As String) As Boolean
        If String.IsNullOrWhiteSpace(categoryName) Then
            MessageBox.Show("Category Name cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim success As Boolean = False
        Dim sqlQuery As String = "INSERT INTO categories (user_id, category_name) VALUES (@UserID, @CategoryName);"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    cmd.Parameters.AddWithValue("@CategoryName", categoryName.Trim())

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        success = True
                        MessageBox.Show("Category created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Failed to create category. No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As MySqlException
                ' Handle duplicate category name error (Error 1062) or other DB errors
                If ex.Number = 1062 Then
                    MessageBox.Show("A category with this name already exists for your account.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Database error: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try
        End Using

        Return success
    End Function
    Public Function CreateNewTransactionType(ByVal transactionName As String, ByVal transactionDescription As String) As Boolean
        ' 1. Input Validation for Name
        If String.IsNullOrWhiteSpace(transactionName) Then
            MessageBox.Show("Transaction Name cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If

        Dim success As Boolean = False
        ' 2. Updated SQL Query to target the transaction_types table
        Dim sqlQuery As String = "INSERT INTO transaction_types (transaction_type_name, transaction_type_description) VALUES (@TransactionName, @TransactionDescription);"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)

                    ' 3. Updated Parameters to match the table columns
                    cmd.Parameters.AddWithValue("@TransactionName", transactionName.Trim())
                    cmd.Parameters.AddWithValue("@TransactionDescription", transactionDescription.Trim()) ' Added description parameter

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        success = True
                        MessageBox.Show("Transaction Type created successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("Failed to create transaction type. No rows affected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    End If
                End Using
            Catch ex As MySqlException
                ' Handle unique constraint violation (transaction_type_name is UNIQUE)
                If ex.Number = 1062 Then
                    MessageBox.Show("A transaction type with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Database error: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try
        End Using

        Return success
    End Function


    Private Sub CreateCategoryBttn_Click(sender As Object, e As EventArgs) Handles CreateCategoryBttn.Click
        Dim newCategoryName As String = CategoryNameTxtBx.Text.Trim()

        If CreateNewCategory(currentUserID, newCategoryName) Then
            ' If creation was successful, refresh the list and clear the input box
            LoadCategoryList(currentUserID, CategoryDataGrid)
            CategoryNameTxtBx.Clear()
        End If
    End Sub

    Private Sub CategoryDataGrid_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles CategoryDataGrid.CellClick

        ' Check for a valid row index (not the header row)
        If e.RowIndex >= 0 AndAlso Not CategoryDataGrid.Rows(e.RowIndex).IsNewRow Then

            ' 1. Get the bound DataTable from the DataGridView's DataSource
            Dim dtCategories As DataTable = CType(CategoryDataGrid.DataSource, DataTable)

            If dtCategories IsNot Nothing Then

                ' 2. Get the specific DataRow corresponding to the clicked DGV row index
                '    This is the key step to access the 'category_id' which is NOT displayed.
                Dim selectedDataRow As DataRow = dtCategories.Rows(e.RowIndex)

                ' 3. Retrieve the Category ID and Name directly from the DataRow
                '    The ID is accessed by its column name in the DataTable ("category_id")
                editingCategoryID = CInt(selectedDataRow.Item("category_id"))

                ' The Name is retrieved from the visible column
                CategoryNameTxtBx.Text = selectedDataRow.Item("category_name").ToString()

                ' 4. Change Button State to Edit Mode
                CreateCategoryBttn.Visible = False
                UpdateCategoryBttn.Visible = True
                btnCancelEdit.Visible = True
                DeleteBttn.Visible = True
            Else

                MessageBox.Show("Error: Data source not found.", "Data Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        End If
    End Sub
    Private Sub ResetCategoryForm()
        editingCategoryID = 0
        CategoryNameTxtBx.Clear()
        UpdateCategoryBttn.Visible = False
        CreateCategoryBttn.Visible = True
        btnCancelEdit.Visible = False
        DeleteBttn.Visible = False
    End Sub

    Private Sub CategoryNameTxtBx_TextChanged(sender As Object, e As EventArgs) Handles CategoryNameTxtBx.TextChanged
        Dim newCategoryName As String = CategoryNameTxtBx.Text.Trim()

        If editingCategoryID > 0 AndAlso String.IsNullOrWhiteSpace(newCategoryName) Then

            ResetCategoryForm()
            Return
        End If

        If editingCategoryID = 0 Then

            If Not String.IsNullOrWhiteSpace(newCategoryName) Then
                CreateCategoryBttn.Visible = True
            Else
                CreateCategoryBttn.Visible = False
            End If
        End If
    End Sub

    Private Sub btnCancelEdit_Click(sender As Object, e As EventArgs) Handles btnCancelEdit.Click
        ResetCategoryForm()
    End Sub
    Public Function UpdateExistingCategory(ByVal categoryID As Integer, ByVal newCategoryName As String) As Boolean
        If categoryID = 0 Then Return False ' Safety check

        Dim success As Boolean = False
        Dim sqlQuery As String = "UPDATE categories SET category_name = @CategoryName WHERE category_id = @CategoryID AND user_id = @UserID;"

        Using conn As New MySqlConnection(connectionString) ' Assuming connectionString is accessible
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@CategoryName", newCategoryName.Trim())
                    cmd.Parameters.AddWithValue("@CategoryID", categoryID)
                    cmd.Parameters.AddWithValue("@UserID", currentUserID) ' IMPORTANT: Add UserID for security

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        success = True
                        MessageBox.Show("Category updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("No changes were made or category not found.", "Update Status", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As MySqlException
                If ex.Number = 1062 Then ' Duplicate entry
                    MessageBox.Show("A category with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Database error during update: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try
        End Using

        Return success
    End Function
    Public Function UpdateExistingTransactionType(ByVal typeID As Integer, ByVal newTypeName As String, ByVal newTypeDescription As String) As Boolean
        If typeID = 0 Then Return False ' Safety check

        Dim success As Boolean = False
        ' SQL is simpler as it doesn't need UserID filter
        Dim sqlQuery As String = "UPDATE transaction_types SET transaction_type_name = @TypeName, transaction_type_description = @TypeDescription WHERE transaction_type_id = @TypeID;"

        Using conn As New MySqlConnection(connectionString) ' Assuming connectionString is accessible
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    ' Parameters updated for the transaction_types table
                    cmd.Parameters.AddWithValue("@TypeName", newTypeName.Trim())
                    cmd.Parameters.AddWithValue("@TypeDescription", newTypeDescription.Trim())
                    cmd.Parameters.AddWithValue("@TypeID", typeID)

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
                    If rowsAffected > 0 Then
                        success = True
                        MessageBox.Show("Transaction Type updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    Else
                        MessageBox.Show("No changes were made or type not found.", "Update Status", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As MySqlException
                If ex.Number = 1062 Then ' Duplicate entry (transaction_type_name is UNIQUE)
                    MessageBox.Show("A transaction type with this name already exists.", "Duplicate Name", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Database error during update: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
            End Try
        End Using

        Return success
    End Function

    Private Sub UpdateCategoryBttn_Click(sender As Object, e As EventArgs) Handles UpdateCategoryBttn.Click
        Dim newCategoryName As String = CategoryNameTxtBx.Text.Trim()

        ' 1. Final Validation Check
        If editingCategoryID = 0 Then
            MessageBox.Show("No category selected for update.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ResetCategoryForm()
            Return
        End If

        If String.IsNullOrWhiteSpace(newCategoryName) Then
            MessageBox.Show("Category Name cannot be empty.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            CategoryNameTxtBx.Focus()
            Return
        End If

        ' 2. Execute Update
        If UpdateExistingCategory(editingCategoryID, newCategoryName) Then
            ' 3. Success: Refresh the list and reset the form to CREATE mode
            LoadCategoryList(currentUserID, CategoryDataGrid)

            ' Resetting the form clears the textbox and sets the buttons back to the default state
            ResetCategoryForm()
        End If
    End Sub

    Private Sub UserAccntBttn_Click(sender As Object, e As EventArgs) Handles UserAccntBttn.Click, UserAccLogo.Click, UserAccLbl.Click
        UserAcc.Show()
        Me.Hide()
    End Sub
    Private Sub DashboardBttn_Click(sender As Object, e As EventArgs) Handles DashboardLogo.Click, DashboardLbl.Click, DashboardBttn.Click
        UserDashboard.Show()
        Me.Hide()
    End Sub

    Private Sub TransactionBttn_Click(sender As Object, e As EventArgs) Handles TransactionsLogo.Click, TransactionsLbl.Click, TransactionBttn.Click
        Transactions.Show()
        Me.Hide()
    End Sub

    Private Sub DeleteBttn_Click(sender As Object, e As EventArgs) Handles DeleteBttn.Click
        If editingCategoryID = 0 Then
            MessageBox.Show("No category selected for deletion.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            ResetCategoryForm()
            Return
        End If

        ' 2. Confirmation Prompt
        Dim confirmResult As DialogResult = MessageBox.Show(
            "Are you sure you want to delete the selected category? This action is permanent and cannot be undone.",
            "Confirm Deletion",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning
        )

        If confirmResult = DialogResult.No Then
            Return ' User cancelled the deletion
        End If

        ' 3. Execute Delete Database Operation
        Dim sqlQuery As String = "DELETE FROM categories WHERE category_id = @CategoryID AND user_id = @UserID;"

        Using conn As New MySqlConnection(connectionString) ' Assuming connectionString is accessible
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@CategoryID", editingCategoryID)
                    cmd.Parameters.AddWithValue("@UserID", currentUserID) ' Security: Filter by current user

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        ' Success
                        MessageBox.Show("Category deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

                        ' 4. Refresh and Reset
                        LoadCategoryList(currentUserID, CategoryDataGrid) ' Refresh the list
                        ResetCategoryForm() ' Reset the form to CREATE mode
                    Else
                        ' Not found (shouldn't happen often if validation passed)
                        MessageBox.Show("Category not found or deletion failed. No rows were affected.", "Deletion Status", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    End If
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Database error during deletion: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub
End Class