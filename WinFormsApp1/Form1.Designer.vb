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
        Panel1 = New Panel()
        TextBox1 = New TextBox()
        btnBukaFile = New Button()
        Hasil = New ListBox()
        OpenFileDialog1 = New OpenFileDialog()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Khaki
        Panel1.Controls.Add(TextBox1)
        Panel1.Location = New Point(1, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(1375, 70)
        Panel1.TabIndex = 0
        ' 
        ' TextBox1
        ' 
        TextBox1.BorderStyle = BorderStyle.None
        TextBox1.Font = New Font("Times New Roman", 9F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        TextBox1.Location = New Point(309, 24)
        TextBox1.Name = "TextBox1"
        TextBox1.Size = New Size(376, 18)
        TextBox1.TabIndex = 0
        TextBox1.Text = "APLIKASI CEK GRADE NILAI MAHASISWA"
        TextBox1.TextAlign = HorizontalAlignment.Center
        ' 
        ' btnBukaFile
        ' 
        btnBukaFile.Location = New Point(396, 395)
        btnBukaFile.Name = "btnBukaFile"
        btnBukaFile.Size = New Size(220, 41)
        btnBukaFile.TabIndex = 1
        btnBukaFile.Text = "Pilih File dan Cek Sekarang"
        btnBukaFile.UseVisualStyleBackColor = True
        ' 
        ' Hasil
        ' 
        Hasil.FormattingEnabled = True
        Hasil.Location = New Point(41, 103)
        Hasil.Name = "Hasil"
        Hasil.Size = New Size(894, 264)
        Hasil.TabIndex = 2
        ' 
        ' OpenFileDialog1
        ' 
        OpenFileDialog1.FileName = "OpenFileDialog1"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.Olive
        ClientSize = New Size(973, 487)
        Controls.Add(Hasil)
        Controls.Add(btnBukaFile)
        Controls.Add(Panel1)
        Name = "Form1"
        Text = "Form1"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents btnBukaFile As Button
    Friend WithEvents Hasil As ListBox
    Friend WithEvents OpenFileDialog1 As OpenFileDialog

End Class
