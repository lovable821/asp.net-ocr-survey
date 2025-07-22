<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Survey.Login" %>

<!DOCTYPE html>


<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Login</title>

    <!-- Bootstrap 5.0.2 CSS -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" 
          rel="stylesheet" />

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
        input, button, label {
            font-size: 14px;
            font-weight: 500;
        }
        .modal-body {
            max-height: 400px;
            overflow-y: auto;
        }
        .btn-primary, .btn-outline-primary {
            border-radius: 6px;
            font-weight: 600;
        }
    </style>
</head>
<body>

    <form id="form1" runat="server">
        <div class="login-card">
            <h3 class="mb-3 text-center">Login</h3>

            <!-- Store Code -->
            <div class="mb-3">
                <label for="txtStoreCode" class="form-label">Store ROID</label>
                <asp:TextBox ID="txtStoreCode" runat="server" CssClass="form-control" placeholder="Enter Store ROID" ReadOnly="true"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvStoreCode" runat="server"
                    ControlToValidate="txtStoreCode" ErrorMessage="Store ROID is required"
                    CssClass="text-danger small mt-1" Display="Dynamic" />
            </div>

            <!-- Mobile No -->
            <div class="mb-3">
                <label for="txtMobileNo" class="form-label">Mobile No</label>
                <asp:TextBox ID="txtMobileNo" runat="server" CssClass="form-control" placeholder="Enter Mobile No" TextMode="Phone"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvMobileNo" runat="server"
                    ControlToValidate="txtMobileNo" ErrorMessage="Mobile No is required"
                    CssClass="text-danger small mt-1" Display="Dynamic" />
                <asp:RegularExpressionValidator ID="revMobileNo" runat="server"
                    ControlToValidate="txtMobileNo"
                    ErrorMessage="Mobile No must start with 60 and contain only numbers"
                    CssClass="text-danger small mt-1"
                    Display="Dynamic"
                    ValidationExpression="^60\d{8,}$" />
            </div>

            <!-- Request SMS Button -->
            <div class="d-grid mb-3">
                <!-- Request SMS Button -->
<div class="d-grid mb-3">
    <asp:Button ID="btnRequestSms" runat="server" Text="Request SMS" CssClass="btn btn-outline-primary"
        OnClientClick="startCountdown(); return false;" />
</div>

            </div>
            <div id="pnlTAC">
            <!-- TAC -->
            <div class="mb-3">
                <label for="txtTAC" class="form-label">TAC</label>
                <asp:TextBox ID="txtTAC" runat="server" CssClass="form-control" placeholder="Enter TAC"></asp:TextBox>
                <asp:RequiredFieldValidator ID="rfvTAC" runat="server"
                    ControlToValidate="txtTAC" ErrorMessage="TAC is required"
                    CssClass="text-danger small mt-1" Display="Dynamic" />
            </div>

            <!-- Terms and Conditions -->
            <div class="mb-3 form-check">
                <input type="checkbox" class="form-check-input" id="chkTerms" onchange="toggleSubmitButton()" />
                <label class="form-check-label" for="chkTerms">
                    I agree to the <a href="#" onclick="openModal()">Terms and Conditions</a>
                </label>
            </div>

            <!-- Submit Button -->
            <div class="d-grid">
                <asp:Button OnClick="btnSubmit_Click" ID="btnSubmit" runat="server" Text="Submit" CssClass="btn btn-primary" Enabled="false" />
            </div>
            <div>
                <asp:Label CssClass="text-danger" ID="lblError" Text="" runat="server" />
            </div>
                </div>
        </div>
    </form>

    <!-- Terms and Conditions Modal -->
    <div class="modal fade " id="termsModal" tabindex="-1" aria-labelledby="termsModalLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-scrollable modal-dialog-centered modal-lg">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="termsModalLabel">Terms and Conditions</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                  <h2>PRIVACY POLICY:</h2> 
                    <p>
We respect the privacy of individuals and the use of their personal data. Personal data which we have obtained from publicly available sources and/or directly from you including without limitation, your name, contact details, behavioural data and any other personal data obtained hereafter (collectively known as "Personal Data") is recorded, stored or otherwise processed to investigate the behaviour, needs, attitudes, opinions, motivations or other characteristics of individuals, companies or other organisations, in order to provide information to our clients, government, commercial and not-for-profit organisations, which will assist them in making decisions about their products and services, to communicate information or recommendations about our client’s products and services, for verification, identification or due diligence related to Know Your Customer purposes, to contact you for the administration or relationship management purposes, to notify you of any issues or unusual activity related to your Personal Data, or any other purpose which we will notify you of at the time of obtaining your consent (collectively known as "Purpose"). Personal Data will not be used for any purpose other than the stated Purpose in the foregoing and will be stored in a manner that is reasonably secure for as long as it is necessary for the fulfilment of the Purpose. 
By ticking this box, you consent to your Personal Data being disclosed, and you represent and warrant that you have the consent of third parties whose Personal Data you have provided in the course of accessing / using this website (if any) to disclose, to CHINT IT SOLUTION third parties such as agents, affiliates, professional advisers, service providers, business partners, where necessary, and who may be located outside of Malaysia, to process the same in relation to the Purpose. Please note that it will be necessary for us to process your Personal Data for the Purpose, without which you will not be able to access / use this website. 
You may request access to or for correction of your Personal Data or to limit the processing thereof at anytime hereafter by submitting such request to us at CHIN111@HOTMAIL.COM. We may from time to time and without prior notice modify, update or amend the terms of this Privacy Policy. Any enquiries or complaints with respect to your Personal Data or this Privacy Policy should also be channeled to us in this manner.

</p>
 <h2>
