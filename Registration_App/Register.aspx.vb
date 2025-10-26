Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class Register
    Inherits System.Web.UI.Page

    Protected Sub btnRegister_Click(sender As Object, e As EventArgs) Handles btnRegister.Click
        Dim connStr As String = ConfigurationManager.ConnectionStrings("MySqlConn").ConnectionString

        If txtUsername.Text.Trim() = "" Or txtPassword.Text.Trim() = "" Then
            ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Please fill in all required fields!');", True)
            Exit Sub
        End If

        Using conn As New MySqlConnection(connStr)
            conn.Open()

            ' ✅ Check if username exists
            Dim checkQuery As String = "SELECT COUNT(*) FROM users WHERE username=@uname"
            Using checkCmd As New MySqlCommand(checkQuery, conn)
                checkCmd.Parameters.AddWithValue("@uname", txtUsername.Text.Trim())
                Dim exists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())
                If exists > 0 Then
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Username already exists!');", True)
                    Exit Sub
                End If
            End Using

            ' ✅ Insert new record
            Dim query As String = "INSERT INTO users (username, password, address, age) VALUES (@uname, @pass, @addr, @age)"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@uname", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim())
                cmd.Parameters.AddWithValue("@addr", txtAddress.Text.Trim())
                cmd.Parameters.AddWithValue("@age", If(txtAge.Text = "", DBNull.Value, Convert.ToInt32(txtAge.Text)))
                cmd.ExecuteNonQuery()
            End Using
        End Using

        ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Registration successful! Redirecting to login...'); window.location='Login.aspx';", True)
    End Sub
End Class
