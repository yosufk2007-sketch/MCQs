<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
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
        lblQuestion = New Label()
        rbOption1 = New RadioButton()
        rbOption2 = New RadioButton()
        rbOption4 = New RadioButton()
        rbOption3 = New RadioButton()
        btnSubmit = New Button()
        lblScore = New Label()
        SuspendLayout()
        ' 
        ' lblQuestion
        ' 
        lblQuestion.AutoSize = True
        lblQuestion.Location = New Point(134, 28)
        lblQuestion.Name = "lblQuestion"
        lblQuestion.Size = New Size(68, 20)
        lblQuestion.TabIndex = 0
        lblQuestion.Text = "Question"
        ' 
        ' rbOption1
        ' 
        rbOption1.AutoSize = True
        rbOption1.Location = New Point(134, 96)
        rbOption1.Name = "rbOption1"
        rbOption1.Size = New Size(121, 24)
        rbOption1.TabIndex = 1
        rbOption1.TabStop = True
        rbOption1.Text = "RadioButton1"
        rbOption1.UseVisualStyleBackColor = True
        ' 
        ' rbOption2
        ' 
        rbOption2.AutoSize = True
        rbOption2.Location = New Point(134, 139)
        rbOption2.Name = "rbOption2"
        rbOption2.Size = New Size(121, 24)
        rbOption2.TabIndex = 2
        rbOption2.TabStop = True
        rbOption2.Text = "RadioButton2"
        rbOption2.UseVisualStyleBackColor = True
        ' 
        ' rbOption4
        ' 
        rbOption4.AutoSize = True
        rbOption4.Location = New Point(134, 223)
        rbOption4.Name = "rbOption4"
        rbOption4.Size = New Size(121, 24)
        rbOption4.TabIndex = 4
        rbOption4.TabStop = True
        rbOption4.Text = "RadioButton3"
        rbOption4.UseVisualStyleBackColor = True
        ' 
        ' rbOption3
        ' 
        rbOption3.AutoSize = True
        rbOption3.Location = New Point(134, 180)
        rbOption3.Name = "rbOption3"
        rbOption3.Size = New Size(121, 24)
        rbOption3.TabIndex = 3
        rbOption3.TabStop = True
        rbOption3.Text = "RadioButton4"
        rbOption3.UseVisualStyleBackColor = True
        ' 
        ' btnSubmit
        ' 
        btnSubmit.Location = New Point(118, 297)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(208, 53)
        btnSubmit.TabIndex = 5
        btnSubmit.Text = "Submit"
        btnSubmit.UseVisualStyleBackColor = True
        ' 
        ' lblScore
        ' 
        lblScore.AutoSize = True
        lblScore.Location = New Point(664, 28)
        lblScore.Name = "lblScore"
        lblScore.Size = New Size(46, 20)
        lblScore.TabIndex = 6
        lblScore.Text = "Score"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(lblScore)
        Controls.Add(btnSubmit)
        Controls.Add(rbOption4)
        Controls.Add(rbOption3)
        Controls.Add(rbOption2)
        Controls.Add(rbOption1)
        Controls.Add(lblQuestion)
        Name = "Form1"
        Text = "Form1"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblQuestion As Label
    Friend WithEvents rbOption1 As RadioButton
    Friend WithEvents rbOption2 As RadioButton
    Friend WithEvents rbOption4 As RadioButton
    Friend WithEvents rbOption3 As RadioButton
    Friend WithEvents btnSubmit As Button
    Friend WithEvents lblScore As Label

End Class
