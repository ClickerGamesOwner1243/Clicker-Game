<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblCookieAmt = New System.Windows.Forms.Label()
        Me.btnReset = New System.Windows.Forms.Button()
        Me.btnGrandma = New System.Windows.Forms.Button()
        Me.lblGrandmaAmt = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.lblHandAmt = New System.Windows.Forms.Label()
        Me.btnHand = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtCheat = New System.Windows.Forms.TextBox()
        Me.btnSubCheat = New System.Windows.Forms.Button()
        Me.BtnStats = New System.Windows.Forms.Button()
        Me.lblStats = New System.Windows.Forms.Label()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.tmrSpin = New System.Windows.Forms.Timer(Me.components)
        Me.btnInfo = New System.Windows.Forms.Button()
        Me.lblCredits = New System.Windows.Forms.Label()
        Me.btnClick = New System.Windows.Forms.Button()
        Me.startBackround = New System.Windows.Forms.Button()
        Me.StartLabel = New System.Windows.Forms.Label()
        Me.StartButton = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!)
        Me.Label1.Location = New System.Drawing.Point(32, 62)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(112, 29)
        Me.Label1.TabIndex = 1
        Me.Label1.Text = "Cookies:"
        '
        'lblCookieAmt
        '
        Me.lblCookieAmt.AutoSize = True
        Me.lblCookieAmt.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.0!)
        Me.lblCookieAmt.Location = New System.Drawing.Point(149, 63)
        Me.lblCookieAmt.Name = "lblCookieAmt"
        Me.lblCookieAmt.Size = New System.Drawing.Size(27, 29)
        Me.lblCookieAmt.TabIndex = 2
        Me.lblCookieAmt.Text = "0"
        '
        'btnReset
        '
        Me.btnReset.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnReset.Location = New System.Drawing.Point(12, 415)
        Me.btnReset.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnReset.Name = "btnReset"
        Me.btnReset.Size = New System.Drawing.Size(75, 23)
        Me.btnReset.TabIndex = 3
        Me.btnReset.Text = "Reset"
        Me.btnReset.UseVisualStyleBackColor = True
        '
        'btnGrandma
        '
        Me.btnGrandma.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnGrandma.Enabled = False
        Me.btnGrandma.Location = New System.Drawing.Point(615, 176)
        Me.btnGrandma.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnGrandma.Name = "btnGrandma"
        Me.btnGrandma.Size = New System.Drawing.Size(171, 43)
        Me.btnGrandma.TabIndex = 4
        Me.btnGrandma.Text = "Grandmas - 100c"
        Me.btnGrandma.UseVisualStyleBackColor = True
        '
        'lblGrandmaAmt
        '
        Me.lblGrandmaAmt.AutoSize = True
        Me.lblGrandmaAmt.Location = New System.Drawing.Point(571, 190)
        Me.lblGrandmaAmt.Name = "lblGrandmaAmt"
        Me.lblGrandmaAmt.Size = New System.Drawing.Size(14, 16)
        Me.lblGrandmaAmt.TabIndex = 5
        Me.lblGrandmaAmt.Text = "0"
        '
        'Label2
        '
        Me.Label2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label2.Location = New System.Drawing.Point(615, 222)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(171, 44)
        Me.Label2.TabIndex = 6
        Me.Label2.Text = "Gives 1 more cookies each click"
        '
        'Label3
        '
        Me.Label3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label3.Location = New System.Drawing.Point(615, 95)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(171, 44)
        Me.Label3.TabIndex = 9
        Me.Label3.Text = "Gives .1 more cookies each click"
        '
        'lblHandAmt
        '
        Me.lblHandAmt.AutoSize = True
        Me.lblHandAmt.Location = New System.Drawing.Point(571, 62)
        Me.lblHandAmt.Name = "lblHandAmt"
        Me.lblHandAmt.Size = New System.Drawing.Size(14, 16)
        Me.lblHandAmt.TabIndex = 8
        Me.lblHandAmt.Text = "0"
        '
        'btnHand
        '
        Me.btnHand.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnHand.Enabled = False
        Me.btnHand.Location = New System.Drawing.Point(615, 49)
        Me.btnHand.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnHand.Name = "btnHand"
        Me.btnHand.Size = New System.Drawing.Size(171, 43)
        Me.btnHand.TabIndex = 7
        Me.btnHand.Text = "Hand - 20c"
        Me.btnHand.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.Location = New System.Drawing.Point(511, 305)
        Me.Button1.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(125, 43)
        Me.Button1.TabIndex = 10
        Me.Button1.Text = "Sell 1 grandma"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button2.Location = New System.Drawing.Point(643, 305)
        Me.Button2.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(125, 43)
        Me.Button2.TabIndex = 11
        Me.Button2.Text = "Sell 1 hand"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button3.Location = New System.Drawing.Point(512, 354)
        Me.Button3.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(125, 43)
        Me.Button3.TabIndex = 12
        Me.Button3.Text = "Sell All Grandmas"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'Button4
        '
        Me.Button4.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button4.Location = New System.Drawing.Point(643, 354)
        Me.Button4.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(125, 43)
        Me.Button4.TabIndex = 13
        Me.Button4.Text = "Sell All Hands"
        Me.Button4.UseVisualStyleBackColor = True
        '
        'Button5
        '
        Me.Button5.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button5.Location = New System.Drawing.Point(512, 405)
        Me.Button5.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(253, 33)
        Me.Button5.TabIndex = 14
        Me.Button5.Text = "Sell Everything"
        Me.Button5.UseVisualStyleBackColor = True
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(137, 398)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(85, 16)
        Me.Label4.TabIndex = 15
        Me.Label4.Text = "Secret Code:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(581, 286)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(128, 16)
        Me.Label5.TabIndex = 16
        Me.Label5.Text = "Sell for half their cost"
        '
        'txtCheat
        '
        Me.txtCheat.Location = New System.Drawing.Point(140, 416)
        Me.txtCheat.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.txtCheat.Name = "txtCheat"
        Me.txtCheat.Size = New System.Drawing.Size(100, 22)
        Me.txtCheat.TabIndex = 17
        '
        'btnSubCheat
        '
        Me.btnSubCheat.Location = New System.Drawing.Point(246, 415)
        Me.btnSubCheat.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnSubCheat.Name = "btnSubCheat"
        Me.btnSubCheat.Size = New System.Drawing.Size(75, 23)
        Me.btnSubCheat.TabIndex = 18
        Me.btnSubCheat.Text = "Submit"
        Me.btnSubCheat.UseVisualStyleBackColor = True
        '
        'BtnStats
        '
        Me.BtnStats.Location = New System.Drawing.Point(13, 12)
        Me.BtnStats.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.BtnStats.Name = "BtnStats"
        Me.BtnStats.Size = New System.Drawing.Size(75, 23)
        Me.BtnStats.TabIndex = 19
        Me.BtnStats.Text = "Stats"
        Me.BtnStats.UseVisualStyleBackColor = True
        '
        'lblStats
        '
        Me.lblStats.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.lblStats.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.lblStats.Location = New System.Drawing.Point(93, 37)
        Me.lblStats.Name = "lblStats"
        Me.lblStats.Size = New System.Drawing.Size(437, 365)
        Me.lblStats.TabIndex = 20
        Me.lblStats.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.lblStats.Visible = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.SystemColors.Control
        Me.Button6.CausesValidation = False
        Me.Button6.Location = New System.Drawing.Point(-3, -5)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(808, 461)
        Me.Button6.TabIndex = 23
        Me.Button6.UseVisualStyleBackColor = False
        '
        'tmrSpin
        '
        Me.tmrSpin.Enabled = True
        Me.tmrSpin.Interval = 50
        '
        'btnInfo
        '
        Me.btnInfo.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnInfo.Font = New System.Drawing.Font("Microsoft Sans Serif", 5.0!)
        Me.btnInfo.Location = New System.Drawing.Point(761, 11)
        Me.btnInfo.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnInfo.Name = "btnInfo"
        Me.btnInfo.Size = New System.Drawing.Size(27, 20)
        Me.btnInfo.TabIndex = 24
        Me.btnInfo.Text = "..."
        Me.btnInfo.TextAlign = System.Drawing.ContentAlignment.TopCenter
        Me.btnInfo.UseVisualStyleBackColor = True
        '
        'lblCredits
        '
        Me.lblCredits.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblCredits.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.lblCredits.Location = New System.Drawing.Point(154, 28)
        Me.lblCredits.Name = "lblCredits"
        Me.lblCredits.Size = New System.Drawing.Size(512, 389)
        Me.lblCredits.TabIndex = 25
        Me.lblCredits.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.lblCredits.Visible = False
        '
        'btnClick
        '
        Me.btnClick.BackColor = System.Drawing.SystemColors.Control
        Me.btnClick.BackgroundImage = Global.Clicker_Game.My.Resources.Resources.Untitled_removebg_preview1
        Me.btnClick.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom
        Me.btnClick.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnClick.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control
        Me.btnClick.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control
        Me.btnClick.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.btnClick.Font = New System.Drawing.Font("Microsoft Sans Serif", 30.0!)
        Me.btnClick.ForeColor = System.Drawing.SystemColors.Control
        Me.btnClick.Location = New System.Drawing.Point(77, 108)
        Me.btnClick.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.btnClick.Name = "btnClick"
        Me.btnClick.Size = New System.Drawing.Size(270, 249)
        Me.btnClick.TabIndex = 0
        Me.btnClick.UseVisualStyleBackColor = False
        '
        'startBackround
        '
        Me.startBackround.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.startBackround.Location = New System.Drawing.Point(-3, -5)
        Me.startBackround.Name = "startBackround"
        Me.startBackround.Size = New System.Drawing.Size(808, 461)
        Me.startBackround.TabIndex = 26
        Me.startBackround.UseVisualStyleBackColor = False
        '
        'StartLabel
        '
        Me.StartLabel.AutoSize = True
        Me.StartLabel.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.StartLabel.Font = New System.Drawing.Font("Yu Gothic UI Semibold", 23.0!, System.Drawing.FontStyle.Bold)
        Me.StartLabel.Location = New System.Drawing.Point(273, 154)
        Me.StartLabel.Name = "StartLabel"
        Me.StartLabel.Size = New System.Drawing.Size(257, 52)
        Me.StartLabel.TabIndex = 27
        Me.StartLabel.Text = "Cookie Game"
        '
        'StartButton
        '
        Me.StartButton.BackColor = System.Drawing.Color.LightGreen
        Me.StartButton.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.StartButton.Location = New System.Drawing.Point(295, 252)
        Me.StartButton.Name = "StartButton"
        Me.StartButton.Size = New System.Drawing.Size(216, 48)
        Me.StartButton.TabIndex = 28
        Me.StartButton.Text = "Start"
        Me.StartButton.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 450)
        Me.Controls.Add(Me.btnInfo)
        Me.Controls.Add(Me.BtnStats)
        Me.Controls.Add(Me.btnSubCheat)
        Me.Controls.Add(Me.txtCheat)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Button5)
        Me.Controls.Add(Me.Button4)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblHandAmt)
        Me.Controls.Add(Me.btnHand)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblGrandmaAmt)
        Me.Controls.Add(Me.btnGrandma)
        Me.Controls.Add(Me.btnReset)
        Me.Controls.Add(Me.lblCookieAmt)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnClick)
        Me.Controls.Add(Me.Button6)
        Me.Controls.Add(Me.lblCredits)
        Me.Controls.Add(Me.lblStats)
        Me.Controls.Add(Me.startBackround)
        Me.Controls.Add(Me.StartLabel)
        Me.Controls.Add(Me.StartButton)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Margin = New System.Windows.Forms.Padding(3, 2, 3, 2)
        Me.MaximizeBox = False
        Me.Name = "Form1"
        Me.Text = "Cookie Game"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnClick As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents lblCookieAmt As Label
    Friend WithEvents btnReset As Button
    Friend WithEvents btnGrandma As Button
    Friend WithEvents lblGrandmaAmt As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents lblHandAmt As Label
    Friend WithEvents btnHand As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents txtCheat As TextBox
    Friend WithEvents btnSubCheat As Button
    Friend WithEvents BtnStats As Button
    Friend WithEvents lblStats As Label
    Friend WithEvents Button6 As Button
    Friend WithEvents tmrSpin As Timer
    Friend WithEvents btnInfo As Button
    Friend WithEvents lblCredits As Label
    Friend WithEvents startBackround As Button
    Friend WithEvents StartLabel As Label
    Friend WithEvents StartButton As Button
End Class
