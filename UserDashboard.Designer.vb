<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class UserDashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(UserDashboard))
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Log_outBttn = New System.Windows.Forms.Panel()
        Me.Log_outLogo = New System.Windows.Forms.PictureBox()
        Me.Log_outLbl = New System.Windows.Forms.Label()
        Me.UserAccntBttn = New System.Windows.Forms.Panel()
        Me.UserAccLogo = New System.Windows.Forms.PictureBox()
        Me.UserAccLbl = New System.Windows.Forms.Label()
        Me.TransactionBttn = New System.Windows.Forms.Panel()
        Me.TransactionsLogo = New System.Windows.Forms.PictureBox()
        Me.TransactionsLbl = New System.Windows.Forms.Label()
        Me.CAndTtBttn = New System.Windows.Forms.Panel()
        Me.CategoriesLbl = New System.Windows.Forms.Label()
        Me.CAndTtLogo = New System.Windows.Forms.PictureBox()
        Me.DashboardBttn = New System.Windows.Forms.Panel()
        Me.DashboardLogo = New System.Windows.Forms.PictureBox()
        Me.DashboardLbl = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.WelcomeLbl = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.DashboardTableLayoutPanel = New System.Windows.Forms.Panel()
        Me.Panel7 = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.cboChartView = New System.Windows.Forms.ComboBox()
        Me.expenseChart = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Panel6 = New System.Windows.Forms.Panel()
        Me.TotalExpencesLbl = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Panel5 = New System.Windows.Forms.Panel()
        Me.CurrentBalanceLbl = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Panel3 = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.Log_outBttn.SuspendLayout()
        CType(Me.Log_outLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.UserAccntBttn.SuspendLayout()
        CType(Me.UserAccLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.TransactionBttn.SuspendLayout()
        CType(Me.TransactionsLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.CAndTtBttn.SuspendLayout()
        CType(Me.CAndTtLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DashboardBttn.SuspendLayout()
        CType(Me.DashboardLogo, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel2.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DashboardTableLayoutPanel.SuspendLayout()
        Me.Panel7.SuspendLayout()
        CType(Me.expenseChart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel4.SuspendLayout()
        Me.Panel6.SuspendLayout()
        Me.Panel5.SuspendLayout()
        Me.Panel3.SuspendLayout()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.BackColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(157, Byte), Integer))
        Me.TableLayoutPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.TableLayoutPanel1.ColumnCount = 2
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 80.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.Panel1, 0, 0)
        Me.TableLayoutPanel1.Controls.Add(Me.DashboardTableLayoutPanel, 1, 0)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 0)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 1
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100.0!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(935, 513)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.White
        Me.Panel1.Controls.Add(Me.Log_outBttn)
        Me.Panel1.Controls.Add(Me.UserAccntBttn)
        Me.Panel1.Controls.Add(Me.TransactionBttn)
        Me.Panel1.Controls.Add(Me.CAndTtBttn)
        Me.Panel1.Controls.Add(Me.DashboardBttn)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.WelcomeLbl)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Location = New System.Drawing.Point(3, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(181, 507)
        Me.Panel1.TabIndex = 0
        '
        'Log_outBttn
        '
        Me.Log_outBttn.BackColor = System.Drawing.Color.White
        Me.Log_outBttn.Controls.Add(Me.Log_outLogo)
        Me.Log_outBttn.Controls.Add(Me.Log_outLbl)
        Me.Log_outBttn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Log_outBttn.Location = New System.Drawing.Point(3, 465)
        Me.Log_outBttn.Name = "Log_outBttn"
        Me.Log_outBttn.Size = New System.Drawing.Size(175, 39)
        Me.Log_outBttn.TabIndex = 15
        '
        'Log_outLogo
        '
        Me.Log_outLogo.Image = CType(resources.GetObject("Log_outLogo.Image"), System.Drawing.Image)
        Me.Log_outLogo.Location = New System.Drawing.Point(3, 3)
        Me.Log_outLogo.Name = "Log_outLogo"
        Me.Log_outLogo.Size = New System.Drawing.Size(34, 33)
        Me.Log_outLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.Log_outLogo.TabIndex = 16
        Me.Log_outLogo.TabStop = False
        '
        'Log_outLbl
        '
        Me.Log_outLbl.AutoSize = True
        Me.Log_outLbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Log_outLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Log_outLbl.Location = New System.Drawing.Point(57, 10)
        Me.Log_outLbl.Name = "Log_outLbl"
        Me.Log_outLbl.Size = New System.Drawing.Size(82, 19)
        Me.Log_outLbl.TabIndex = 0
        Me.Log_outLbl.Text = "LOG-OUT"
        Me.Log_outLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'UserAccntBttn
        '
        Me.UserAccntBttn.Controls.Add(Me.UserAccLogo)
        Me.UserAccntBttn.Controls.Add(Me.UserAccLbl)
        Me.UserAccntBttn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.UserAccntBttn.Location = New System.Drawing.Point(3, 273)
        Me.UserAccntBttn.Name = "UserAccntBttn"
        Me.UserAccntBttn.Size = New System.Drawing.Size(175, 39)
        Me.UserAccntBttn.TabIndex = 14
        '
        'UserAccLogo
        '
        Me.UserAccLogo.Image = Global.Expense_Tracker.My.Resources.Resources.user_accnt_green
        Me.UserAccLogo.Location = New System.Drawing.Point(3, 3)
        Me.UserAccLogo.Name = "UserAccLogo"
        Me.UserAccLogo.Size = New System.Drawing.Size(34, 33)
        Me.UserAccLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.UserAccLogo.TabIndex = 19
        Me.UserAccLogo.TabStop = False
        '
        'UserAccLbl
        '
        Me.UserAccLbl.AutoSize = True
        Me.UserAccLbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UserAccLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.UserAccLbl.Location = New System.Drawing.Point(50, 10)
        Me.UserAccLbl.Name = "UserAccLbl"
        Me.UserAccLbl.Size = New System.Drawing.Size(112, 19)
        Me.UserAccLbl.TabIndex = 0
        Me.UserAccLbl.Text = "User Account"
        '
        'TransactionBttn
        '
        Me.TransactionBttn.Controls.Add(Me.TransactionsLogo)
        Me.TransactionBttn.Controls.Add(Me.TransactionsLbl)
        Me.TransactionBttn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.TransactionBttn.Location = New System.Drawing.Point(3, 183)
        Me.TransactionBttn.Name = "TransactionBttn"
        Me.TransactionBttn.Size = New System.Drawing.Size(175, 39)
        Me.TransactionBttn.TabIndex = 13
        '
        'TransactionsLogo
        '
        Me.TransactionsLogo.Image = Global.Expense_Tracker.My.Resources.Resources.transaction_green
        Me.TransactionsLogo.Location = New System.Drawing.Point(3, 3)
        Me.TransactionsLogo.Name = "TransactionsLogo"
        Me.TransactionsLogo.Size = New System.Drawing.Size(34, 33)
        Me.TransactionsLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.TransactionsLogo.TabIndex = 19
        Me.TransactionsLogo.TabStop = False
        '
        'TransactionsLbl
        '
        Me.TransactionsLbl.AutoSize = True
        Me.TransactionsLbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TransactionsLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.TransactionsLbl.Location = New System.Drawing.Point(50, 10)
        Me.TransactionsLbl.Name = "TransactionsLbl"
        Me.TransactionsLbl.Size = New System.Drawing.Size(108, 19)
        Me.TransactionsLbl.TabIndex = 0
        Me.TransactionsLbl.Text = "Transactions"
        '
        'CAndTtBttn
        '
        Me.CAndTtBttn.Controls.Add(Me.CategoriesLbl)
        Me.CAndTtBttn.Controls.Add(Me.CAndTtLogo)
        Me.CAndTtBttn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.CAndTtBttn.Location = New System.Drawing.Point(3, 228)
        Me.CAndTtBttn.Name = "CAndTtBttn"
        Me.CAndTtBttn.Size = New System.Drawing.Size(175, 39)
        Me.CAndTtBttn.TabIndex = 12
        '
        'CategoriesLbl
        '
        Me.CategoriesLbl.AutoSize = True
        Me.CategoriesLbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CategoriesLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.CategoriesLbl.Location = New System.Drawing.Point(50, 10)
        Me.CategoriesLbl.Name = "CategoriesLbl"
        Me.CategoriesLbl.Size = New System.Drawing.Size(92, 19)
        Me.CategoriesLbl.TabIndex = 19
        Me.CategoriesLbl.Text = "Categories"
        '
        'CAndTtLogo
        '
        Me.CAndTtLogo.Image = Global.Expense_Tracker.My.Resources.Resources.category_green
        Me.CAndTtLogo.Location = New System.Drawing.Point(3, 3)
        Me.CAndTtLogo.Name = "CAndTtLogo"
        Me.CAndTtLogo.Size = New System.Drawing.Size(34, 33)
        Me.CAndTtLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.CAndTtLogo.TabIndex = 18
        Me.CAndTtLogo.TabStop = False
        '
        'DashboardBttn
        '
        Me.DashboardBttn.BackColor = System.Drawing.Color.LightGray
        Me.DashboardBttn.Controls.Add(Me.DashboardLogo)
        Me.DashboardBttn.Controls.Add(Me.DashboardLbl)
        Me.DashboardBttn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.DashboardBttn.Location = New System.Drawing.Point(3, 138)
        Me.DashboardBttn.Name = "DashboardBttn"
        Me.DashboardBttn.Size = New System.Drawing.Size(175, 39)
        Me.DashboardBttn.TabIndex = 10
        '
        'DashboardLogo
        '
        Me.DashboardLogo.Image = CType(resources.GetObject("DashboardLogo.Image"), System.Drawing.Image)
        Me.DashboardLogo.Location = New System.Drawing.Point(3, 3)
        Me.DashboardLogo.Name = "DashboardLogo"
        Me.DashboardLogo.Size = New System.Drawing.Size(34, 33)
        Me.DashboardLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.DashboardLogo.TabIndex = 17
        Me.DashboardLogo.TabStop = False
        '
        'DashboardLbl
        '
        Me.DashboardLbl.AutoSize = True
        Me.DashboardLbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DashboardLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.DashboardLbl.Location = New System.Drawing.Point(50, 10)
        Me.DashboardLbl.Name = "DashboardLbl"
        Me.DashboardLbl.Size = New System.Drawing.Size(94, 19)
        Me.DashboardLbl.TabIndex = 0
        Me.DashboardLbl.Text = "Dashboard"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(7, 95)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(169, 13)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "___________________________"
        '
        'WelcomeLbl
        '
        Me.WelcomeLbl.AutoSize = True
        Me.WelcomeLbl.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.WelcomeLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(157, Byte), Integer))
        Me.WelcomeLbl.Location = New System.Drawing.Point(11, 119)
        Me.WelcomeLbl.Name = "WelcomeLbl"
        Me.WelcomeLbl.Size = New System.Drawing.Size(129, 16)
        Me.WelcomeLbl.TabIndex = 2
        Me.WelcomeLbl.Text = "Welcome, Username"
        '
        'Panel2
        '
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Label1)
        Me.Panel2.Controls.Add(Me.PictureBox1)
        Me.Panel2.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel2.Location = New System.Drawing.Point(0, 0)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(181, 107)
        Me.Panel2.TabIndex = 1
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial Black", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(157, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(99, 67)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(65, 18)
        Me.Label3.TabIndex = 3
        Me.Label3.Text = "SYSTEM"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial Black", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(157, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(99, 45)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(77, 18)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "TRACKER"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial Black", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(44, Byte), Integer), CType(CType(191, Byte), Integer), CType(CType(157, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(99, 23)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(74, 18)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "EXPENSE"
        '
        'PictureBox1
        '
        Me.PictureBox1.Dock = System.Windows.Forms.DockStyle.Left
        Me.PictureBox1.Image = Global.Expense_Tracker.My.Resources.Resources.ETLogo
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(93, 107)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 0
        Me.PictureBox1.TabStop = False
        '
        'DashboardTableLayoutPanel
        '
        Me.DashboardTableLayoutPanel.BackColor = System.Drawing.Color.White
        Me.DashboardTableLayoutPanel.Controls.Add(Me.Panel7)
        Me.DashboardTableLayoutPanel.Controls.Add(Me.Panel4)
        Me.DashboardTableLayoutPanel.Controls.Add(Me.Panel3)
        Me.DashboardTableLayoutPanel.Location = New System.Drawing.Point(190, 3)
        Me.DashboardTableLayoutPanel.Name = "DashboardTableLayoutPanel"
        Me.DashboardTableLayoutPanel.Size = New System.Drawing.Size(742, 507)
        Me.DashboardTableLayoutPanel.TabIndex = 1
        '
        'Panel7
        '
        Me.Panel7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel7.Controls.Add(Me.Label10)
        Me.Panel7.Controls.Add(Me.Label9)
        Me.Panel7.Controls.Add(Me.cboChartView)
        Me.Panel7.Controls.Add(Me.expenseChart)
        Me.Panel7.Location = New System.Drawing.Point(7, 263)
        Me.Panel7.Name = "Panel7"
        Me.Panel7.Size = New System.Drawing.Size(726, 235)
        Me.Panel7.TabIndex = 2
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(243, 9)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(204, 22)
        Me.Label10.TabIndex = 4
        Me.Label10.Text = "EXPENSE SUMMARY"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(441, 53)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(67, 18)
        Me.Label9.TabIndex = 2
        Me.Label9.Text = "View by:"
        '
        'cboChartView
        '
        Me.cboChartView.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboChartView.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cboChartView.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.cboChartView.FormattingEnabled = True
        Me.cboChartView.Location = New System.Drawing.Point(441, 74)
        Me.cboChartView.Name = "cboChartView"
        Me.cboChartView.Size = New System.Drawing.Size(151, 26)
        Me.cboChartView.TabIndex = 1
        '
        'expenseChart
        '
        ChartArea1.Name = "ChartArea1"
        Me.expenseChart.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.expenseChart.Legends.Add(Legend1)
        Me.expenseChart.Location = New System.Drawing.Point(24, 42)
        Me.expenseChart.Name = "expenseChart"
        Me.expenseChart.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.DateTime
        Me.expenseChart.Series.Add(Series1)
        Me.expenseChart.Size = New System.Drawing.Size(390, 182)
        Me.expenseChart.TabIndex = 0
        Me.expenseChart.Text = "Chart1"
        '
        'Panel4
        '
        Me.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel4.Controls.Add(Me.Label6)
        Me.Panel4.Controls.Add(Me.Panel6)
        Me.Panel4.Controls.Add(Me.Panel5)
        Me.Panel4.Location = New System.Drawing.Point(7, 45)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(726, 212)
        Me.Panel4.TabIndex = 1
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(274, 13)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(173, 22)
        Me.Label6.TabIndex = 3
        Me.Label6.Text = "BUDGET STATUS"
        '
        'Panel6
        '
        Me.Panel6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel6.Controls.Add(Me.TotalExpencesLbl)
        Me.Panel6.Controls.Add(Me.Label8)
        Me.Panel6.Location = New System.Drawing.Point(442, 68)
        Me.Panel6.Name = "Panel6"
        Me.Panel6.Size = New System.Drawing.Size(200, 100)
        Me.Panel6.TabIndex = 2
        '
        'TotalExpencesLbl
        '
        Me.TotalExpencesLbl.AutoSize = True
        Me.TotalExpencesLbl.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TotalExpencesLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.TotalExpencesLbl.Location = New System.Drawing.Point(44, 22)
        Me.TotalExpencesLbl.Name = "TotalExpencesLbl"
        Me.TotalExpencesLbl.Size = New System.Drawing.Size(126, 24)
        Me.TotalExpencesLbl.TabIndex = 2
        Me.TotalExpencesLbl.Text = "P 0,000,000"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(45, 73)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(113, 18)
        Me.Label8.TabIndex = 1
        Me.Label8.Text = "Total Expences"
        '
        'Panel5
        '
        Me.Panel5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel5.Controls.Add(Me.CurrentBalanceLbl)
        Me.Panel5.Controls.Add(Me.Label7)
        Me.Panel5.Location = New System.Drawing.Point(84, 68)
        Me.Panel5.Name = "Panel5"
        Me.Panel5.Size = New System.Drawing.Size(200, 100)
        Me.Panel5.TabIndex = 1
        '
        'CurrentBalanceLbl
        '
        Me.CurrentBalanceLbl.AutoSize = True
        Me.CurrentBalanceLbl.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.CurrentBalanceLbl.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.CurrentBalanceLbl.Location = New System.Drawing.Point(39, 22)
        Me.CurrentBalanceLbl.Name = "CurrentBalanceLbl"
        Me.CurrentBalanceLbl.Size = New System.Drawing.Size(126, 24)
        Me.CurrentBalanceLbl.TabIndex = 1
        Me.CurrentBalanceLbl.Text = "P 0,000,000"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(40, 73)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(120, 18)
        Me.Label7.TabIndex = 0
        Me.Label7.Text = "Current Balance"
        '
        'Panel3
        '
        Me.Panel3.Controls.Add(Me.Label5)
        Me.Panel3.Dock = System.Windows.Forms.DockStyle.Top
        Me.Panel3.Location = New System.Drawing.Point(0, 0)
        Me.Panel3.Name = "Panel3"
        Me.Panel3.Size = New System.Drawing.Size(742, 41)
        Me.Panel3.TabIndex = 0
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(3, 7)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(121, 24)
        Me.Label5.TabIndex = 1
        Me.Label5.Text = "Dashboard"
        '
        'UserDashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(935, 513)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "UserDashboard"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Expense Tracker"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Log_outBttn.ResumeLayout(False)
        Me.Log_outBttn.PerformLayout()
        CType(Me.Log_outLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.UserAccntBttn.ResumeLayout(False)
        Me.UserAccntBttn.PerformLayout()
        CType(Me.UserAccLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.TransactionBttn.ResumeLayout(False)
        Me.TransactionBttn.PerformLayout()
        CType(Me.TransactionsLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.CAndTtBttn.ResumeLayout(False)
        Me.CAndTtBttn.PerformLayout()
        CType(Me.CAndTtLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DashboardBttn.ResumeLayout(False)
        Me.DashboardBttn.PerformLayout()
        CType(Me.DashboardLogo, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DashboardTableLayoutPanel.ResumeLayout(False)
        Me.Panel7.ResumeLayout(False)
        Me.Panel7.PerformLayout()
        CType(Me.expenseChart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel4.ResumeLayout(False)
        Me.Panel4.PerformLayout()
        Me.Panel6.ResumeLayout(False)
        Me.Panel6.PerformLayout()
        Me.Panel5.ResumeLayout(False)
        Me.Panel5.PerformLayout()
        Me.Panel3.ResumeLayout(False)
        Me.Panel3.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents WelcomeLbl As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents DashboardTableLayoutPanel As Panel
    Friend WithEvents DashboardBttn As Panel
    Friend WithEvents DashboardLbl As Label
    Friend WithEvents UserAccntBttn As Panel
    Friend WithEvents UserAccLbl As Label
    Friend WithEvents TransactionBttn As Panel
    Friend WithEvents TransactionsLbl As Label
    Friend WithEvents Log_outBttn As Panel
    Friend WithEvents Log_outLogo As PictureBox
    Friend WithEvents Log_outLbl As Label
    Friend WithEvents DashboardLogo As PictureBox
    Friend WithEvents UserAccLogo As PictureBox
    Friend WithEvents TransactionsLogo As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Panel3 As Panel
    Friend WithEvents Label5 As Label
    Friend WithEvents Panel4 As Panel
    Friend WithEvents Panel6 As Panel
    Friend WithEvents Panel5 As Panel
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents TotalExpencesLbl As Label
    Friend WithEvents CurrentBalanceLbl As Label
    Friend WithEvents Panel7 As Panel
    Friend WithEvents expenseChart As DataVisualization.Charting.Chart
    Friend WithEvents cboChartView As ComboBox
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents CAndTtBttn As Panel
    Friend WithEvents CategoriesLbl As Label
    Friend WithEvents CAndTtLogo As PictureBox
End Class
