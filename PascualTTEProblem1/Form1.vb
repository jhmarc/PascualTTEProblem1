Imports MySql.Data.MySqlClient

Public Class Form1
    Dim conn As MySqlConnection
    Dim Command As MySqlCommand

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Dim query As String = "INSERT INTO (artifact_name, country, year_found, `condition`, is_deleted) VALUES (@artifact_name, @country, @year_found, @condition, @is_deleted)"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@artifact_name", TextBoxArtifactName.Text)
                    cmd.Parameters.AddWithValue("@country", TextBoxCountry.Text)
                    cmd.Parameters.AddWithValue("@year_found", Convert.ToInt32(TextBoxYearFound.Text))
                    cmd.Parameters.AddWithValue("@condition", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("@is_deleted", 0)
                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record inserted successfully!")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnLoad_Click(sender As Object, e As EventArgs) Handles btnLoad.Click
        Dim query As String = "SELECT * "
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                Dim adapter As New MySqlDataAdapter(query, conn)
                Dim table As New DataTable()
                adapter.Fill(table)
                dgvRecords.DataSource = table
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnUpdate_Click(sender As Object, e As EventArgs) Handles btnUpdate.Click
        Dim query As String = "UPDATE SET artifact_name=@artifact_name, country=@country, year_found=@year_found, `condition`=@condition, is_deleted=@is_deleted WHERE id=@id"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)
                    cmd.Parameters.AddWithValue("@artifact_name", TextBoxArtifactName.Text)
                    cmd.Parameters.AddWithValue("@country", TextBoxCountry.Text)
                    cmd.Parameters.AddWithValue("@year_found", Convert.ToInt32(TextBoxYearFound.Text))
                    cmd.Parameters.AddWithValue("@condition", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("@is_deleted", 0)

                    cmd.ExecuteNonQuery()
                    MsgBox("Record updated successfully")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        Dim query As String = "DELETE FROM historical_museum WHERE id=@id"
        Try
            Using conn As New MySqlConnection("server=localhost; userid=root; password=root; database=museum_db;")
                conn.Open()
                Using cmd As New MySqlCommand(query, conn)

                    cmd.ExecuteNonQuery()
                    MessageBox.Show("Record deleted successfully!")
                End Using
            End Using
        Catch ex As Exception
            MsgBox(ex.Message)
        End Try
    End Sub
End Class