<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminLogin.aspx.cs" Inherits="Survey.AdminLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Admin Login</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" />
<style>
     body {
            background: linear-gradient(45deg, #ffffff, #076bb921);
            height: 100vh;
            display: flex;
            justify-content: center;
            align-items: center;
            font-family: 'Inter', sans-serif;
            font-size: 14px;
            margin: 0;
        }
    .login-card {
            min-width: 450px;
            border-radius: 10px;
            box-shadow: 0 4px 8px rgba(0,0,0,0.1);
            background-color: #fff;
            padding: 20px;
        }
        @media (max-width: 650px) {
    .login-card {
        min-width: 90%;
    }
}
</style>
</head>
<body>
    <form id="form1" runat="server">
                    <div class="login-card">
                    <h3 class="text-center mb-4">Admin Login</h3>
                    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" />
                    <div class="mb-3">
                        <label>Username</label>
                        <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" />
                        <asp:RequiredFieldValidator ID="reqUser" runat="server"
                            ControlToValidate="txtUsername"
                            ErrorMessage="Username is required"
                            ForeColor="Red"
                            Display="Dynamic" />
                    </div>
                    <div class="mb-3">
                        <label>Password</label>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password" />
                        <asp:RequiredFieldValidator ID="reqPass" runat="server"
                            ControlToValidate="txtPassword"
                            ErrorMessage="Password is required"
                            ForeColor="Red"
                            Display="Dynamic" />
                    </div>
                    <div class="d-grid">
                        <asp:Button ID="btnLogin" runat="server" Text="Login"
                            CssClass="btn btn-primary"
                            OnClick="btnLogin_Click" />
                    </div>
                        </div>
                
    </form>
</body>
</html>


