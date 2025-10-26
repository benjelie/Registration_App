<%@ Page Language="VB" AutoEventWireup="false" CodeBehind="Dashboard.aspx.vb" Inherits="Registration_App.Dashboard" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Dashboard</title>
    <style>
        body {
            font-family: 'Segoe UI';
            background: linear-gradient(135deg, #a1c4fd, #c2e9fb);
            height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            margin: 0;
        }
        .card {
            background: white;
            padding: 50px;
            border-radius: 25px;
            box-shadow: 0 8px 25px rgba(0,0,0,0.15);
            text-align: center;
            transition: all 0.3s ease;
        }
        .card:hover {
            transform: translateY(-5px);
            box-shadow: 0 12px 35px rgba(0,0,0,0.2);
        }
        h1 {
            color: #2980b9;
            margin-bottom: 25px;
            font-weight: 600;
        }
        .btn {
            background: #5dade2;
            color: white;
            border: none;
            padding: 12px 25px;
            border-radius: 10px;
            cursor: pointer;
            font-size: 16px;
            transition: background 0.3s ease;
        }
        .btn:hover {
            background: #3498db;
        }
    </style>
</head>
<body>
<form id="form1" runat="server">
    <div class="card">
        <h1>Welcome, <asp:Label ID="lblUser" runat="server"></asp:Label> 💙</h1>
        <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="btn" />
    </div>
</form>
</body>
</html>
