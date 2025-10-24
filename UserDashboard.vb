Imports System.Windows.Forms.DataVisualization.Charting
Imports Microsoft.VisualBasic.ApplicationServices
Imports MySql.Data.MySqlClient

Public Class UserDashboard
    Private originalLabelForeColor As Color

    'UI Logic
    Private Sub AdminDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load, MyBase.Activated
        expenseTypeId = GetTransactionTypeIdByName("Expense")
        LoadingFinancialData()
    End Sub

    Private Sub LoadingFinancialData()
        If expenseTypeId = -1 Then
            MessageBox.Show("Error: 'Expense' transaction type not found in the database. Total Expenses cannot be calculated.", "Configuration Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            CurrentBalanceLbl.Text = "P N/A"
            TotalExpencesLbl.Text = "P N/A"
            Return ' Exit the subroutine if configuration is bad
        End If

        Dim budgetBalance As Decimal = GetCurrentBudget(currentUserID)
        Dim totalExpenseAmount As Decimal = GetTotalExpenses(currentUserID, expenseTypeId)

        CurrentBalanceLbl.Text = "P " & budgetBalance.ToString("N2")
        TotalExpencesLbl.Text = "P " & totalExpenseAmount.ToString("N2")

        Log_outLogo.Image = My.Resources.log_out_green
        originalLabelForeColor = Log_outLbl.ForeColor

        ' *** FIX: Check if the ComboBox is empty before adding items ***
        If cboChartView.Items.Count = 0 Then
            cboChartView.Items.AddRange(New Object() {"Daily", "Weekly", "Monthly", "Yearly"})
        End If

        ' Only set the default selection if nothing is selected (prevents triggering chart update twice)
        If cboChartView.SelectedIndex = -1 Then
            ' You can choose to set a default view here, e.g., Monthly (index 2)
            ' cboChartView.SelectedIndex = 2 
        End If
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

    Public Enum ChartView
        Daily
        Weekly
        Monthly
        Yearly
    End Enum

    ''' <summary>
    ''' Updates the Chart control with aggregated expense data.
    ''' </summary>
    Private Sub UpdateExpenseChart(view As ChartView)
        ' 1. Determine the SQL query based on the selected view
        Dim sql As String
        Dim title As String = $"Expense Summary ({view.ToString()})"

        Select Case view
            Case ChartView.Daily
                ' Daily is already correct as the alias matches the expression
                sql = "SELECT DATE(created_at) AS Period, SUM(amount) AS TotalAmount FROM transactions WHERE transaction_type_id = @tId AND user_id = @uId GROUP BY Period ORDER BY Period;"

            Case ChartView.Weekly
                ' Group by the 'Period' alias to match the first SELECT expression
                sql = "SELECT CONCAT(YEAR(created_at), '-', WEEK(created_at, 1)) AS Period, SUM(amount) AS TotalAmount FROM transactions WHERE transaction_type_id = @tId AND user_id = @uId GROUP BY Period ORDER BY Period;"

            Case ChartView.Monthly
                ' Group by the 'Period' alias to match the first SELECT expression
                sql = "SELECT DATE_FORMAT(created_at, '%Y-%m') AS Period, SUM(amount) AS TotalAmount FROM transactions WHERE transaction_type_id = @tId AND user_id = @uId GROUP BY Period ORDER BY Period;"

            Case ChartView.Yearly
                ' Yearly is already correct as the alias matches the expression
                sql = "SELECT YEAR(created_at) AS Period, SUM(amount) AS TotalAmount FROM transactions WHERE transaction_type_id = @tId AND user_id = @uId GROUP BY Period ORDER BY Period;"

            Case Else
                Return
        End Select

        ' 2. Fetch data from MySQL
        Dim dt As DataTable = GetDataFromMySql(sql)

        ' 3. Configure and Draw the Chart
        expenseChart.Series.Clear()
        expenseChart.Titles.Clear()

        If dt.Rows.Count = 0 Then
            expenseChart.Titles.Add("No Expense Data Available")
            Return
        End If

        ' Create a new Series
        Dim series As New Series()
        series.Name = "Total Expenses"
        series.ChartType = SeriesChartType.Line

        series.MarkerStyle = MarkerStyle.Circle
        series.MarkerSize = 8

        ' Set axis labels to show data clearly
        With expenseChart.ChartAreas(0).AxisX

            .IsLabelAutoFit = True
            .LabelStyle.Angle = -45


            .IntervalAutoMode = IntervalAutoMode.VariableCount
            .Interval = 1
            .IntervalType = DateTimeIntervalType.Auto


            .Title = view.ToString()
        End With
        ' Bind the data
        series.XValueMember = "Period"        ' SQL column 1
        series.YValueMembers = "TotalAmount"  ' SQL column 2
        series.IsValueShownAsLabel = True     ' Show the value on top of the column

        expenseChart.Series.Add(series)
        expenseChart.DataSource = dt
        expenseChart.DataBind()

    End Sub
    Private Sub CboChartView_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboChartView.SelectedIndexChanged
        If cboChartView.SelectedItem Is Nothing Then
            Return
        End If
        ' *** END FIX ***

        Select Case cboChartView.SelectedItem.ToString()
            Case "Daily"
                UpdateExpenseChart(ChartView.Daily)
            Case "Weekly"
                UpdateExpenseChart(ChartView.Weekly)
            Case "Monthly"
                UpdateExpenseChart(ChartView.Monthly)
            Case "Yearly"
                UpdateExpenseChart(ChartView.Yearly)
        End Select
    End Sub

    Private Function GetDataFromMySql(sqlQuery As String) As DataTable
        Dim dt As New DataTable()

        Using conn As New MySqlConnection(connectionString)
            Using cmd As New MySqlCommand(sqlQuery, conn)
                cmd.Parameters.AddWithValue("@tId", expenseTypeId)
                cmd.Parameters.AddWithValue("@uId", currentUserID)
                Try
                    conn.Open()
                    Using adapter As New MySqlDataAdapter(cmd)
                        adapter.Fill(dt)
                    End Using
                Catch ex As Exception
                    MessageBox.Show($"Database Error: {ex.Message}", "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End Using
        End Using

        Return dt
    End Function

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

    Private Sub TransactionBttn_Click(sender As Object, e As EventArgs) Handles TransactionsLogo.Click, TransactionsLbl.Click, TransactionBttn.Click
        Transactions.Show()
        Me.Hide()
    End Sub
End Class