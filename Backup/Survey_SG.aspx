<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Survey_SG.aspx.cs" Inherits="Project_Survey.Survey_SG" %>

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

                                <asp:TextBox runat="server" ID="txtName" MaxLength="50" CssClass="mdl-textfield__input" />
                                <label class="mdl-textfield__label" for="sample3"></label>
                            </div>
                            <div class="text-danger">
                                <asp:RequiredFieldValidator ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="txtName" runat="server" />

                            </div>
                        </div>
                    </div>
                </div>

            </div>
            <div class="col-md-12">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5">
                        <label>
                            Age <span class="text-danger">*</span></label>
                        <br />
                        <%--<br />--%>
                        <%--<asp:RadioButtonList ID="rdAge" CssClass="radio" runat="server">
                            <asp:ListItem Text="Yes" />
                            <asp:ListItem Text="No" />
                        </asp:RadioButtonList>--%>
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">

                                <asp:TextBox runat="server" ID="txtAge" MaxLength="2" CssClass="mdl-textfield__input"   />
                                <label class="mdl-textfield__label" for="sample3"></label>
                            </div>

                        <div class="text-danger">
                             
                            <%--<asp:RangeValidator runat="server" Type="Integer" MinimumValue="18" MaximumValue="100" ControlToValidate="txtAge" ErrorMessage="Must at least 18 year old" />--%>
                            <asp:RequiredFieldValidator ID="validatorAge_Empty" ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="txtAge" runat="server" />
                            <asp:CustomValidator ID="validatorAge_IsValid" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtAge" runat="server" />
                             
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5">
                        <label>
                            Mobile Phone Number ( to accept TNG pin later )<br />
                            eg 0123456789</label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtMobileNo" MaxLength="13" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:RequiredFieldValidator ID="validatorMobile_Empty" ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="txtMobileNo" runat="server" />
                            <asp:CustomValidator ID="validatorMobile_IsValid" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtMobileNo" runat="server" />
                            <br />
                            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                ControlToValidate="txtMobileNo" ErrorMessage="Mobile number must start with 01. (eg 0123456789) "
                                ValidationExpression="^(01)\d{8}$"></asp:RegularExpressionValidator>--%>
                        </div>
                    </div>
                </div>
            </div>

            <%--<div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            What is favourite brand ?<br />(eg. Roth Merah, Roth Biru, LD Merah & etc)</label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtBrands" MaxLength="100" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                                <asp:RequiredFieldValidator ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="txtBrands" runat="server" />

                            </div>
                    </div>
                </div>
            </div>--%>
             
            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            Unique code<br />
                            Please scratch off the sticker to get the unique code</label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtCode" MaxLength="8" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:RequiredFieldValidator ID="validatorCode_Empty" ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="txtCode" runat="server" />
                            <asp:CustomValidator ID="validatorCode_IsValid" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtCode" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            Unique code 2<br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtCode2" MaxLength="8" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:CustomValidator ID="validatorCode_IsValid2" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtCode" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            Unique code 3<br />
                            
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtCode3" MaxLength="8" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:CustomValidator ID="validatorCode_IsValid3" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtCode" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            Unique code 4<br />
                            
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtCode4" MaxLength="8" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:CustomValidator ID="validatorCode_IsValid4" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtCode" runat="server" />
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-12 mt-3">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5 ">
                        <label>
                            Unique code 5<br />
                            
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtCode5" MaxLength="8" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:CustomValidator ID="validatorCode_IsValid5" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtCode" runat="server" />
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
