Imports MySql.Data.MySqlClient

Module GlobalModule
    Public currentUser As String
    Public currentUserID As Integer
    Public expenseTypeId As Integer
    Public CurrentBudget As Decimal
    Public TotalExpenses As Decimal
    Public originalPanelColor As Color = Color.White
    Function GetTransactionTypeIdByName(typeName As String) As Integer
        Dim typeId As Integer = -1 ' Default value if not found

        ' SQL to find the ID based on the name
        Dim sql As String = "SELECT transaction_type_id FROM transaction_types WHERE transaction_type_name = @tName;"

        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(sql, conn)
                ' Parameterize the name to prevent SQL injection
                cmd.Parameters.AddWithValue("@tName", typeName)

                Try
                    conn.Open()

                    ' ExecuteScalar retrieves the value of the first column of the first row
                    Dim result As Object = cmd.ExecuteScalar()

                    If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                        typeId = Convert.ToInt32(result)
                    End If

                Catch ex As Exception
                    MessageBox.Show($"Error retrieving transaction type ID: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return typeId
    End Function

    Public Function GetCurrentBudget(ByVal userID As Integer) As Decimal
        Dim budgetBalance As Decimal = 0D
        Dim sqlQuery As String = "SELECT current_amount FROM budgets WHERE user_id = @UserID;"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@UserID", userID)

                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                        budgetBalance = CDec(result)
                    End If
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error fetching budget: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                ' budgetBalance remains 0D
            End Try
        End Using

        Return budgetBalance
    End Function

    Public Function GetTotalExpenses(ByVal userID As Integer, ByVal expenseId As Integer) As Decimal

        Dim totalExpenses As Decimal = 0D
        Dim sqlQuery As String = "SELECT SUM(amount) FROM transactions WHERE user_id = @UserID AND transaction_type_id = @ExpenseTypeID;"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    cmd.Parameters.AddWithValue("@ExpenseTypeID", expenseId)

                    Dim result As Object = cmd.ExecuteScalar()
                    ' SUM returns DBNull if no matching rows exist.
                    If result IsNot Nothing AndAlso Not DBNull.Value.Equals(result) Then
                        totalExpenses = CDec(result)
                    End If
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error calculating expenses: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                ' totalExpenses remains 0D
            End Try
        End Using

        Return totalExpenses
    End Function
    Public Sub LoadCategoryList(ByVal userID As Integer, ByVal dgv As DataGridView)
        Dim sqlQuery As String = "SELECT category_id, category_name FROM categories WHERE user_id = @UserID ORDER BY category_name;"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    dgv.AutoGenerateColumns = False

                    Dim da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)

                    ' Bind the DataTable to the DataGridView
                    dgv.DataSource = dt

                    ' Optional: Clean up column headers if needed
                    dgv.Columns("category_name").DataPropertyName = "category_name"

                End Using
            Catch ex As MySqlException
                MessageBox.Show("Error loading categories: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    Public Function GetUsernameByUserID(ByVal userID As Integer) As String
        Dim username As String = String.Empty
        Dim sqlQuery As String = "SELECT username FROM users WHERE user_id = @UserID"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(sqlQuery, conn)
                    cmd.Parameters.AddWithValue("@UserID", userID)

                    Dim result As Object = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        username = result.ToString()
                    End If
                End Using
            Catch ex As MySqlException
                MessageBox.Show("Database error loading user: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
        Return username
    End Function
    Public Function UpdateUserAccount(
    ByVal userID As Integer,
    ByVal newUsername As String,
    ByVal currentPass As String,
    ByVal newPass As String
) As Boolean


        Dim updateQuery As String = String.Empty

        ' 1. Determine which update to perform (Username only, Password only, or both)
        If String.IsNullOrWhiteSpace(newPass) Then
            ' Scenario A: Update Username ONLY (Password fields were left blank)
            ' We still need the current password to confirm user identity for ANY update.
            updateQuery = "UPDATE users SET username = @NewUsername WHERE user_id = @UserID AND password = @CurrentPassword"
        Else
            ' Scenario B: Update Username AND Password
            updateQuery = "UPDATE users SET username = @NewUsername, password = @NewPassword WHERE user_id = @UserID AND password = @CurrentPassword"
        End If

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()
                Using cmd As New MySqlCommand(updateQuery, conn)

                    cmd.Parameters.AddWithValue("@NewUsername", newUsername.Trim())
                    cmd.Parameters.AddWithValue("@CurrentPassword", currentPass) ' Used for WHERE clause verification
                    cmd.Parameters.AddWithValue("@UserID", userID)

                    If Not String.IsNullOrWhiteSpace(newPass) Then
                        cmd.Parameters.AddWithValue("@NewPassword", newPass)
                    End If

                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        Return True
                    Else
                        ' This usually means the password was incorrect or the username already exists (1062 error)
                        Return False
                    End If

                End Using
            Catch ex As MySqlException
                If ex.Number = 1062 Then ' Duplicate username
                    MessageBox.Show("The username '" & newUsername & "' is already taken.", "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Else
                    MessageBox.Show("Database error during update: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End If
                Return False
            End Try
        End Using
    End Function

    Public Function SaveCurrentBalance(ByVal userID As Integer, ByVal newAmount As Decimal) As Boolean
        ' Try to UPDATE first (if the budget already exists)
        Dim updateQuery As String = "UPDATE budgets SET current_amount = @Amount WHERE user_id = @UserID"
        Dim insertQuery As String = "INSERT INTO budgets (user_id, current_amount) VALUES (@UserID, @Amount)"

        Using conn As New MySqlConnection(connectionString)
            Try
                conn.Open()

                ' Try UPDATE
                Using cmd As New MySqlCommand(updateQuery, conn)
                    cmd.Parameters.AddWithValue("@Amount", newAmount)
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    Dim rowsAffected As Integer = cmd.ExecuteNonQuery()

                    If rowsAffected > 0 Then
                        Return True ' Update successful
                    End If
                End Using

                ' If UPDATE failed (rowsAffected = 0), the record likely doesn't exist, so INSERT
                Using cmd As New MySqlCommand(insertQuery, conn)
                    cmd.Parameters.AddWithValue("@Amount", newAmount)
                    cmd.Parameters.AddWithValue("@UserID", userID)
                    Return cmd.ExecuteNonQuery() > 0 ' Return true if insert successful
                End Using

            Catch ex As MySqlException
                MessageBox.Show("Database error during balance update: " & ex.Message, "DB Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return False
            End Try
        End Using
    End Function


End Module
