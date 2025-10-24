<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Sign_in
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Sign_in))
        Me.TableLayoutPanel1 = New System.Windows.Forms.TableLayoutPanel()
        Me.RoundedPanel1 = New Expense_Tracker.RoundedPanel()
        Me.ErrorLbl = New System.Windows.Forms.Label()
        Me.Sign_upLbl = New System.Windows.Forms.Label()
        Me.ShowPasswordIcon = New System.Windows.Forms.PictureBox()
        Me.LoginBttn = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.PictureBox1 = New System.Windows.Forms.PictureBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.PasswordIcon = New System.Windows.Forms.PictureBox()
        Me.UsernameIcon = New System.Windows.Forms.PictureBox()
        Me.PasswordTxtBx = New System.Windows.Forms.TextBox()
        Me.UsernameTxtBx = New System.Windows.Forms.TextBox()
        Me.TableLayoutPanel1.SuspendLayout()
        Me.RoundedPanel1.SuspendLayout()
        CType(Me.ShowPasswordIcon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PasswordIcon, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UsernameIcon, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'TableLayoutPanel1
        '
        Me.TableLayoutPanel1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TableLayoutPanel1.BackgroundImage = Global.Expense_Tracker.My.Resources.Resources.background
        Me.TableLayoutPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.TableLayoutPanel1.ColumnCount = 3
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle())
        Me.TableLayoutPanel1.ColumnStyles.Add(New System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50.0!))
        Me.TableLayoutPanel1.Controls.Add(Me.RoundedPanel1, 1, 1)
        Me.TableLayoutPanel1.Location = New System.Drawing.Point(0, 1)
        Me.TableLayoutPanel1.Name = "TableLayoutPanel1"
        Me.TableLayoutPanel1.RowCount = 3
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46.39175!))
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle())
        Me.TableLayoutPanel1.RowStyles.Add(New System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 53.60825!))
        Me.TableLayoutPanel1.Size = New System.Drawing.Size(800, 450)
        Me.TableLayoutPanel1.TabIndex = 0
        '
        'RoundedPanel1
        '
        Me.RoundedPanel1.Anchor = System.Windows.Forms.AnchorStyles.None
        Me.RoundedPanel1.Controls.Add(Me.ErrorLbl)
        Me.RoundedPanel1.Controls.Add(Me.Sign_upLbl)
        Me.RoundedPanel1.Controls.Add(Me.ShowPasswordIcon)
        Me.RoundedPanel1.Controls.Add(Me.LoginBttn)
        Me.RoundedPanel1.Controls.Add(Me.Label1)
        Me.RoundedPanel1.Controls.Add(Me.PictureBox1)
        Me.RoundedPanel1.Controls.Add(Me.Label2)
        Me.RoundedPanel1.Controls.Add(Me.PasswordIcon)
        Me.RoundedPanel1.Controls.Add(Me.UsernameIcon)
        Me.RoundedPanel1.Controls.Add(Me.PasswordTxtBx)
        Me.RoundedPanel1.Controls.Add(Me.UsernameTxtBx)
        Me.RoundedPanel1.CornerRadius = 10
        Me.RoundedPanel1.Location = New System.Drawing.Point(180, 39)
        Me.RoundedPanel1.Name = "RoundedPanel1"
        Me.RoundedPanel1.Size = New System.Drawing.Size(440, 365)
        Me.RoundedPanel1.TabIndex = 0
        '
        'ErrorLbl
        '
        Me.ErrorLbl.AutoSize = True
        Me.ErrorLbl.Font = New System.Drawing.Font("Arial", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ErrorLbl.ForeColor = System.Drawing.Color.Firebrick
        Me.ErrorLbl.Location = New System.Drawing.Point(129, 272)
        Me.ErrorLbl.Name = "ErrorLbl"
        Me.ErrorLbl.Size = New System.Drawing.Size(168, 14)
        Me.ErrorLbl.TabIndex = 12
        Me.ErrorLbl.Text = "Incorrect Username or Password"
        Me.ErrorLbl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.ErrorLbl.Visible = False
        '
        'Sign_upLbl
        '
        Me.Sign_upLbl.AutoSize = True
        Me.Sign_upLbl.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Sign_upLbl.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sign_upLbl.Location = New System.Drawing.Point(111, 332)
        Me.Sign_upLbl.Name = "Sign_upLbl"
        Me.Sign_upLbl.Size = New System.Drawing.Size(227, 18)
        Me.Sign_upLbl.TabIndex = 11
        Me.Sign_upLbl.Text = "Don't have an account? Sign-up"
        '
        'ShowPasswordIcon
        '
        Me.ShowPasswordIcon.BackColor = System.Drawing.Color.White
        Me.ShowPasswordIcon.Cursor = System.Windows.Forms.Cursors.Hand
        Me.ShowPasswordIcon.Image = Global.Expense_Tracker.My.Resources.Resources.unhide
        Me.ShowPasswordIcon.Location = New System.Drawing.Point(284, 230)
        Me.ShowPasswordIcon.Name = "ShowPasswordIcon"
        Me.ShowPasswordIcon.Size = New System.Drawing.Size(31, 30)
        Me.ShowPasswordIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.ShowPasswordIcon.TabIndex = 10
        Me.ShowPasswordIcon.TabStop = False
        '
        'LoginBttn
        '
        Me.LoginBttn.BackColor = System.Drawing.Color.FromArgb(CType(CType(4, Byte), Integer), CType(CType(100, Byte), Integer), CType(CType(74, Byte), Integer))
        Me.LoginBttn.Cursor = System.Windows.Forms.Cursors.Hand
        Me.LoginBttn.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LoginBttn.ForeColor = System.Drawing.Color.White
        Me.LoginBttn.Location = New System.Drawing.Point(168, 289)
        Me.LoginBttn.Name = "LoginBttn"
        Me.LoginBttn.Size = New System.Drawing.Size(95, 30)
        Me.LoginBttn.TabIndex = 9
        Me.LoginBttn.Text = "LOGIN"
        Me.LoginBttn.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(96, 93)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(242, 22)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "Expense Tracker System"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.Expense_Tracker.My.Resources.Resources.ETLogo
        Me.PictureBox1.Location = New System.Drawing.Point(180, 18)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(72, 72)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom
        Me.PictureBox1.TabIndex = 7
        Me.PictureBox1.TabStop = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ButtonShadow
        Me.Label2.Location = New System.Drawing.Point(153, 115)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(122, 20)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Login your account"
        '
        'PasswordIcon
        '
        Me.PasswordIcon.BackColor = System.Drawing.Color.White
        Me.PasswordIcon.Image = Global.Expense_Tracker.My.Resources.Resources.Gemini_Generated_Image_juc2rjuc2rjuc2rj_removebg_preview
        Me.PasswordIcon.Location = New System.Drawing.Point(117, 230)
        Me.PasswordIcon.Name = "PasswordIcon"
        Me.PasswordIcon.Size = New System.Drawing.Size(31, 30)
        Me.PasswordIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PasswordIcon.TabIndex = 5
        Me.PasswordIcon.TabStop = False
        '
        'UsernameIcon
        '
        Me.UsernameIcon.BackColor = System.Drawing.Color.White
        Me.UsernameIcon.Image = Global.Expense_Tracker.My.Resources.Resources.user_icon
        Me.UsernameIcon.Location = New System.Drawing.Point(117, 165)
        Me.UsernameIcon.Name = "UsernameIcon"
        Me.UsernameIcon.Size = New System.Drawing.Size(31, 30)
        Me.UsernameIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.UsernameIcon.TabIndex = 4
        Me.UsernameIcon.TabStop = False
        '
        'PasswordTxtBx
        '
        Me.PasswordTxtBx.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.PasswordTxtBx.Location = New System.Drawing.Point(117, 229)
        Me.PasswordTxtBx.Name = "PasswordTxtBx"
        Me.PasswordTxtBx.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTxtBx.Size = New System.Drawing.Size(198, 32)
        Me.PasswordTxtBx.TabIndex = 2
        '
        'UsernameTxtBx
        '
        Me.UsernameTxtBx.Font = New System.Drawing.Font("Arial", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.UsernameTxtBx.Location = New System.Drawing.Point(117, 164)
        Me.UsernameTxtBx.Name = "UsernameTxtBx"
        Me.UsernameTxtBx.Size = New System.Drawing.Size(198, 32)
        Me.UsernameTxtBx.TabIndex = 1
        '
        'Sign_in
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.TableLayoutPanel1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.Name = "Sign_in"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Expense Tracker"
        Me.TableLayoutPanel1.ResumeLayout(False)
        Me.RoundedPanel1.ResumeLayout(False)
        Me.RoundedPanel1.PerformLayout()
        CType(Me.ShowPasswordIcon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PasswordIcon, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UsernameIcon, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents TableLayoutPanel1 As TableLayoutPanel
    Friend WithEvents RoundedPanel1 As RoundedPanel
    Friend WithEvents PasswordTxtBx As TextBox
    Friend WithEvents UsernameTxtBx As TextBox
    Friend WithEvents UsernameIcon As PictureBox
    Friend WithEvents PasswordIcon As PictureBox
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents LoginBttn As Button
    Friend WithEvents ShowPasswordIcon As PictureBox
    Friend WithEvents Sign_upLbl As Label
    Friend WithEvents ErrorLbl As Label
End Class
