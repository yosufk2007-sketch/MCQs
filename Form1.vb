Public Class Form1
    ' Store questions, options, and correct answers
    Dim questions As String() = {"What does IDE stand for?", "Which control is used to accept user input?", "Which keyword declares a variable?"}
    Dim options As String()() = {
    New String() {"Integrated Data Environment", "Integrated Development Environment", "Independent Data Editor", "Intelligent Design Environment"},
    New String() {"Label", "TextBox", "PictureBox", "Command Button"},
    New String() {"Function", "Sub", "Dim", "Var"}
}
    Dim correctAnswers As String() = {"Integrated Development Environment", "TextBox", "Dim"}


    Dim currentQuestionIndex As Integer = 0
    Dim score As Integer = 0

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        DisplayQuestion()
    End Sub

    Private Sub DisplayQuestion()
        ' Check if there are more questions
        If currentQuestionIndex < questions.Length Then
            lblQuestion.Text = questions(currentQuestionIndex)
            rbOption1.Text = options(currentQuestionIndex)(0)
            rbOption2.Text = options(currentQuestionIndex)(1)
            rbOption3.Text = options(currentQuestionIndex)(2)
            rbOption4.Text = options(currentQuestionIndex)(3)

            ' Uncheck all radio buttons for the new question
            rbOption1.Checked = False
            rbOption2.Checked = False
            rbOption3.Checked = False
            rbOption4.Checked = False
        Else
            ' Quiz finished
            MessageBox.Show($"Quiz Finished! Your score is: {score} out of {questions.Length}", "Quiz Result")
            btnSubmit.Enabled = False ' Disable submit button

        End If

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim selectedAnswer As String = ""

        ' Determine which option was selected
        If rbOption1.Checked Then
            selectedAnswer = rbOption1.Text
        ElseIf rbOption2.Checked Then
            selectedAnswer = rbOption2.Text
        ElseIf rbOption3.Checked Then
            selectedAnswer = rbOption3.Text
        ElseIf rbOption4.Checked Then
            selectedAnswer = rbOption4.Text
        End If

        ' Check the answer
        If selectedAnswer = correctAnswers(currentQuestionIndex) Then
            score += 1
        End If

        ' Move to the next question
        currentQuestionIndex += 1
        DisplayQuestion()
    End Sub
End Class
