Imports Microsoft.Data.SqlClient

Public Class Form1

    Private connectionString As String = "Server=DESKTOP-J6NK719\SQLEXPRESS;Database=CompanyX;Trusted_Connection=True;TrustServerCertificate=True;"

    Private Cities As String() = {"Nairobi", "Mombasa", "Kisumu", "Nakuru", "Eldoret"}
    Private Counties As String() = {"Nairobi", "Mombasa", "Kisumu", "Nakuru", "Uasin Gishu"}

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TextBox2.ReadOnly = True
        ComboBox1.Items.AddRange(Counties)
        ComboBox3.Items.AddRange(Cities)
        LoadData()
    End Sub

    ' Load customers
    Private Sub LoadData()
        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand("SELECT * FROM Customers", conn)
            Dim adapter As New SqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table
        End Using
    End Sub

    ' Clear form
    Private Sub ClearForm()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        ComboBox1.SelectedIndex = -1
        ComboBox3.SelectedIndex = -1
        RadioButton1.Checked = False
        RadioButton2.Checked = False
        RadioButton3.Checked = False
    End Sub

    Private Function IsValidInput() As Boolean
        If String.IsNullOrWhiteSpace(TextBox3.Text) OrElse
           String.IsNullOrWhiteSpace(TextBox4.Text) OrElse
           String.IsNullOrWhiteSpace(TextBox5.Text) OrElse
           ComboBox1.SelectedIndex = -1 OrElse
           ComboBox3.SelectedIndex = -1 OrElse
           (Not RadioButton1.Checked AndAlso Not RadioButton2.Checked AndAlso Not RadioButton3.Checked) Then
            MessageBox.Show("Please fill all fields and select gender.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return False
        End If
        Return True
    End Function

    Private Function GetGender() As String
        If RadioButton1.Checked Then Return "Male"
        If RadioButton2.Checked Then Return "Female"
        If RadioButton3.Checked Then Return "Other"
        Return ""
    End Function

    ' Add new (clear form)
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ClearForm()
    End Sub

    ' Save
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        If Not IsValidInput() Then Exit Sub

        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand("INSERT INTO Customers (FirstName, SecondName, SurName, Gender, County, City) VALUES (@FirstName, @SecondName, @SurName, @Gender, @County, @City)", conn)
            cmd.Parameters.AddWithValue("@FirstName", TextBox3.Text)
            cmd.Parameters.AddWithValue("@SecondName", TextBox4.Text)
            cmd.Parameters.AddWithValue("@SurName", TextBox5.Text)
            cmd.Parameters.AddWithValue("@Gender", GetGender())
            cmd.Parameters.AddWithValue("@County", ComboBox1.Text)
            cmd.Parameters.AddWithValue("@City", ComboBox3.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        LoadData()
        ClearForm()
    End Sub

    ' Update
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        If String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MessageBox.Show("Select a customer to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If
        If Not IsValidInput() Then Exit Sub

        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand("UPDATE Customers SET FirstName=@FirstName, SecondName=@SecondName, SurName=@SurName, Gender=@Gender, County=@County, City=@City WHERE CustomerID=@CustomerID", conn)
            cmd.Parameters.AddWithValue("@CustomerID", TextBox2.Text)
            cmd.Parameters.AddWithValue("@FirstName", TextBox3.Text)
            cmd.Parameters.AddWithValue("@SecondName", TextBox4.Text)
            cmd.Parameters.AddWithValue("@SurName", TextBox5.Text)
            cmd.Parameters.AddWithValue("@Gender", GetGender())
            cmd.Parameters.AddWithValue("@County", ComboBox1.Text)
            cmd.Parameters.AddWithValue("@City", ComboBox3.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        LoadData()
        ClearForm()
    End Sub

    ' Delete
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If String.IsNullOrWhiteSpace(TextBox2.Text) Then
            MessageBox.Show("Select a customer to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        If MessageBox.Show("Are you sure you want to delete this customer?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = DialogResult.No Then Return

        Using conn As New SqlConnection(connectionString)
            Dim cmd As New SqlCommand("DELETE FROM Customers WHERE CustomerID=@CustomerID", conn)
            cmd.Parameters.AddWithValue("@CustomerID", TextBox2.Text)

            conn.Open()
            cmd.ExecuteNonQuery()
        End Using

        LoadData()
        ClearForm()
    End Sub

    ' Cancel
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        ClearForm()
    End Sub
    Private Sub Button6_Click(sender As Object, e As EventArgs) Handles Button6.Click
        Me.Close()
    End Sub


    ' Fill form from grid
    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)
            TextBox2.Text = row.Cells("CustomerID").Value.ToString()
            TextBox3.Text = row.Cells("FirstName").Value.ToString()
            TextBox4.Text = row.Cells("SecondName").Value.ToString()
            TextBox5.Text = row.Cells("SurName").Value.ToString()
            ComboBox1.Text = row.Cells("County").Value.ToString()
            ComboBox3.Text = row.Cells("City").Value.ToString()

            Select Case row.Cells("Gender").Value.ToString()
                Case "Male"
                    RadioButton1.Checked = True
                Case "Female"
                    RadioButton2.Checked = True
                Case "Other"
                    RadioButton3.Checked = True
            End Select
        End If
    End Sub

End Class

