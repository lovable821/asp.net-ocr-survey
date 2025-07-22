<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Survey_KB.aspx.cs" Inherits="Project_Survey.Survey_KB" %>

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
                                Nama (Nama Penuh seperti dalam IC)<span class="text-danger">*</span></label><br />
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
                            Umur <span class="text-danger">*</span></label>
                        <br />
                        <%--<br />--%>
                        <%--<asp:RadioButtonList ID="rdAge" CssClass="radio" runat="server">
                            <asp:ListItem Text="Yes" />
                            <asp:ListItem Text="No" />
                        </asp:RadioButtonList>--%>
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">

                            <asp:TextBox runat="server" ID="txtAge" MaxLength="2" CssClass="mdl-textfield__input" />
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
                            Nombor Telefon (untuk menerima Shopee Voucher)<br />
                            eg 0123456789</label><br />
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">
                            <asp:TextBox runat="server" ID="txtMobileNo" MaxLength="12" CssClass="mdl-textfield__input" />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>
                        <div class="text-danger">
                            <asp:RequiredFieldValidator ID="validatorMobile_Empty" ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="txtMobileNo" runat="server" />
                            <asp:CustomValidator ID="validatorMobile_IsValid" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtMobileNo" runat="server" />
                            <br />
                            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
ControlToValidate="txtMobileNo" ErrorMessage="Mobile number must start with 01 and digit length (10-12). (eg 0123456789) "
ValidationExpression="^(01)[0-9]{8,11}$"></asp:RegularExpressionValidator>--%>
                            <%--<asp:RegularExpressionValidator ID="RegularExpressionValidator1" runat="server"
                                ControlToValidate="txtMobileNo" ErrorMessage="Mobile number must start with 01. (eg 0123456789) "
                                ValidationExpression="^(01)\d{8}$"></asp:RegularExpressionValidator>--%>
                        </div>
                    </div>
                </div>
            </div>
             
             

            <div class="col-md-12">
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <div class="card-body p-5">
                        <label>
                            Berapa lama anda sudah menghisap rokok? (tahun) <span class="text-danger">*</span></label>
                        <br />
                        <%--<br />--%>
                        <%--<asp:RadioButtonList ID="rdAge" CssClass="radio" runat="server">
                            <asp:ListItem Text="Yes" />
                            <asp:ListItem Text="No" />
                        </asp:RadioButtonList>--%>
                        <div class="mdl-textfield mdl-js-textfield mdl-textfield--floating-label">

                            <asp:TextBox runat="server" ID="txtYear_Smoking" CssClass="mdl-textfield__input" MaxLength="2"  />
                            <label class="mdl-textfield__label" for="sample3"></label>
                        </div>

                        <div class="text-danger">
                            <asp:RequiredFieldValidator ID="validatorYearSmoking_Empty" ErrorMessage="<span class='material-icons'>error_outline</span><span>This is required field</span>" ControlToValidate="txtYear_Smoking" runat="server" />
                            <asp:CustomValidator ID="validatorYearSmoking_IsValid" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="txtYear_Smoking" runat="server" />
                        </div>
                    </div>
                </div>
            </div>




            <div class="col-md-12 mt-3">
                <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                    <asp:UpdatePanel ID="UpdatePanel" runat="server">
                        <Triggers>
                            <asp:PostBackTrigger ControlID="btnSumit" />
                        </Triggers>
                        <ContentTemplate>
                            <div class="card-body p-5 ">
                                <label>
                                    Gambar resit atau gambar 2 paket</label><br />

                                <div class="w-100 d-flex justify-content-start">
                                    <asp:Image runat="server" ClientIDMode="Static" ID="previewImg" Width="200" />

                                </div>

                                <label class="file-upload mdl-button mdl-js-button mdl-button--raised mdl-button--colored">
                                    <i class="material-icons mdc-button__icon" aria-hidden="true">attach_file</i>  Select Image
                             
                                    <asp:FileUpload onchange="SetImage(this);ImagePreview(this);" ClientIDMode="Static" accept="image/x-png,image/jpg,image/jpeg" runat="server" ID="fuUpload" CssClass="fileSize" />
                                </label>

                                <div class="text-danger">
                             <asp:CustomValidator ID="validatorMobile_Img" ErrorMessage="<span class='material-icons'>error_outline</span><span>Invalid Code</span>" ControlToValidate="fuUpload" runat="server" />
                            <br />
                             
                        </div>

                        </ContentTemplate>
                    </asp:UpdatePanel>
                </div>
            </div>
        </div>

        <div class="col-md-12 mt-3">

            <asp:Button CssClass="mdl-button mdl-js-button mdl-button--raised mdl-button--colored" Text="Submit" ID="btnSumit" OnClick="btnSubmit_Click" runat="server" />
            <%--<asp:Button CssClass="mdl-button mdl-js-button mdl-button--primary" Text="Clear Form" ID="btnClear" runat="server" />--%>
        </div>
      

        <br />
        <br />
        <asp:HiddenField runat="server" ID="imgHidden" />
        <script>
            var reader;
            function ImagePreview(input) {
                var file = $("input[type=file].fileSize").get(0).files[0];

                if (file) {
                    reader = new FileReader();

                    reader.onload = function (e) {
                        $("#previewImg").attr("src", reader.result);

                        $('#<%=previewImg.ClientID%>').prop('src', e.target.result)
                        $("#imgHidden").val($('#<%=previewImg.ClientID%>').attr('src'));
                    }

                    reader.readAsDataURL(file);
                }
            }
            $(function () {
                $('#<%=previewImg.ClientID%>').prop('src', $("#imgHidden").val());
            })
            $(document).ready(function () {


                $('.fileSize').on('change', function () {
                    var size =
                       (this.files[0].size / 1024 / 1024).toFixed(2);

                    if (size > 10) {
                        $('.btnfileUpload').prop('disabled', true);
                        alert("File must be between the size of 10 MB");
                    } else {
                        $('.btnfileUpload').prop('disabled', false);
                    }
                });
            });

        </script>
        <script type="text/javascript">
            const MAX_WIDTH = 640;
            const MAX_HEIGHT = 480;
            const MIME_TYPE = "image/jpeg";
            const QUALITY = 0.9;

            //const input = document.getElementById("img-input");
            //input.onchange = 
            function SetImage(ev) {
                debugger
                const file = ev.files[0]; // get the file
                const blobURL = URL.createObjectURL(file);
                const img = new Image();
                img.src = blobURL;
                img.onerror = function () {
                    URL.revokeObjectURL(this.src);
                    // Handle the failure properly
                    console.log("Cannot load image");
                };
                img.onload = function () {
                    URL.revokeObjectURL(this.src);
                    const [newWidth, newHeight] = calculateSize(img, MAX_WIDTH, MAX_HEIGHT);
                    const canvas = document.createElement("canvas");
                    canvas.width = newWidth;
                    canvas.height = newHeight;
                    const ctx = canvas.getContext("2d");
                    ctx.drawImage(img, 0, 0, newWidth, newHeight);
                    canvas.toBlob(
                        blob => {
                            // Handle the compressed image. es. upload or save in local state
                            var dt = new DataTransfer();
                            dt.items.add(new File([blob], file.name, { type: blob.type, }));
                            ev.files = dt.files;
                        },
                        MIME_TYPE,
                        QUALITY);
                    //document.getElementById("root").append(canvas);

                };
            };

            function calculateSize(img, maxWidth, maxHeight) {
                let width = img.width;
                let height = img.height;

                // calculate the width and height, constraining the proportions
                if (width > height) {
                    if (width > maxWidth) {
                        height = Math.round(height * maxWidth / width);
                        width = maxWidth;
                    }
                } else {
                    if (height > maxHeight) {
                        width = Math.round(width * maxHeight / height);
                        height = maxHeight;
                    }
                }
                return [width, height];
            }

            // Utility functions for demo purpose

            function displayInfo(label, file) {
                const p = document.createElement('p');
                p.innerText = `${label} - ${readableBytes(file.size)}`;
                document.getElementById('root').append(p);
            }

            function readableBytes(bytes) {
                const i = Math.floor(Math.log(bytes) / Math.log(1024)),
                    sizes = ['B', 'KB', 'MB', 'GB', 'TB', 'PB', 'EB', 'ZB', 'YB'];

                return (bytes / Math.pow(1024, i)).toFixed(2) + ' ' + sizes[i];
            }
// function setFiles(input, data = []) {
//     // Supported only by modern browsers
//     const dt = new ClipboardEvent('').clipboardData || new DataTransfer();

//     for (const file of data) {
//       dt.items.add(file);
//     }

//     if (dt.files.length) {
//       input.files = dt.files;
//     }
//   }
//   setFiles(document.getElementById('img-input1'), [blob]);
        </script>
 </form>

</body>
</html>
