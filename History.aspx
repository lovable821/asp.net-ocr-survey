<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="History.aspx.cs" Inherits="Survey.History" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" integrity="sha384-EVSTQN3/azprG1Anm3QDgpJLIm9Nao0Yz1ztcQTwFspd3yD65VohhpuuCOmLASjC" crossorigin="anonymous">
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.bundle.min.js" integrity="sha384-MrcW6ZMFYlzcLA8Nl+NtUVF0sA7MsXsP1UyJoMp4YLEuNSfAP+JcXn/tWtIaxVXM" crossorigin="anonymous"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.5.1/css/all.min.css" />
   
    <link href="Content/main.css" rel="stylesheet" />
    <title>History</title>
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
                                <%--<li><a class="dropdown-item" href="Receipt.aspx">New</a></li>--%>
                                <asp:LinkButton ID="btnNew" runat="server" CssClass="dropdown-item" OnClick="btnNew_Click">New</asp:LinkButton>
                                <li><a class="dropdown-item text-primary" href="History.aspx">History</a></li>
                              <li>
                                    <asp:LinkButton ID="btnLogout" runat="server" CssClass="dropdown-item" OnClick="btnLogout_Click">Logout</asp:LinkButton>
                                </li>

                            </ul>
                        </li>
                    </ul>

                </div>
                <div class="d-flex">
                    <asp:Label id="lblUserLoginId" CausesValidation="false" CssClass="text-white" Text="User Login ID" runat="server" />
                </div>
            </div>
        </nav>
        <div class="container">
            <div class="row">
                <div class="co-12">

                    <div class="w-100 mt-4">
                        <h2 class="mb-1 fs-4">History</h2>
                        <p class="text-muted mb-4">  <asp:Label Text="" ID="lblGrandTotal" runat="server" />
                       </p>

                    </div>
                    <div class="w-100">
                        <div class="table-responsive  rounded-3 bg-white">
                            <asp:GridView ID="gvData" runat="server"
                                CssClass="table table-bordered table-striped table-hover" HeaderStyle-CssClass="bg-primary text-white"
                                AutoGenerateColumns="False"
                                OnRowDataBound="gvData_RowDataBound" PagerStyle-CssClass="grid-pager"
                                OnDataBound="gvData_DataBound">
                                <Columns>
                                    <asp:BoundField DataField="CREATED_DATE" HeaderText="Date" dataformatstring="{0:yyyy-MM-dd hh:mm tt}" ItemStyle-Width="100"  ItemStyle-Font-Size="Smaller"/>
                                    <asp:BoundField DataField="RECEIPT_NO" HeaderText="Receipt No" ItemStyle-Width="100" ItemStyle-Font-Size="Small"/>
                                    <asp:BoundField DataField="QTY_TOTAL" HeaderText="Submitted Qty" ItemStyle-Width="80" ItemStyle-Font-Size="Small"/>
                                    <asp:BoundField DataField="QTY_ACTUAL_TOTAL" HeaderText="Approved Qty" ItemStyle-Width="80" ItemStyle-Font-Size="Small" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <asp:Label ID="statusBadge" runat="server" Text='<%# Eval("SURVEY_STATUS") %>'></asp:Label>
                                            <br />
                                            <asp:Label ID="Label1" runat="server" Text='<%# Eval("REASON") %>' Font-Italic="true" Font-Size="X-Small"></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:TemplateField HeaderText="Action" ItemStyle-Width="80"  >
                                    <ItemTemplate>
                                        <a href='ReceiptDltView.aspx?PROJECT_ID=<%# Eval("PROJECT_ID") %>&SURVEY_ID=<%# Eval("SURVEY_ID") %>' class="btn btn-sm btn-info"  >
                                            View
                                        </a>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                </Columns>
                            </asp:GridView>

                        </div>
                    </div>

                </div>
            </div>
        </div>
    </form>
</body>
</html>
