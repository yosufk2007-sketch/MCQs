<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        labstatus = New Label()
        BtnSubmit = New Button()
        rb2 = New RadioButton()
        rb3 = New RadioButton()
        rb1 = New RadioButton()
        Label1 = New Label()
        Button1 = New Button()
        SuspendLayout()
        ' 
        ' labstatus
        ' 
        labstatus.AutoSize = True
        labstatus.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        labstatus.Location = New Point(14, 351)
        labstatus.Name = "labstatus"
        labstatus.Size = New Size(0, 31)
        labstatus.TabIndex = 11
        ' 
        ' BtnSubmit
        ' 
        BtnSubmit.Location = New Point(14, 181)
        BtnSubmit.Name = "BtnSubmit"
        BtnSubmit.Size = New Size(132, 47)
        BtnSubmit.TabIndex = 10
        BtnSubmit.Text = "&Submit"
        BtnSubmit.UseVisualStyleBackColor = True
        ' 
        ' rb2
        ' 
        rb2.AutoSize = True
        rb2.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rb2.Location = New Point(14, 88)
        rb2.Name = "rb2"
        rb2.Size = New Size(59, 27)
        rb2.TabIndex = 9
        rb2.TabStop = True
        rb2.Text = "lion" & vbCrLf
        rb2.UseVisualStyleBackColor = True
        ' 
        ' rb3
        ' 
        rb3.AutoSize = True
        rb3.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rb3.Location = New Point(14, 121)
        rb3.Name = "rb3"
        rb3.Size = New Size(66, 27)
        rb3.TabIndex = 8
        rb3.TabStop = True
        rb3.Text = "tiger"
        rb3.UseVisualStyleBackColor = True
        ' 
        ' rb1
        ' 
        rb1.AutoSize = True
        rb1.Font = New Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        rb1.Location = New Point(14, 55)
        rb1.Name = "rb1"
        rb1.Size = New Size(96, 27)
        rb1.TabIndex = 7
        rb1.TabStop = True
        rb1.Text = "markhor"
        rb1.UseVisualStyleBackColor = True
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.Location = New Point(12, 9)
        Label1.Name = "Label1"
        Label1.Size = New Size(464, 31)
        Label1.TabIndex = 6
        Label1.Text = "Q. What is the national animal of pakistan"
        ' 
        ' Button1
        ' 
        Button1.Location = New Point(641, 371)
        Button1.Name = "Button1"
        Button1.Size = New Size(132, 47)
        Button1.TabIndex = 12
        Button1.Text = "&Next"
        Button1.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(Button1)
        Controls.Add(labstatus)
        Controls.Add(BtnSubmit)
        Controls.Add(rb2)
        Controls.Add(rb3)
        Controls.Add(rb1)
        Controls.Add(Label1)
        Name = "Form2"
        Text = "Form2"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents labstatus As Label
    Friend WithEvents BtnSubmit As Button
    Friend WithEvents rb2 As RadioButton
    Friend WithEvents rb3 As RadioButton
    Friend WithEvents rb1 As RadioButton
    Friend WithEvents Label1 As Label
    Friend WithEvents Button1 As Button
End Class
