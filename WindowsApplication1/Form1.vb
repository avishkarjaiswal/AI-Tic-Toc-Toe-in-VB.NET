Public Class Form1
    Dim i As Integer
    Dim kk As Single
    Dim Intro As Single
    Dim stp As Integer
    Public Sub IMP()
        'Important For O
        'case 1
        If Button1.Text = "O" And Button2.Text = "O" And Button3.Text = "" And i = 1 Then
            Button3.Text = "O"
            Button3.Enabled = False
            i = 0
            stp = 1
        End If
        If Button1.Text = "O" And Button3.Text = "O" And Button2.Text = "" And i = 1 Then
            Button2.Text = "O"
            i = 0
            stp = 1
            Button2.Enabled = False
        End If
        If Button2.Text = "O" And Button3.Text = "O" And Button1.Text = "" And i = 1 Then
            Button1.Text = "O"
            i = 0
            stp = 1
            Button1.Enabled = False
        End If
        'case 2
        If Button3.Text = "O" And Button6.Text = "O" And Button9.Text = "" And i = 1 Then
            Button9.Text = "O"
            i = 0
            stp = 1
            Button9.Enabled = False
        End If
        If Button9.Text = "O" And Button6.Text = "O" And Button3.Text = "" And i = 1 Then
            Button3.Text = "O"
            i = 0
            stp = 1
            Button3.Enabled = False
        End If
        If Button9.Text = "O" And Button3.Text = "O" And Button6.Text = "" And i = 1 Then
            Button6.Text = "O"
            i = 0
            stp = 1
            Button6.Enabled = False
        End If
        'case 3
        If Button9.Text = "O" And Button8.Text = "O" And Button7.Text = "" And i = 1 Then
            Button7.Text = "O"
            i = 0
            stp = 1
            Button7.Enabled = False
        End If
        If Button9.Text = "O" And Button7.Text = "O" And Button8.Text = "" And i = 1 Then
            Button8.Text = "O"
            i = 0
            stp = 1
            Button8.Enabled = False
        End If
        If Button7.Text = "O" And Button8.Text = "O" And Button9.Text = "" And i = 1 Then
            Button9.Text = "O"
            i = 0
            stp = 1
            Button9.Enabled = False
        End If
        'case 4
        If Button1.Text = "O" And Button4.Text = "O" And Button7.Text = "" And i = 1 Then
            Button7.Text = "O"
            i = 0
            stp = 1
            Button7.Enabled = False
        End If
        If Button1.Text = "O" And Button7.Text = "O" And Button4.Text = "" And i = 1 Then
            Button4.Text = "O"
            i = 0
            stp = 1
            Button4.Enabled = False
        End If
        If Button4.Text = "O" And Button7.Text = "O" And Button1.Text = "" And i = 1 Then
            Button1.Text = "O"
            i = 0
   stp = 1
            Button1.Enabled = False
        End If
        'case 5
        If Button1.Text = "O" And Button5.Text = "O" And Button9.Text = "" And i = 1 Then
            Button9.Text = "O"
            i = 0
            stp = 1
            Button9.Enabled = False
        End If
        If Button1.Text = "O" And Button9.Text = "O" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            stp = 1
            Button5.Enabled = False
        End If
        If Button5.Text = "O" And Button9.Text = "O" And Button1.Text = "" And i = 1 Then
            Button1.Text = "O"
            i = 0
            stp = 1
            Button1.Enabled = False
        End If
        'case 6
        If Button3.Text = "O" And Button5.Text = "O" And Button7.Text = "" And i = 1 Then
            Button7.Text = "O"
            i = 0
            stp = 1
            Button7.Enabled = False
        End If
        If Button3.Text = "O" And Button7.Text = "O" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            stp = 1
            Button5.Enabled = False
        End If
        If Button7.Text = "O" And Button5.Text = "O" And Button3.Text = "" And i = 1 Then
            Button3.Text = "O"
            i = 0
            stp = 1
            Button3.Enabled = False
        End If
        'case 7
        If Button2.Text = "O" And Button5.Text = "O" And Button8.Text = "" And i = 1 Then
            Button8.Text = "O"
            i = 0
            stp = 1
            Button8.Enabled = False
        End If
        If Button2.Text = "O" And Button8.Text = "O" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            stp = 1
            Button5.Enabled = False
        End If
        If Button5.Text = "O" And Button8.Text = "O" And Button2.Text = "" And i = 1 Then
            Button2.Text = "O"
            i = 0
            stp = 1
            Button2.Enabled = False
        End If
        'case 8
        If Button4.Text = "O" And Button5.Text = "O" And Button6.Text = "" And i = 1 Then
            Button6.Text = "O"
            i = 0
            stp = 1
            Button6.Enabled = False
        End If
        If Button4.Text = "O" And Button6.Text = "O" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            stp = 1
            Button5.Enabled = False
        End If
        If Button5.Text = "O" And Button6.Text = "O" And Button4.Text = "" And i = 1 Then
            Button4.Text = "O"
            i = 0
            stp = 1
            Button4.Enabled = False
        End If



        'Important for X
        'case 1
        If Button1.Text = "X" And Button2.Text = "X" And Button3.Text = "" And i = 1 Then
            Button3.Text = "O"
            Button3.Enabled = False
            i = 0
        End If
        If Button1.Text = "X" And Button3.Text = "X" And Button2.Text = "" And i = 1 Then
            Button2.Text = "O"
            i = 0
            Button2.Enabled = False
        End If
        If Button2.Text = "X" And Button3.Text = "X" And Button1.Text = "" And i = 1 Then
            Button1.Text = "O"
            i = 0
            Button1.Enabled = False
        End If
        'case 2
        If Button3.Text = "X" And Button6.Text = "X" And Button9.Text = "" And i = 1 Then
            Button9.Text = "O"
            i = 0
            Button9.Enabled = False
        End If
        If Button9.Text = "X" And Button6.Text = "X" And Button3.Text = "" And i = 1 Then
            Button3.Text = "O"
            i = 0
            Button3.Enabled = False
        End If
        If Button9.Text = "X" And Button3.Text = "X" And Button6.Text = "" And i = 1 Then
            Button6.Text = "O"
            i = 0
            Button6.Enabled = False
        End If
        'case 3
        If Button9.Text = "X" And Button8.Text = "X" And Button7.Text = "" And i = 1 Then
            Button7.Text = "O"
            i = 0
            Button7.Enabled = False
        End If
        If Button9.Text = "X" And Button7.Text = "X" And Button8.Text = "" And i = 1 Then
            Button8.Text = "O"
            i = 0
            Button8.Enabled = False
        End If
        If Button7.Text = "X" And Button8.Text = "X" And Button9.Text = "" And i = 1 Then
            Button9.Text = "O"
            i = 0
            Button9.Enabled = False
        End If
        'case 4
        If Button1.Text = "X" And Button4.Text = "X" And Button7.Text = "" And i = 1 Then
            Button7.Text = "O"
            i = 0
            Button7.Enabled = False
        End If
        If Button1.Text = "X" And Button7.Text = "X" And Button4.Text = "" And i = 1 Then
            Button4.Text = "O"
            i = 0
            Button4.Enabled = False
        End If
        If Button4.Text = "X" And Button7.Text = "X" And Button1.Text = "" And i = 1 Then
            Button1.Text = "O"
            i = 0
            Button1.Enabled = False
        End If
        'case 5
        If Button1.Text = "X" And Button5.Text = "X" And Button9.Text = "" And i = 1 Then
            Button9.Text = "O"
            i = 0
            Button9.Enabled = False
        End If
        If Button1.Text = "X" And Button9.Text = "X" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            Button5.Enabled = False
        End If
        If Button5.Text = "X" And Button9.Text = "X" And Button1.Text = "" And i = 1 Then
            Button1.Text = "O"
            i = 0
            Button1.Enabled = False
        End If
        'case 6
        If Button3.Text = "X" And Button5.Text = "X" And Button7.Text = "" And i = 1 Then
            Button7.Text = "O"
            i = 0
            Button7.Enabled = False
        End If
        If Button3.Text = "X" And Button7.Text = "X" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            Button5.Enabled = False
        End If
        If Button7.Text = "X" And Button5.Text = "X" And Button3.Text = "" And i = 1 Then
            Button3.Text = "O"
            i = 0
            Button3.Enabled = False
        End If
        'case 7
        If Button2.Text = "X" And Button5.Text = "X" And Button8.Text = "" And i = 1 Then
            Button8.Text = "O"
            i = 0
            Button8.Enabled = False
        End If
        If Button2.Text = "X" And Button8.Text = "X" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            Button5.Enabled = False
        End If
        If Button5.Text = "X" And Button8.Text = "X" And Button2.Text = "" And i = 1 Then
            Button2.Text = "O"
            i = 0
            Button2.Enabled = False
        End If
        'case 8
        If Button4.Text = "X" And Button5.Text = "X" And Button6.Text = "" And i = 1 Then
            Button6.Text = "O"
            i = 0
            Button6.Enabled = False
        End If
        If Button4.Text = "X" And Button6.Text = "X" And Button5.Text = "" And i = 1 Then
            Button5.Text = "O"
            i = 0
            Button5.Enabled = False
        End If
        If Button5.Text = "X" And Button6.Text = "X" And Button4.Text = "" And i = 1 Then
            Button4.Text = "O"
            i = 0
            Button4.Enabled = False
        End If


    

    End Sub



    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        If Label4.Text = "Your Turn" Then
            T1.Start()
            i = 1
            stp = 1
            Button1.Text = "X"
            Button1.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If

    End Sub

    Private Sub Button2_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button2.Click
        If Label4.Text = "Your Turn" Then
            T2.Start()
            i = 1
            stp = 1
            Button2.Text = "X"
            Button2.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If
    End Sub

    Private Sub Button3_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button3.Click
        If Label4.Text = "Your Turn" Then
            T3.Start()
            i = 1
            stp = 1
            Button3.Text = "X"
            Button3.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If


    End Sub

    Private Sub Button7_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button7.Click
        If Label4.Text = "Your Turn" Then
            T7.Start()
            i = 1
            stp = 1
            Button7.Text = "X"
            Button7.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If


    End Sub

    Private Sub Button8_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button8.Click
        If Label4.Text = "Your Turn" Then
            T8.Start()
            i = 1
            stp = 1
            Button8.Text = "X"
            Button8.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If
    End Sub

    Private Sub Button9_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button9.Click
        If Label4.Text = "Your Turn" Then
            T9.Start()
            i = 1
            stp = 1
            Button9.Text = "X"
            Button9.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If


    End Sub

    Private Sub Button5_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button5.Click
        If Label4.Text = "Your Turn" Then
            T5.Start()
            i = 1
            stp = 1
            Button5.Text = "X"
            Button5.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If


    End Sub

    Private Sub Button4_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button4.Click
        If Label4.Text = "Your Turn" Then
            T4.Start()
            i = 1
            stp = 1
            Button4.Text = "X"
            Button4.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If


    End Sub

    Private Sub Button6_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button6.Click
        If Label4.Text = "Your Turn" Then
            T6.Start()
            i = 1
            stp = 1
            Button6.Text = "X"
            Button6.Enabled = False
            Label4.Text = "AI is Thinking"
            Label1.ForeColor = Color.Blue
            Label2.ForeColor = Color.Black
        End If


    End Sub

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Ttt.Start()
        i = 0
        My.Computer.Audio.Play(My.Resources.PC, AudioPlayMode.Background)
    End Sub

    Private Sub T1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T1.Tick
        kk = Val(kk) + 1
        If kk = 2 Then
            T1.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button1.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button1.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button1.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button1.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button1.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If
            If Button1.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button1.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If
            If Button1.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T8_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T8.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T8.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button8.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button8.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button8.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button8.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button8.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button8.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If
            If Button8.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button8.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T2_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T2.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T2.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button2.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button2.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button2.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button2.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button2.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button2.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button2.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If
            If Button2.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T3_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T3.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T3.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button3.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button3.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button3.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button3.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button3.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If
            If Button3.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button3.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If
            If Button3.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T4_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T4.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T4.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button4.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button4.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button4.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button4.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button4.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button4.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If

            If Button4.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If

            If Button4.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T5_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T5.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T5.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button5.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button5.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button5.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button5.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button5.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If
            If Button5.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button5.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If

            If Button1.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T6_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T6.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T6.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button6.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button6.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button6.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button6.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button6.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button6.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If
            If Button6.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button6.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T7_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T7.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T7.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button7.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button7.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button7.Text = "X" And i = 1 And Button9.Enabled = True Then
                Button9.Text = "O"
                Button9.Enabled = False
                i = 0
            End If
            If Button7.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button7.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If
            If Button7.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button7.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If
            If Button7.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub T9_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles T9.Tick
        kk = Val(kk) + 1
        If kk = 1 Then
            T9.Stop()
            kk = 0
            Label4.Text = "Your Turn"
            Label2.ForeColor = Color.Blue
            Label1.ForeColor = Color.Black
            IMP()
            Vimp()
            If Button9.Text = "X" And i = 1 And Button5.Enabled = True Then
                Button5.Text = "O"
                Button5.Enabled = False
                i = 0
            End If
            If Button9.Text = "X" And i = 1 And Button7.Enabled = True Then
                Button7.Text = "O"
                Button7.Enabled = False
                i = 0
            End If
            If Button9.Text = "X" And i = 1 And Button1.Enabled = True Then
                Button1.Text = "O"
                Button1.Enabled = False
                i = 0
            End If
            If Button9.Text = "X" And i = 1 And Button3.Enabled = True Then
                Button3.Text = "O"
                Button3.Enabled = False
                i = 0
            End If
            If Button9.Text = "X" And i = 1 And Button2.Enabled = True Then
                Button2.Text = "O"
                Button2.Enabled = False
                i = 0
            End If
            If Button9.Text = "X" And i = 1 And Button4.Enabled = True Then
                Button4.Text = "O"
                Button4.Enabled = False
                i = 0
            End If
            If Button9.Text = "X" And i = 1 And Button8.Enabled = True Then
                Button8.Text = "O"
                Button8.Enabled = False
                i = 0
            End If
            If Button9.Text = "X" And i = 1 And Button6.Enabled = True Then
                Button6.Text = "O"
                Button6.Enabled = False
                i = 0
            End If
        End If
    End Sub

    Private Sub Ttt_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Ttt.Tick
        If Label4.Text = "AI is Thinking" Then
            Label4.Location = Label5.Location
        End If
        If Label4.Text = "Your Turn" Then
            Label4.Location = Label6.Location
        End If
        If Button1.Text = "O" And Button2.Text = "O" And Button3.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If
        If Button1.Text = "O" And Button5.Text = "O" And Button9.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If
        If Button3.Text = "O" And Button5.Text = "O" And Button7.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If
        If Button1.Text = "O" And Button4.Text = "O" And Button7.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If
        If Button5.Text = "O" And Button2.Text = "O" And Button8.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If
        If Button3.Text = "O" And Button6.Text = "O" And Button9.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If
        If Button4.Text = "O" And Button5.Text = "O" And Button6.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If
        If Button7.Text = "O" And Button8.Text = "O" And Button9.Text = "O" Then
            Label3.Text = "**Winner** - AI"
        End If



        If Button1.Text = "X" And Button2.Text = "X" And Button3.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If
        If Button1.Text = "X" And Button5.Text = "X" And Button9.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If
        If Button3.Text = "X" And Button5.Text = "X" And Button7.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If
        If Button1.Text = "X" And Button4.Text = "X" And Button7.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If
        If Button5.Text = "X" And Button2.Text = "X" And Button8.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If
        If Button3.Text = "X" And Button6.Text = "X" And Button9.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If
        If Button4.Text = "X" And Button5.Text = "X" And Button6.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If
        If Button7.Text = "X" And Button8.Text = "X" And Button9.Text = "X" Then
            Label3.Text = "**Winner** - You"
        End If

        If Label3.Text = "**Winner** - AI" Then
            Label3.Location = Label7.Location
            Label3.ForeColor = Color.Red
            Label10.Text = Val(Label10.Text) + 1
            Ttt.Stop()
        Else
            Label3.Location = Label8.Location
        End If
        If Label3.Text = "**Winner** - You" Then
            Label3.Location = Label7.Location
            Label3.ForeColor = Color.Green
            Label9.Text = Val(Label9.Text) + 1
            Ttt.Stop()
        Else
            Label3.Location = Label8.Location
        End If

        If Not Label3.ForeColor = Color.Black Then
            Button1.Enabled = False
            Button2.Enabled = False
            Button3.Enabled = False
            Button4.Enabled = False
            Button5.Enabled = False
            Button6.Enabled = False
            Button7.Enabled = False
            Button8.Enabled = False
            Button9.Enabled = False
        End If
        Intro = Intro + 1
        If Intro = "1000" Then
            PictureBox1.Visible = False
        End If
    End Sub

    Private Sub Button10_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button10.Click
        funNew()
    End Sub
    Private Sub funNew()
        Button1.Enabled = True
        Button2.Enabled = True
        Button3.Enabled = True
        Button4.Enabled = True
        Button5.Enabled = True
        Button6.Enabled = True
        Button7.Enabled = True
        Button8.Enabled = True
        Button9.Enabled = True
        Label3.Text = "**Winner** -?"
        Label3.ForeColor = Color.Black
        Button1.Text = ""
        Button2.Text = ""
        Button3.Text = ""
        Button4.Text = ""
        Button5.Text = ""
        Button6.Text = ""
        Button7.Text = ""
        Button8.Text = ""
        Button9.Text = ""
        Ttt.Start()
    End Sub
    Public Sub Vimp()
        'case 1
        If Button1.Text = "X" And Button3.Text = "X" And Button7.Text = "" And stp = 0 Then
            Button7.Text = "O"
            stp = 1
            i = 0
            Button7.Enabled = False
        End If
        If Button1.Text = "X" And Button3.Text = "X" And Button9.Text = "" And stp = 0 Then
            Button9.Text = "O"
            stp = 1
            i = 0
            Button9.Enabled = False
        End If

        'case 2
        If Button9.Text = "X" And Button7.Text = "X" And Button3.Text = "" And stp = 0 Then
            Button3.Text = "O"
            stp = 1
            i = 0
            Button3.Enabled = False
        End If
        If Button9.Text = "X" And Button7.Text = "X" And Button1.Text = "" And stp = 0 Then
            Button1.Text = "O"
            stp = 1
            i = 0
            Button1.Enabled = False
        End If
        'case 3
        If Button7.Text = "X" And Button9.Text = "X" And Button3.Text = "" And stp = 0 Then
            Button3.Text = "O"
            stp = 1
            i = 0
            Button3.Enabled = False
        End If
        If Button7.Text = "X" And Button9.Text = "X" And Button1.Text = "" And stp = 0 Then
            Button1.Text = "O"
            stp = 1
            i = 0
            Button1.Enabled = False
        End If
        'case 2
        If Button3.Text = "X" And Button9.Text = "X" And Button7.Text = "" And stp = 0 Then
            Button3.Text = "O"
            stp = 1
            i = 0
            Button7.Enabled = False
        End If
        If Button9.Text = "X" And Button3.Text = "X" And Button1.Text = "" And stp = 0 Then
            Button1.Text = "O"
            stp = 1
            i = 0
        End If
        'case 4
        If Button1.Text = "X" And Button9.Text = "X" And Button3.Text = "" And stp = 0 Then
            Button3.Text = "O"
            stp = 1
            i = 0
            Button3.Enabled = False
        End If
        If Button1.Text = "X" And Button9.Text = "X" And Button7.Text = "" And stp = 0 Then
            Button7.Text = "O"
            stp = 1
            i = 0
            Button7.Enabled = False
        End If
        'case 5
        If Button3.Text = "X" And Button7.Text = "X" And Button1.Text = "" And stp = 0 Then
            Button1.Text = "O"
            stp = 1
            i = 0
            Button1.Enabled = False
        End If
        If Button3.Text = "X" And Button7.Text = "X" And Button9.Text = "" And stp = 0 Then
            Button9.Text = "O"
            stp = 1
            i = 1
            Button9.Enabled = False
        End If
    End Sub
End Class
