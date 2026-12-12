<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="EmailService.aspx.cs" Inherits="BusinessManagementSystem.EmailService" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Email Service</h4>

        <!-- Button trigger modal -->
        <div class="row">
            <div class="col-md-7 my-1">
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Email" AutoPostBack="true" runat="server"></asp:TextBox>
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
                <asp:Label Text="Account Type" runat="server" />
                <asp:DropDownList ID="accountDDL" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true" runat="server" OnSelectedIndexChanged="accountDDL_SelectedIndexChanged">
                    <asp:ListItem Text="Select Account" />
                    <asp:ListItem Text="Customers" />
                    <asp:ListItem Text="Supplier" />
                    <asp:ListItem Text="Employee" />
                    <asp:ListItem Text="User" />
                    <asp:ListItem Text="Other" />
                </asp:DropDownList>
            </div>
            <div class="col-md-4">
                <asp:Label Text="Email Address" runat="server" />
                <asp:TextBox ID="emailTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-4">
                <asp:Label Text="Subject" runat="server" />
                <asp:TextBox ID="subjectTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-2">
            <div class="col-md-12">
                <asp:Label Text="Message:" runat="server" />
                <asp:TextBox ID="messageTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
        </div>

        <div class="row mb-2">
            <div class="col-md-6">
                <asp:Label Text="Attachment (File)" runat="server" />
                <asp:TextBox ID="attachmentTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-6">
                <asp:Label Text="Browse" runat="server" />
                <asp:FileUpload ID="FileUpload1" CssClass="form-control" runat="server" />
            </div>
        </div>

        <div class="row mb-2">
            <div class="col-md-6 d-grid">
                <asp:LinkButton ID="btnSend" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSend_Click"><i class="fas fa-download">&nbsp;</i>Send Email</asp:LinkButton>
            </div>
            <div class="col-md-6 d-grid">
                <asp:LinkButton ID="btnReset" CssClass="btn btn-danger btn-block" runat="server" OnClick="btnReset_Click"><i class="fas fa-solid fa-rotate">&nbsp;</i>Reset</asp:LinkButton>
            </div>
        </div>

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Emails</h5>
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
