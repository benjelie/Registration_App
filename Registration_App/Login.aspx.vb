Imports MySql.Data.MySqlClient
Imports System.Configuration

Public Class Login
    Inherits System.Web.UI.Page

    Protected Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim connStr As String = ConfigurationManager.ConnectionStrings("MySqlConn").ConnectionString

        Using conn As New MySqlConnection(connStr)
            conn.Open()

            Dim query As String = "SELECT COUNT(*) FROM users WHERE username=@uname AND password=@pass"
            Using cmd As New MySqlCommand(query, conn)
                cmd.Parameters.AddWithValue("@uname", txtUsername.Text.Trim())
                cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim())

                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                If count > 0 Then
                    Session("username") = txtUsername.Text.Trim()
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Login successful! Redirecting...'); window.location='Dashboard.aspx';", True)
                Else
                    ClientScript.RegisterStartupScript(Me.GetType(), "alert", "alert('Invalid username or password!');", True)
                End If
            End Using
        End Using
    End Sub
End Class
