<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="PaidBalances.aspx.cs" Inherits="BusinessManagementSystem.PaidBalances" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Pay Balance To Suppliers</h4>

        <!-- Button trigger modal -->
        <div class="row">
            <div class="col-md-7 my-1">
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Supplier Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>

            <div class="col-md-2 d-grid my-1">
                <asp:Button ID="btnRefresh" Text="Refresh" CssClass="btn btn-success" runat="server" />
            </div>
        </div>
        <!-- Button trigger modal -->

        <br />
        <br />

        <div class="row mb-2">
            <div class="col-md-4">
                <asp:Label Text="Supplier:" runat="server" />
                <asp:DropDownList ID="suppliersDDL" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true" runat="server" OnSelectedIndexChanged="suppliersDDL_SelectedIndexChanged">
                    <asp:ListItem Text="Select Supplier" Value="0" />
                </asp:DropDownList>
            </div>
            <div class="col-md-2">
                <asp:Label Text="Phone:" runat="server" />
                <asp:TextBox ID="phoneTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:Label Text="Address:" runat="server" />
                <asp:TextBox ID="addressTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:Label Text="Previous Balance:" runat="server" />
                <asp:TextBox ID="balanceTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
        </div>
        <div class="row mb-2">
            <div class="col-md-2">
                <asp:Label Text="Date and Time:" runat="server" />
                <asp:TextBox ID="dateTxt" TextMode="Date" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:Label Text="Paying Amount:" runat="server" />
                <asp:TextBox ID="amountTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:Label Text="Payment Method:" runat="server" />
                <asp:DropDownList ID="methodDDL" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true" runat="server">
                    <asp:ListItem Text="Cash" />
                    <asp:ListItem Text="Card" />
                    <asp:ListItem Text="Cheque" />
                    <asp:ListItem Text="Mobile Wallet" />
                </asp:DropDownList>
            </div>
            <div class="col-md-4">
                <asp:Label Text="Description:" runat="server" />
                <asp:TextBox ID="descriptionTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-2">

            <div class="col-md-4 d-grid">
                <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSave_Click"><i class="fas fa-download">&nbsp;</i>Receive Balance</asp:LinkButton>
            </div>
            <div class="col-md-4 d-grid">
                <asp:LinkButton ID="btnReset" CssClass="btn btn-danger btn-block" runat="server"><i class="fas fa-solid fa-rotate">&nbsp;</i>Reset</asp:LinkButton>
            </div>
            <div class="col-md-4 d-grid">
                <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-block" runat="server"><i class="fas fa-print">&nbsp;</i>Print Receipt</asp:LinkButton>
            </div>
        </div>

        <asp:HiddenField ID="IDHidden" runat="server" />

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Paid Balances</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" CssClass="table" runat="server">
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->

    </div>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>


</asp:Content>
