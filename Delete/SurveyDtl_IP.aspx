<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="SurveyDtl_IP.aspx.cs" Inherits="Project_Survey.SurveyDtl_IP" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <link href="Content/Material/css/mdb.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/icon?family=Material+Icons" />
    <link rel="stylesheet" href="https://code.getmdl.io/1.3.0/material.indigo-pink.min.css" />
    <script defer src="https://code.getmdl.io/1.3.0/material.min.js"></script>
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"
        integrity="sha256-/xUj+3OJU5yExlq6GSYGSHk7tPXikynS7ogEvDej/m4=" crossorigin="anonymous"></script>
    <style>
        body {
            font-family: var(--mdb-font-roboto);
            line-height: 1.6;
            background-color: #ede7f6;
            color: #000000;
        }

        .radio label {
            padding-left: 10px;
        }

        .material-icons {
            vertical-align: bottom;
            margin-right: 10px;
        }

        .file-upload {
            display: table;
            color: #fff;
        }

        #previewImg {
            margin-bottom: 2px;
        }

        input[type="file"] {
            display: none;
        }
    </style>

</head>
<body>
    <form id="form1" runat="server">

        <div class="container mt-3">

            <div class="row">
                <div class="col-md-12">
                    <%--<h4>Outlet ID : <asp:Label ID="lblOutlet" runat ="server" Text="" /></h4>--%>
                    <div class="demo-card-square mdl-card mdl-shadow--2dp w-100">
                        <div class="card-body p-5">
                            <label>
                                Name
                            ( Full Name as per IC ) <span class="text-danger">*</span></label><br />
                            <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">

                                <asp:TextBox runat="server" ID="txtName" MaxLength="50" ReadOnly="true" CssClass="mdl-textfield__input" />
                                <label class="mdl-textfield__label" for="sample3"></label>
                            </div>
                             
                        </div>
                    </div>
                </div>

            </div>
            <div class="col-md-12">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5">
                        <label>
                            Are you above 18 ? <span class="text-danger">*</span></label>
                        <br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                        <asp:TextBox runat="server" ID="txtAge" MaxLength="10" ReadOnly="true" CssClass="mdl-textfield__input" />
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5">
                        <label>
                            Mobile Phone Number ( to accept TNG )<br />
                            eg 0123456789</label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtMobileNo" MaxLength="12" ReadOnly="true" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                         
                    </div>
                </div>
            </div>
             
            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            SKU Purchased ?
                        </label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtBrand" ReadOnly="true" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                         
                    </div>
                </div>
            </div>
             
            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5">
                        <label>
                            7-11 Cashier Name</label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtCashier" ReadOnly="true" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                         
                    </div>
                </div>
            </div>

            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                     
                         
                         
                            <div class="card-body p-5 ">
                                <label>
                                    Receipt Photo</label><br />

                                <div class="w-100 d-flex justify-content-start">
                                    <asp:Image runat="server" ClientIDMode="Static" ID="previewImg" Width="640" />

                                </div>
                            </div>
                                 
 
                         
                     
                </div>
            </div>

            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            Status
                        </label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:DropDownList runat="server" ID="cboStatus" CssClass="mdl-textfield__input">
                                <asp:ListItem Value=""></asp:ListItem>
                                <asp:ListItem Value="Pending">Pending</asp:ListItem>
                                <asp:ListItem Value="Completed">Completed</asp:ListItem>
                                 </asp:DropDownList>
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:RequiredFieldValidator InitialValue="" ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="cboStatus" runat="server" />

                        </div>
                    </div>
                </div>
            </div>

<div class="col-md-12 mt-3">

            <asp:Button CssClass="mdl-button mdl-js-button mdl-button--raised mdl-button--colored" Text="Submit" ID="btnSumit" OnClick="btnSubmit_Click" runat="server" />
            <%--<asp:Button CssClass="mdl-button mdl-js-button mdl-button--primary" Text="Clear Form" ID="btnClear" runat="server" />--%>
        </div>
        </div>

        
      

        <br />
        <br />
         
    </form>

</body>
</html>
