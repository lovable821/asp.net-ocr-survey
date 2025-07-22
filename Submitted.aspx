<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Submitted.aspx.cs" Inherits="Survey.Submitted" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
      <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" 
          rel="stylesheet" 
          integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" 
          crossorigin="anonymous">
    <link href="https://fonts.googleapis.com/css2?family=Inter:wght@400;500;600&display=swap" rel="stylesheet">

    <title></title>
     <style>
        body {
            background-color: #f8f9fa;
            background:linear-gradient(45deg, #ffffff, #076bb921);
            height: 100vh;
            margin: 0;
              font-family: 'Inter', sans-serif !important;
              font-size:14px;
        }
        input, button, label{
            font-size:14px !important;
            font-weight:500 !important;
        }
        .login-card {
            min-width: 350px;
        }
    </style>
</head>
<body class="d-flex justify-content-center  align-items-center">

    <form id="form1" runat="server">
      <div class="login-card card text-center">
    <div class="card-body p-4">

        <!-- Success Message -->
        <div class="alert alert-success text-center fw-bold fs-5" role="alert">
            
                Record submitted successfully!
        </div>

        <p class="mb-1  text-center">What would you like to do next?</p>

        <div class="d-flex gap-2 mt-3 justify-content-center">
            <asp:Button ID="btnSubmitNew" OnClick="btnSubmitNew_Click" runat="server" Text="Submit New Record" 
                CssClass="btn btn-outline-primary" />
            <asp:Button ID="btnViewHistory" OnClick="btnViewHistory_Click" runat="server" Text="View History" 
                CssClass="btn btn-primary" />
        </div>

    </div>
</div>

    </form>
</body>
</html>