DASAR PRIVASI:</h2> 
                    <p>
Kami menghormati privasi individu dan penggunaan data peribadi mereka. Data peribadi yang kami kumpulkan dari sumber umum sedia ada dan/atau secara langsung dari anda tanpa had tertentu, yang termasuk, nama, maklumat perhubungan, data tingkah laku dan lain-lain jenis data peribadi yang dikumpul selepas ini (dikenali secara kolektif sebagai “Data Peribadi”) adalah direkodkan, disimpan atau diproses bagi tujuan kajian untuk memahami tingkah laku, keperluan, sikap, pendapat, motivasi atau ciri-ciri lain individu, syarikat atau organisasi lain, untuk membekalkan maklumat kepada pelanggan kami, kerajaan, organisasi komersial dan tidak berasaskan keuntungan, yang akan membantu mereka dalam membuat keputusan mengenai produk dan perkhidmatan mereka, untuk menyampaikan maklumat atau cadangan tentang produk dan perkhidmatan pelanggan kami, untuk verifikasi, identifikasi, atau usaha wajar (due diligence) berkaitan tujuan Mengetahui Pelanggan (Know Your Customer), untuk menguhubungi anda untuk tujuan pentadbiran atau pengurusan perhubungan, untuk memaklumkan anda berkenaan sebarang isu atau aktiviti luar biasa berkenaan Data Peribadi anda, atau apa-apa tujuan lain yang mana kami akan maklumkan anda ketika mendapatkan persetujuan anda (dikenali secara kolektif sebagai “Tujuan”). Data Peribadi ini tidak akan digunakan untuk kegunaan lain selain daripada Tujuan yang telah dinyatakan dan akan disimpan dengan cara yang cukup selamat (reasonably secure) untuk selama ia diperlukan untuk memenuhi Tujuan. 
Dalam menanda kotak ini, anda setuju bahawa Data Peribadi anda boleh dikongsi (disclosed), dan anda memberi jaminan bahawa anda mempunyai persetujuan pihak ketiga yang Data Peribadinya telah anda berikan sewaktu mengakses / menggunakan laman web ini (jika ada) untuk dikongsikan kepada pihak-pihak ketiga CHIN IT SOLUTION seperti agen, affiliate, penasihat professional, pembekal perkhidmatan, rakan kongsi perniagaan, sekiranya perlu, dan mana-mana pihak yang mungkin berada di luar Malaysia, untuk memproses yang sama berkaitan Tujuan tersebut. Sila ambil maklum bahawa kami perlu memproseskan Data Peribadi anda untuk Tujuan tersebut, jika tidak, anda tidak boleh mengakses / mengguna laman web ini. 
Anda boleh mendapatkan akses atau mengemaskini Data Peribadi anda atau mengehadkan pemprosesannya pada bila-bila masa selepas ini dengan membuat permohonan di CHIN111@HOTMAIL.COM. Kami boleh, dari semasa ke semasa, tanpa notis terdahulu, mengubah, mengemaskini atau memperbetul syarat-syarat Dasar Peribadi ini. Sebarang pertanyaan atau aduan berkaitan Data Peribadi anda atau Dasar Peribadi ini juga haruslah disalurkan kepada kami dengan cara ini.

</p>


                    </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

    <!-- Bootstrap 5.0.2 JS -->
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.bundle.min.js"></script>
  
    <script>
        window.onload = function () {
            var storeId = Math.floor(100000 + Math.random() * 900000); // 6 digit random
            var mobileNo = "60" + Math.floor(100000000 + Math.random() * 900000000); // 60XXXXXXXXX
            document.getElementById('<%= txtStoreCode.ClientID %>').value = storeId;
             document.getElementById('<%= txtMobileNo.ClientID %>').value = mobileNo;
        };

        $("#pnlTAC").hide();
        
        function toggleSubmitButton() {
            var chkTerms = document.getElementById("chkTerms");
            var btnSubmit = document.getElementById("<%= btnSubmit.ClientID %>");
            btnSubmit.disabled = !chkTerms.checked;
        }

        
        function openModal() {
            var myModal = new bootstrap.Modal(document.getElementById('termsModal'));
            myModal.show();
        }

        function startCountdown() {
            var mobileNo = document.getElementById("<%= txtMobileNo.ClientID %>").value;
        var btn = document.getElementById("<%= btnRequestSms.ClientID %>");

            
            var mobileRegex = /^60\d{8,}$/;
            if (!mobileRegex.test(mobileNo)) {
                alert("Mobile No must start with 60 and contain only numbers");
                return false;
            }

            
            $.ajax({
                type: "POST",
                url: "otp.asmx/SendOTP",
                data: JSON.stringify({ mobileNo: mobileNo }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    console.log(response);
                    if (response.d.Status == 1) {
                        $("#pnlTAC").show();
                        
                        var countdown = 60; 

                        showPanelForFiveMinutes();

                        btn.disabled = true;
                        btn.value = "Wait " + countdown + "s";

                        var timer = setInterval(function () {
                            countdown--;
                            btn.value = "Wait " + countdown + "s";

                            if (countdown <= 0) {
                                clearInterval(timer);
                                btn.disabled = false;
                                btn.value = "Request SMS";
                               
                            }
                        }, 1000);
                    } else {
                        alert("Failed to send OTP: " + response.d);
                    }
                },
                error: function (xhr, status, error) {
                    alert("Error sending OTP: " + xhr.responseText);
                }
            });

            return false; 
        }

        function showPanelForFiveMinutes() {
            $("#pnlTAC").show(); 
            setTimeout(function () {
                $("#pnlTAC").hide(); 
            }, 300000); 
        }

    </script>
</body>
</html>
