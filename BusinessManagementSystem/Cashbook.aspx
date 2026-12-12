<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Cashbook.aspx.cs" Inherits="BusinessManagementSystem.Cashbook" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Cashbook</h4>

        <!-- Button trigger modal -->
        <div class="row mb-2">
            <div class="col-md-2 my-1">
                <label>Account Name</label>
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Account Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2 d-grid my-1">
                <label>Cashbook Type</label>
                <asp:DropDownList ID="typeDDL" CssClass="form-control" AutoPostBack="true" runat="server" OnSelectedIndexChanged="typeDDL_SelectedIndexChanged">
                    <asp:ListItem>Fully Detailed</asp:ListItem>
                    <asp:ListItem>With Account Name</asp:ListItem>
                    <asp:ListItem>With Cash Account</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2 d-grid my-1">
                <label>Filter</label>
                <asp:DropDownList ID="filterDDL" CssClass="form-control" runat="server">
                    <asp:ListItem>All</asp:ListItem>
                    <asp:ListItem>Today</asp:ListItem>
                    <asp:ListItem>Yesterday</asp:ListItem>
                    <asp:ListItem>This Week</asp:ListItem>
                    <asp:ListItem>This Month</asp:ListItem>
                    <asp:ListItem>This Year</asp:ListItem>
                    <asp:ListItem>Date Wise</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2 d-grid my-1">
                <label>From</label>
                <asp:TextBox ID="fromDateTxt" TextMode="Date" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2 d-grid my-1">
                <label>To</label>
                <asp:TextBox ID="toDateTxt" TextMode="Date" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2 d-grid my-1">
                <label></label>
                <asp:Button ID="btnSearch" CssClass="btn btn-primary" runat="server" Text="Apply Filter" OnClick="btnSearch_Click" />
            </div>
        </div>
        <!-- Button trigger modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Cashbook</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" CssClass="table" runat="server">
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->

        <div class="row mt-2">
            <div class="col-md-6 my-1">
                <label>Debit</label>
                <asp:TextBox ID="debitTxt" CssClass="form-control text-end" placeholder="Debit" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-6 my-1">
                <label>Credit</label>
                <asp:TextBox ID="creditTxt" CssClass="form-control text-end" placeholder="Credit" runat="server"></asp:TextBox>
            </div>
        </div>

    </div>

</asp:Content>
