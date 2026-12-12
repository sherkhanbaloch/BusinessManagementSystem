<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="SuppliersBalances.aspx.cs" Inherits="BusinessManagementSystem.SuppliersBalances" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Remaining Balance of Suppliers</h4>

        <!-- Button trigger modal -->
        <div class="row mb-2">
            <div class="col-md-4 my-1">
                <label>Suppliers Name</label>
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Suppliers Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2 d-grid my-1">
                <label></label>
                <asp:Button ID="btnOpen" CssClass="btn btn-primary" runat="server" Text="Pay Balance" />
            </div>
        </div>
        <!-- Button trigger modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">View Remaining Balances</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" CssClass="table" runat="server">
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->

        <div class="row mt-2">
            <div class="col-md-12 my-1">
                <label>Total Amount</label>
                <asp:TextBox ID="totalAmountTxt" CssClass="form-control text-end" placeholder="Total Amount" runat="server"></asp:TextBox>
            </div>
        </div>

    </div>


</asp:Content>
