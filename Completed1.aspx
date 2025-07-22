<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Completed1.aspx.cs" Inherits="Project_Survey.Completed1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />

    <link href="Content/Material/css/mdb.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="https://fonts.googleapis.com/icon?family=Material+Icons"/>
    <link rel="stylesheet" href="https://code.getmdl.io/1.3.0/material.indigo-pink.min.css"/>
      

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
           #js-container, #js-container1 {
            border: 0px solid yellow;
            position: relative;
            width: 304px;
            height: 304px;
            margin: 0 auto;
            -webkit-user-select: none;
            -moz-user-select: none;
            -ms-user-select: none;
            -o-user-select: none;
            user-select: none;
            padding: 0px;
            margin-bottom:20px;
        }

        #js-container, #js-container1 {
            border: 2px solid skyblue;
        }
         #js-container1{
             background-color:#f2f2f2;
             text-align:center;
         }
        .canvas {
            position: absolute;
            top: 0;
        }

    </style>
    
</head>
<body>
    <form id="form1" runat="server">
        <div class="container mt-3">
            <div class="row">
                       <asp:Panel runat="server" ID="pnlCoupon" Visible="true">
                    <div class="col-md-12 mt-3">
                    <div class="demo-card-square mdl-card mdl-shadow--2dp w-100 mt-4">
                        <div class="card-body p-5 ">
                            <div class="container" id="js-container">
                                <canvas class="canvas" id="js-canvas" width="300" height="300"></canvas>
                                <div class="form text-center" style="visibility: hidden;">
                                    <h3>The secret code is:</h3>
                                    <h1><code>
                                        <asp:Label ID="lblCoupon" Text="dhGBK12" runat="server" /></code></h1>
                                </div>

                            </div>
                        </div>
                    </div>
                </div>
                </asp:Panel>
                 <asp:Panel runat="server" ID="pnlMsg" Visible="false">
                      <div class="container" id="js-container1">
                      <h3>You Win</h3>
                                    <h1><code>
                                        <asp:Label ID="lblAmount" Text="" runat="server" /></code></h1>
                          </div>
                     </asp:Panel>
                <div class="col-md-12">
                    <%--<h4>Completed : <asp:Label ID="lblOutlet" runat ="server" Text="" /></h4>--%>
                    <div class="demo-card-square mdl-card mdl-shadow--2dp w-100">
                        <div class="card-body p-5">
                            <h4><label>
                                Your response has been recorded.
 </label></h4> 
                             
                        </div>
                    </div>
                </div>

            </div>
             
             
              
        </div>
        <br />
        <br />

    </form>
       <script src="Content/scratchcard.js"></script>
</body>
</html>
