<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ReceiptDlt.aspx.cs" Inherits="Project_Survey.ReceiptDlt" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Receipt Form</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <!-- Bootstrap 5 -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous">
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-MrcW6ZMFYlzcLA8Nl+NtUVF0sA7MsXsP1UyJoMp4YLEuNSfAP+JcXn/tWtIaxVXM" crossorigin="anonymous"></script>
    <link href="Content/main.css" rel="stylesheet" />
    <!-- Font Awesome for icons -->
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />

    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f8f9fa;
            color: #212529;
        }

        .form-label {
            font-weight: 600;
        }

        .preview-img {
            width: 80%;
            min-height: 200px;
            object-fit: cover;
            border: 2px dashed #ced4da;
            margin-bottom: 10px;
        }

        .file-upload {
            cursor: pointer;
            border: 2px dashed #ced4da;
            padding: 10px;
            text-align: center;
            background-color: #f8f9fa;
            border-radius: 5px;
            transition: background-color 0.2s ease;
        }

            .file-upload:hover {
                background-color: #e9ecef;
            }

        .invalid-feedback {
            display: block;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <nav class="navbar navbar-expand navbar-dark bg-primary">
            <div class="container">

                <div class="collapse navbar-collapse" id="navbarSupportedContent">
                    <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                        <li class="nav-item dropdown">
                            <a class="nav-link dropdown-toggle btn bg-white text-dark" href="#" id="navbarDarkDropdownMenuLink" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                                <i class="fa fa-bars"></i>
                                Menu
                            </a>
                            <ul class="dropdown-menu dropdown-menu-light" aria-labelledby="navbarDarkDropdownMenuLink">
                                <li><a class="dropdown-item" href="ReceiptListing.aspx">All Receipt</a></li>
                                  <li>
                                    <asp:LinkButton ID="btnLogout" CausesValidation="false" runat="server" CssClass="dropdown-item" OnClick="btnLogout_Click">Logout</asp:LinkButton>
                                </li>
                            </ul>
                        </li>
                    </ul>

                </div>
                <div class="d-flex">
                    <asp:Label ID="lblUserLoginId" CssClass="text-white" Text="User Login ID" runat="server" />
                </div>
            </div>
        </nav>
        <div class="container mt-4 pb-5">
            <div class="row">
                <!-- Store Code -->
                <div class="col-md-12">
                    <div class="card shadow-sm">
                        <div class="card-body d-flex flex-column flex-md-row justify-content-between">
                            <div class="mb-3">
                                <label for="txtStore_Code" class="form-label">Store ROID <span class="text-danger"></span></label>
                                <asp:TextBox runat="server" ID="txtStore_Code" MaxLength="50" CssClass="form-control" ReadOnly="true" />
                                <asp:RequiredFieldValidator
                                    ControlToValidate="txtStore_Code"
                                    ErrorMessage="This is a required field"
                                    Display="Dynamic"
                                    CssClass="invalid-feedback"
                                    runat="server" />
                            </div>
                             
                        </div>
                    </div>
                </div>

                <!-- Image Upload -->
                <div class="col-md-12 mt-3">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <label class="form-label">Receipt Image</label>
                            <div class="mb-3">
                                <asp:Image runat="server" ID="previewImg" CssClass="preview-img" />
                            </div>
                            <%--<div class="file-upload">
                                <i class="fa fa-upload"></i>Click to upload image
                                <asp:FileUpload
                                    runat="server"
                                    ID="fuUpload"
                                    accept="image/png, image/jpg, image/jpeg, image/webp"
                                    onchange="ImagePreview(this)"
                                    Style="display: none;" />
  


                            </div>--%>
                            <%--<asp:CustomValidator
                                ID="validatorMobile_Img"
                                ControlToValidate="fuUpload"
                                ErrorMessage="Invalid file type"
                                CssClass="invalid-feedback"
                                runat="server" />--%>
                        </div>
                    </div>
                </div>

                <!-- Receipt No -->
                <div class="col-md-12 mt-3">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <label for="txtReceipt_No"  class="form-label">Receipt No <span class="text-danger">*</span></label>
                            <asp:TextBox runat="server"  ID="txtReceipt_No" MaxLength="20" CssClass="form-control" />
                           

                        </div>
                    </div>
                </div>

                <div class="col-md-12 mt-3">
    <div class="card shadow-sm">
        <div class="card-body d-flex flex-column flex-md-row justify-content-between">
            <!-- DH Qty -->
            <div class="mb-3">
                <label class="form-label">DH Qty (pack)</label>
                <asp:TextBox runat="server" ID="txtDHQtyPack" MaxLength="3" CssClass="form-control" TextMode="Number" ReadOnly="true" />
                 
            </div>
             
        </div>
    </div>
</div>

                

                <!-- Product Quantities -->
                <div class="col-md-12 mt-3">
    <div class="card shadow-sm">
        <div class="card-body d-flex flex-column flex-md-row justify-content-between">
            <!-- Receipt No -->
            <div class="mb-3">
                <label class="form-label">Overwrite Receipt No</label>
                <asp:TextBox runat="server" ID="txtReceipt_No_Actual" MaxLength="20" CssClass="form-control" TextMode="SingleLine" />
                    <asp:RequiredFieldValidator Enabled="false" ID="validatorReceipt_No_Empty" ErrorMessage="Receipt no is required" ControlToValidate="txtReceipt_No_Actual" runat="server" CssClass="text-danger small mt-1" Display="Dynamic" />
                    <asp:CustomValidator Enabled="false" ID="validatorReceipt_No_IsValid" ErrorMessage="" ControlToValidate="txtReceipt_No_Actual" runat="server" />
            </div>
             
        </div>
        <div class="card-body d-flex flex-column flex-md-row justify-content-between">
            <!-- DH Qty -->
            <div class="mb-3">
                <label class="form-label">Overwrite DH Qty (pack)</label>
                <asp:TextBox runat="server" ID="txtQty_DH_Actual" MaxLength="3" CssClass="form-control" TextMode="Number"  />
                 
                <asp:RangeValidator 
                    ID="rvQty_DH" 
                    runat="server" 
                    ControlToValidate="txtQty_DH_Actual" 
                    MinimumValue="0" 
                    MaximumValue="999" 
                    Type="Integer" 
                    ErrorMessage="please key in actual qty" 
                    CssClass="text-danger" 
                    Display="Dynamic" />
            </div>
             
        </div>
    </div>
</div>
                <div class="col-md-12 mt-3">
    <div class="card shadow-sm">
        <div class="card-body d-flex flex-column flex-md-row justify-content-start">
            <div class="me-3">
                <asp:RadioButton ID="rdoAccept" runat="server" GroupName="DecisionGroup" Text="Approve     " CssClass="me-2 decision-option" />
            </div>
            <div class="me-3">
                <asp:RadioButton ID="rdoReject" runat="server" GroupName="DecisionGroup" Text="Reject" CssClass="me-2 decision-option" />
            </div>
        </div>

        <!-- Reject Reason Dropdown -->
        <div id="rejectReasonPanel" class="p-3" style="display: none;">
            <label for="ddlRejectReason" class="form-label">Select Reject Reason</label>
            <asp:DropDownList ID="ddlRejectReason" runat="server" CssClass="form-select">
                <asp:ListItem Text="-- Select Reason --" Value="" />
                <asp:ListItem Text="Duplication" Value="Duplication" />
                <asp:ListItem Text="Invalid" Value="Invalid" />
                <asp:ListItem Text="Multiple receipts" Value="Multiple receipts" />
                <asp:ListItem Text="Others" Value="Others" />
            </asp:DropDownList>
              <div id="otherReasonBox" class="mt-3" >
                <label for="txtOtherReason" class="form-label">Enter Reason</label>
               <asp:TextBox 
    ID="txtOtherReason" 
    runat="server" 
    CssClass="form-control" 
    TextMode="MultiLine" 
    Rows="3" 
    Placeholder="Enter custom reason...">
</asp:TextBox>

                  </div>
        </div>
    </div>
</div>

               <div class="col-md-12 mt-3">
                    <asp:Button
                        CssClass="btn btn-primary w-100"
                        Text="Submit"
                        ID="btnSumit"
                        OnClick="btnSubmit_Click"
                        runat="server" />
                </div>
        </div>
</div>
        <!-- Hidden Field for Image -->
        <asp:HiddenField runat="server" ID="imgHidden" />

        <!-- JavaScript -->
        <script>
            function ImagePreview(input) {
                var file = input.files[0];
                if (file) {
                    var fileType = file.type;
                    var validTypes = ["image/jpeg", "image/jpg", "image/png", "image/webp", "image/gif", "image/bmp"];
                    if (!validTypes.includes(fileType)) {
                        alert("Only image files (JPG, JPEG, PNG, WEBP, GIF, BMP) are allowed.");
                        input.value = ""; // Clear the invalid file  
                    }
                }
                if (input.files && input.files[0]) {
                    let reader = new FileReader();
                    reader.onload = function (e) {
                        document.getElementById('<%= previewImg.ClientID %>').src = e.target.result;
                        document.getElementById('<%= imgHidden.ClientID %>').value = e.target.result;
                    };
                    reader.readAsDataURL(input.files[0]);
                }
            }

            // Make the file upload clickable
            <%--document.querySelector('.file-upload').addEventListener('click', () => {
                document.getElementById('<%= fuUpload.ClientID %>').click();
            });--%>
            window.addEventListener("DOMContentLoaded", function () {
                const acceptRadio = document.getElementById("<%= rdoAccept.ClientID %>");
                 const rejectRadio = document.getElementById("<%= rdoReject.ClientID %>");
                 const rejectReasonPanel = document.getElementById("rejectReasonPanel");

                 function toggleRejectPanel() {
                     if (rejectRadio.checked) {
                         rejectReasonPanel.style.display = "block";
                     } else {
                         rejectReasonPanel.style.display = "none";
                     }
                 }

                 acceptRadio.addEventListener("change", toggleRejectPanel);
                 rejectRadio.addEventListener("change", toggleRejectPanel);

                 toggleRejectPanel();
             });
        </script>
    </form>
</body>
</html>
