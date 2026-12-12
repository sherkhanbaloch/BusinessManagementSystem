<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="TrialBalance.aspx.cs" Inherits="BusinessManagementSystem.TrialBalance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Trial Balance</h4>

        <!-- Button trigger modal -->
        <div class="row mb-2">
            <div class="col-md-3 my-1">
                <label>Account Name</label>
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Account Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>
        </div>
        <!-- Button trigger modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Trial Balance</h5>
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
