Imports System.IO

Public Class Form1

    ' PROCEDURE (FUNCTION)
    Private Function TentukanGrade(ByVal nilai As Integer) As String
        ' PERCABANGAN 
        If nilai >= 85 Then
            Return "A LULUS"
        ElseIf nilai >= 75 Then
            Return "B LULUS"
        ElseIf nilai >= 60 Then
            Return "C TIDAK LULUS"
        Else
            Return "D TIDAK LULUS"
        End If
    End Function

    'PROCEDURE (SUB)
    Sub OlahData(ByVal jalurFile As String)
        Try
            ' MEMBACA FILE
            Dim isiFile As String() = File.ReadAllLines(jalurFile)

            Hasil.Items.Clear()
            Hasil.Items.Add("HASIL ANALISIS DATA:")
            Hasil.Items.Add("----------------------")

            'PERULANGAN
            For i As Integer = 0 To isiFile.Length - 1
                Dim barisData As String = isiFile(i)
                Dim kolom As String() = barisData.Split(","c)

                If kolom.Length = 2 Then
                    Dim nama As String = kolom(0)
                    Dim skor As Integer = CInt(kolom(1))
                    Dim hasilGrade As String = TentukanGrade(skor)

                    Hasil.Items.Add($"{i + 1}. {nama} -> Grade: {hasilGrade}")
                End If
            Next
            MessageBox.Show("Selesai memproses data!")
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message)
        End Try
    End Sub


    Private Sub btnBukaFile_Click(sender As Object, e As EventArgs) Handles btnBukaFile.Click
        Dim dialog As New OpenFileDialog
        dialog.Filter = "Text Files (*.txt)|*.txt"

        If dialog.ShowDialog() = DialogResult.OK Then
            OlahData(dialog.FileName)
        End If
    End Sub

    Private Sub Hasil_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Hasil.SelectedIndexChanged

    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub TextBox1_TextChanged(sender As Object, e As EventArgs) Handles TextBox1.TextChanged

    End Sub
End Class