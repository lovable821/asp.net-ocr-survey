<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Receipt.aspx.cs" Inherits="Project_Survey.Receipt" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Receipt Form</title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <!-- Bootstrap 5 -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.bundle.min.js"></script>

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
            width: 200px;
            height: 200px;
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

        .loading-center {
            position: absolute;
            left: 0;
            right: 0;
            top: 0;
            bottom: 0;
            display: flex;
            align-items: center;
            justify-content: center;
            background: rgba(255,255,255,0.7);
            z-index: 10;
            font-size: 1.5rem;
            height: 100%;
            width: 100%;
        }

        .card-body {
            position: relative;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server" enctype="multipart/form-data">
        <asp:HiddenField runat="server" ID="hfOcrData" />
        <div class="container mt-4 pb-5">
            <div class="row">
                <!-- User Login ID -->
                <div class="col-md-12 mt-3">
                    <asp:Label runat="server" ID="lblUserLoginId" CssClass="form-label" Text="User ID: " />
                </div>

                <!-- Date -->
                <div class="col-md-12 mt-3">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <label for="date" class="form-label">Date</label>
                            <asp:TextBox runat="server" ID="date" MaxLength="20" CssClass="form-control" />
                        </div>
                    </div>
                </div>

                <!-- Image Upload -->
                <div class="col-md-12 mt-3">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <label class="form-label">Upload Receipt Image (One picture, one receipt ONLY)</label>
                            <div class="mb-3">
                                <asp:Image runat="server" ID="previewImg" CssClass="preview-img" />
                            </div>
                            <div class="file-upload" onclick="document.getElementById('<%= fuUpload.ClientID %>').click();">
                                <i class="fa fa-upload"></i> Click to upload image
                                <asp:FileUpload
                                    runat="server"
                                    ID="fuUpload"
                                    accept="image/png, image/jpg, image/jpeg, image/webp"
                                    onchange="ImagePreview(this)"
                                    Style="display: none;" />
                            </div>
                            <asp:CustomValidator
                                runat="server"
                                ID="validatorMobile_Img"
                                CssClass="invalid-feedback"
                                ErrorMessage="Please upload a valid image."
                                Display="Dynamic" />
                        </div>
                    </div>
                </div>

                <!-- Receipt No -->
                <div class="col-md-12 mt-3">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <label for="txtReceipt_No" class="form-label">Receipt No</label>
                            <asp:TextBox runat="server" ID="txtReceipt_No" MaxLength="20" CssClass="form-control" />
                        </div>
                    </div>
                </div>

                <!-- Product Quantities -->
                <div class="col-md-12 mt-3">
                    <div class="card shadow-sm">
                        <div class="card-body">
                            <label class="form-label">DH Qty (pack)</label>
                            <asp:TextBox runat="server" ID="txtQty_DH" MaxLength="3" CssClass="form-control" TextMode="Number" />
                        </div>
                    </div>
                </div>

                <!-- Submit Button -->
                <div class="col-md-12 mt-3">
                   <asp:Button
                    CssClass="btn btn-primary w-100"
                    Text="Submit"
                    ID="Button1"
                    OnClientClick="submitFormAjax(); return false;"
                    runat="server" />
                </div>
            </div>
        </div>

        <div id="loadingIndicator" style="display:none;" class="loading-center">
            <span>
                <i class="fa fa-spinner fa-spin"></i> Loading...
            </span>
        </div>

        <!-- JavaScript -->
        <script>
            function ImagePreview(input) {
                var file = input.files[0];
                if (file) {
                    var fileType = file.type;
                    var validTypes = ["image/jpeg", "image/jpg", "image/png", "image/webp"];
                    if (!validTypes.includes(fileType)) {
                        alert("Only image files (JPG, JPEG, PNG, WEBP) are allowed.");
                        input.value = ""; // Clear the invalid file  
                        return;
                    }
                }
                if (input.files && input.files[0]) {
                    let reader = new FileReader();
                    reader.onload = function (e) {
                        document.getElementById('<%= previewImg.ClientID %>').src = e.target.result;

                        // Show loading indicator
                        document.getElementById('loadingIndicator').style.display = 'flex';

                        // Call the OCR API
                        var formData = new FormData();
                        formData.append("file", input.files[0]);

                        $.ajax({
                            url: "Handler/OCRHandler.ashx",
                            type: "POST",
                            data: formData,
                            processData: false,
                            contentType: false,
                        }).done(res => {
                            document.getElementById('loadingIndicator').style.display = 'none';

                            if (res.success) {
                                const data = res.data;
                                window.lastOcrData = data;
                                if (data.IsInvoiceNo_Existed) {
                                    alert(`Invoice no already sbumitted on ${data.Prev_Submission_Date}`);
                                    return;
                                }
                                // Store OCR data as JSON in hidden field for server-side use
                                document.getElementById('<%= hfOcrData.ClientID %>').value = JSON.stringify(data);
                                document.getElementById('<%= date.ClientID %>').value = data.Date;
                                document.getElementById('<%= txtReceipt_No.ClientID %>').value = data.InvoiceNo;
                                const dunhillItem = data.Items && data.Items.length > 0 ? (data.Items.find(item => item.Item.toLowerCase().includes("dunhill")) || data.Items[0]) : null;
                                if (dunhillItem && typeof dunhillItem.Quantity !== "undefined" && dunhillItem.Quantity !== null) {
                                    document.getElementById('<%= txtQty_DH.ClientID %>').value = dunhillItem.Quantity;
                                } else {
                                    document.getElementById('<%= txtQty_DH.ClientID %>').value = 0;
                                }
                            } else {
                                alert("Failed to extract data from the image. Please try again.");
                            }
                        }).fail(() => {
                            document.getElementById('loadingIndicator').style.display = 'none';
                        });
                    };
                    reader.readAsDataURL(input.files[0]);
                }
            }

            function submitFormAjax() {
                var receiptNo = document.getElementById('<%= txtReceipt_No.ClientID %>').value;
                var qtyDH = document.getElementById('<%= txtQty_DH.ClientID %>').value;
                var fileInput = document.getElementById('<%= fuUpload.ClientID %>');
                var ocrData = document.getElementById('<%= hfOcrData.ClientID %>').value;

                if (!fileInput.files.length) {
                    alert("Please upload an image.");
                    return;
                }

                // Show loading indicator
                document.getElementById('loadingIndicator').style.display = 'flex';

                var formData = new FormData();
                formData.append("ReceiptNo", receiptNo);
                formData.append("QtyDH", qtyDH);
                formData.append("file", fileInput.files[0]);
                formData.append("OcrData", ocrData);

                $.ajax({
                    url: "Handler/ReceiptHandler.ashx",
                    type: "POST",
                    data: formData,
                    processData: false,
                    contentType: false,
                    success: function (response) {
                        document.getElementById('loadingIndicator').style.display = 'none';
                        try {
                            var res = typeof response === "string" ? JSON.parse(response) : response;
                            if (res.success) {
                                alert("Data submitted successfully!");
                            } else {
                                alert(res.message || "Failed to submit data.");
                            }
                        } catch (e) {
                            alert("Unexpected server response.");
                        }
                    },
                    error: function () {
                        document.getElementById('loadingIndicator').style.display = 'none';
                        alert("Failed to submit data. Please try again.");
                    }
                });
            }
        </script>
    </form>
</body>
</html>