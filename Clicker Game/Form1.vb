Imports System.Drawing.Drawing2D
Imports System.Net

Public Class Form1

    Dim Cookies As Double
    Dim Grandmas As Integer
    Dim Hands As Integer
    Dim CookieAmt As Double
    Dim PriceGma As Double
    Dim PriceHand As Double
    Dim lblGmaCost As String
    Dim lblHandCost As String
    Dim angle As Integer = 0
    Dim Secrets As Integer
    Dim ILuvAnnaRedeemed As Boolean = False
    Dim AnnaIsCoolRedeemed As Boolean = False
    Dim Free100Redeemed As Boolean = False
    Dim ILuvAnnaPopup As Boolean = False
    Dim AnnaIsCoolPopup As Boolean = False
    Dim Free100Popup As Boolean = False



    Dim baseCookie As Image = Clicker_Game.My.Resources.Resources.Untitled_removebg_preview1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim circle As New GraphicsPath()
        circle.AddEllipse(0, 0, btnClick.Width, btnClick.Height)
        btnClick.Region = New Region(circle)
        PriceGma = 100
        PriceHand = 20
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        startBackround.Visible = True
        startBackround.BringToFront()
        StartButton.Visible = True
        StartButton.BringToFront()
        StartLabel.Visible = True
        StartLabel.BringToFront()


    End Sub
    Private Sub tmrSpin_Tick(sender As Object, e As EventArgs) Handles tmrSpin.Tick
        angle = (angle + 1.5) Mod 360

        Dim bmp As New Bitmap(baseCookie.Width, baseCookie.Height)
        Using g As Graphics = Graphics.FromImage(bmp)
            g.TranslateTransform(bmp.Width \ 2, bmp.Height \ 2)
            g.RotateTransform(angle)
            g.TranslateTransform(-bmp.Width \ 2, -bmp.Height \ 2)
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.SmoothingMode = Drawing2D.SmoothingMode.AntiAlias
            g.DrawImage(baseCookie, New Point(0, 0))
        End Using

        btnClick.BackgroundImage = bmp
        btnClick.BackgroundImageLayout = ImageLayout.Stretch
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        Dim result As DialogResult
        result = MessageBox.Show("Are you sure you want to reset?", "Confirm Reset", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            ' Reset your game values
            Cookies = 0
            Grandmas = 0
            Hands = 0
            lblCookieAmt.Text = "0"
            lblGrandmaAmt.Text = "0"
            lblHandAmt.Text = "0"
            btnHand.Enabled = False
            btnGrandma.Enabled = False
            CookieAmt = 0
            Button1.Enabled = False
            Button2.Enabled = False
            Button3.Enabled = False
            Button4.Enabled = False
            Button5.Enabled = False
            ILuvAnnaRedeemed = False
            AnnaIsCoolRedeemed = False
            Free100Redeemed = False
            Secrets = 0
            ILuvAnnaPopup = False
            AnnaIsCoolPopup = False
            Free100Popup = False
        End If
    End Sub
    Private Sub lblCookieAmt_Click(sender As Object, e As EventArgs) Handles lblCookieAmt.Click

    End Sub

    Private Sub btnClick_Click(sender As Object, e As EventArgs) Handles btnClick.Click


        If Grandmas >= 1 Then
            Cookies += Grandmas * 1     'This is what happens when the main button is tapped

        Else : Grandmas = Grandmas
        End If
        If Hands >= 1 Then
            Cookies += Hands * 1.1

        Else : Hands = Hands
        End If
        Cookies += 1
        lblCookieAmt.Text = Cookies.ToString("0.#")
        If Cookies > PriceHand Then
            btnHand.Enabled = True
        Else
            btnHand.Enabled = False
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If

        CookieAmt += 1
    End Sub

    Private Sub btnGrandma_Click(sender As Object, e As EventArgs) Handles btnGrandma.Click

        If Cookies >= PriceGma Then
            If Grandmas < 1 Then
                Grandmas += 1
                Cookies -= PriceGma
                lblGrandmaAmt.Text += 1
                lblCookieAmt.Text = Cookies.ToString("0.#")
                PriceGma = CInt(Math.Ceiling(PriceGma * 1.15))
                lblGmaCost = PriceGma
                btnGrandma.Text = "Grandmas - " + lblGmaCost + "c"

            Else
                Cookies -= PriceGma
                Grandmas += 1
                PriceGma = CInt(Math.Ceiling(PriceGma * 1.15))
                lblGmaCost = PriceGma

                lblGrandmaAmt.Text += 1
                lblCookieAmt.Text = Cookies.ToString("0.#")
                btnGrandma.Text = "Grandmas - " + lblGmaCost + "c"
            End If
        Else
            Grandmas = Grandmas
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If
        If Cookies > PriceHand Then
            btnHand.Enabled = True
        Else
            btnHand.Enabled = False
        End If
        If Grandmas >= 1 Then
            Button1.Enabled = True
            Button3.Enabled = True
        Else
            Button1.Enabled = False
            Button3.Enabled = False
        End If
        If Hands >= 1 And Grandmas >= 1 Then
            Button5.Enabled = True
        Else
            Button5.Enabled = False
        End If
        If Grandmas >= 10 Then
            If AnnaIsCoolPopup = False Then
                AnnaIsCoolPopup = True
                MessageBox.Show("Secret Code Two is : AnnaIsCool", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else Cookies = Cookies
            End If
        Else Cookies = Cookies

        End If
    End Sub
    Private Sub txtCheat_Leave(sender As Object, e As EventArgs) Handles txtCheat.Leave
        If btnSubCheat.Focused Then
            Grandmas = Grandmas
        Else
            txtCheat.Text = ""
        End If


    End Sub
    Private Sub btnHand_Click(sender As Object, e As EventArgs) Handles btnHand.Click



        If Cookies >= PriceHand Then
            If Hands < 1 Then
                Hands += 1
                Cookies -= PriceHand
                lblHandAmt.Text += 1
                lblCookieAmt.Text = Cookies.ToString("0.#")
                PriceHand = CInt(Math.Ceiling(PriceHand * 1.15))
                lblHandCost = PriceHand
                btnHand.Text = "Hands - " + lblHandCost + "c"

            Else
                Cookies -= PriceHand
                Hands += 1
                PriceHand = CInt(Math.Ceiling(PriceHand * 1.15))
                lblHandCost = PriceHand

                lblHandAmt.Text += 1
                lblCookieAmt.Text = Cookies.ToString("0.#")
                btnHand.Text = "Hands - " + lblHandCost + "c"
            End If
        Else
            Hands = Hands
        End If
        If Cookies > PriceHand Then
            btnHand.Enabled = True
        Else
            btnHand.Enabled = False
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If
        If Hands >= 1 Then
            Button2.Enabled = True
            Button4.Enabled = True
        Else
            Button2.Enabled = False
            Button4.Enabled = False
        End If
        If Hands >= 1 And Grandmas >= 1 Then
            Button5.Enabled = True
        Else
            Button5.Enabled = False
        End If
        If Hands >= 20 Then
            If Free100Popup = False Then
                Free100Popup = True
                MessageBox.Show("Secret Code One is : Free100", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else Cookies = Cookies
            End If
        Else Cookies = Cookies

        End If
        If Hands >= 23 And Grandmas >= 12 Then
            If ILuvAnnaPopup = False Then
                ILuvAnnaPopup = True
                MessageBox.Show("Secret Code Three is : ILuvAnna", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Else Cookies = Cookies
            End If
        Else Cookies = Cookies

        End If
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        If Grandmas >= 1 Then
            Grandmas -= 1
            Cookies += 50
            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblGrandmaAmt.Text = lblGrandmaAmt.Text - 1
            PriceGma = CInt(Math.Floor(PriceGma / 1.15))

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblGrandmaAmt.Text = Grandmas.ToString()
            btnGrandma.Text = "Grandmas - " & PriceGma & "c"
        Else
            Grandmas = Grandmas
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If
        If Grandmas >= 1 Then
            Button1.Enabled = True
            Button3.Enabled = True
        Else
            Button1.Enabled = False
            Button3.Enabled = False
        End If
        If Hands >= 1 And Grandmas >= 1 Then
            Button5.Enabled = True

        Else
            Button5.Enabled = False

        End If
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Hands >= 1 Then
            Hands -= 1
            Cookies += 10
            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblHandAmt.Text = lblHandAmt.Text - 1
            PriceHand = CInt(Math.Floor(PriceHand / 1.15))

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblHandAmt.Text = Hands.ToString()
            btnHand.Text = "Hands - " & PriceHand & "c"
        Else
            Hands = Hands
        End If
        If Cookies > PriceHand Then
            btnHand.Enabled = True
        Else
            btnHand.Enabled = False
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If
        If Hands >= 1 Then
            Button2.Enabled = True
            Button4.Enabled = True
        Else
            Button2.Enabled = False
            Button4.Enabled = False
        End If
        If Hands >= 1 And Grandmas >= 1 Then
            Button5.Enabled = True
        Else
            Button5.Enabled = False
        End If
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If Grandmas >= 1 Then
            Cookies += Grandmas * 50
            Grandmas -= Grandmas
            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblGrandmaAmt.Text -= lblGrandmaAmt.Text
            PriceGma = 100

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblGrandmaAmt.Text = "0"
            btnGrandma.Text = "Grandmas - " & PriceGma & "c"
        Else
            Grandmas = Grandmas
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If
        If Cookies > PriceHand Then
            btnHand.Enabled = True
        Else
            btnHand.Enabled = False
        End If
        If Grandmas >= 1 Then
            Button1.Enabled = True
            Button3.Enabled = True
        Else
            Button1.Enabled = False
            Button3.Enabled = False
            Button5.Enabled = False
        End If
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If Hands >= 1 Then
            Cookies += Hands * 10
            Hands -= Hands

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblHandAmt.Text -= lblHandAmt.Text
            PriceHand = 20

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblHandAmt.Text = "0"
            btnHand.Text = "Hands - " & PriceHand & "c"
        Else
            Hands = Hands
        End If
        If Cookies > PriceHand Then
            btnHand.Enabled = True
        Else
            btnHand.Enabled = False
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If
        If Hands >= 1 Then
            Button2.Enabled = True
            Button4.Enabled = True
        Else
            Button2.Enabled = False
            Button4.Enabled = False
            Button5.Enabled = False
        End If
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If Hands >= 1 Then
            Cookies += Hands * 10
            Hands -= Hands

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblHandAmt.Text -= lblHandAmt.Text
            PriceHand = 20

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblHandAmt.Text = "0"
            btnHand.Text = "Hands - " & PriceHand & "c"
        Else
            Hands = Hands
        End If
        If Grandmas >= 1 Then
            Cookies += Grandmas * 50
            Grandmas -= Grandmas
            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblGrandmaAmt.Text -= lblGrandmaAmt.Text
            PriceGma = 100

            lblCookieAmt.Text = Cookies.ToString("0.#")
            lblGrandmaAmt.Text = "0"
            btnGrandma.Text = "Grandmas - " & PriceGma & "c"
        Else
            Grandmas = Grandmas
        End If
        If Cookies > PriceHand Then
            btnHand.Enabled = True
        Else
            btnHand.Enabled = False
        End If
        If Cookies > PriceGma Then
            btnGrandma.Enabled = True
        Else
            btnGrandma.Enabled = False
        End If
        Button1.Enabled = False
        Button2.Enabled = False
        Button3.Enabled = False
        Button4.Enabled = False
        Button5.Enabled = False
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()
    End Sub
    Private Sub btnSubCheat_Click(sender As Object, e As EventArgs) Handles btnSubCheat.Click
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()
        If txtCheat.Text = "ILuvAnna" Then
            If Not ILuvAnnaRedeemed Then
                MessageBox.Show("Cheat activated! +1000 cookies!", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Cookies += 1000
                Secrets += 1
                ILuvAnnaRedeemed = True
            Else
                MessageBox.Show("This cheat has already been redeemed!", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        ElseIf txtCheat.Text = "AnnaIsCool" Then
            If Not AnnaIsCoolRedeemed Then
                MessageBox.Show("Cheat activated! +300 cookies!", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Cookies += 300
                Secrets += 1
                AnnaIsCoolRedeemed = True
            Else
                MessageBox.Show("This cheat has already been redeemed!", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        ElseIf txtCheat.Text = "Free100" Then
            If Not Free100Redeemed Then
                MessageBox.Show("Cheat activated! +100 cookies!", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Cookies += 100
                Secrets += 1
                Free100Redeemed = True
            Else
                MessageBox.Show("This cheat has already been redeemed!", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End If

        Else
            MessageBox.Show("Invalid cheat code!", "Cheat", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

        ' Update cookie display and enable buttons
        lblCookieAmt.Text = Cookies.ToString("0.#")
        btnGrandma.Enabled = True
        btnHand.Enabled = True
        txtCheat.Text = ""
    End Sub

    Private Sub BtnStats_Click(sender As Object, e As EventArgs) Handles BtnStats.Click
        Dim lblplacehold As String
        lblplacehold = CookieAmt

        lblStats.Text = "Total Clicks: " & lblplacehold & vbCrLf &
                 vbCrLf &
                "Cookies: " & Cookies.ToString("0.#") & vbCrLf &
                 vbCrLf &
                "Grandmas: " & Grandmas & vbCrLf &
                 vbCrLf &
                "Hands: " & Hands & vbCrLf &
                 vbCrLf &
                "Secrets Found: " & Secrets
        If lblStats.Visible = False Then
            lblStats.Visible = True
            lblStats.BringToFront()
        Else
            lblStats.Visible = False
            lblStats.SendToBack()
        End If



    End Sub

    Private Sub txtCheat_TextChanged(sender As Object, e As EventArgs) Handles txtCheat.TextChanged

    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        lblCredits.Visible = False
        lblCredits.SendToBack()
        lblStats.Visible = False
        lblStats.SendToBack()
    End Sub

    Private Sub btnInfo_Click(sender As Object, e As EventArgs) Handles btnInfo.Click
        lblCredits.Text = "Programming: Eddie Eynon " & vbCrLf & vbCrLf &
                      "Design: Jax Todd "
        If lblCredits.Visible = False Then
            lblCredits.Visible = True
            lblCredits.BringToFront()
        Else
            lblCredits.SendToBack()
            lblCredits.Visible = False
        End If
    End Sub
    Private Sub Form1_MouseDown(sender As Object, e As MouseEventArgs) Handles Me.MouseDown
        ' If click is outside both btnInfo and lblCredits, hide it




    End Sub
    Private Sub btnInfo_Leave(sender As Object, e As EventArgs) Handles btnInfo.Leave
        lblCredits.Visible = False
        lblCredits.SendToBack()

    End Sub
    Private Sub btnStats_Leave(sender As Object, e As EventArgs) Handles BtnStats.Leave
        lblStats.Visible = False
        lblStats.SendToBack()


    End Sub

    Private Sub StartButton_Click(sender As Object, e As EventArgs) Handles StartButton.Click
        StartButton.Visible = False
        StartButton.SendToBack()
        StartLabel.Visible = False
        StartLabel.SendToBack()
        startBackround.Visible = False
        startBackround.SendToBack()
    End Sub
End Class
