<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="CustomerLedger.aspx.cs" Inherits="BusinessManagementSystem.CustomerLedger" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Customer Ledger</h4>

        <div class="row mb-2">
            <div class="col-md-4">
                <asp:Label Text="Customer:" runat="server" />
                <asp:DropDownList ID="customerDDL" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true" runat="server" OnSelectedIndexChanged="customerDDL_SelectedIndexChanged">
                    <asp:ListItem Text="Select Customer" Value="0" />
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
                <asp:Label Text="Max Credit:" runat="server" />
                <asp:TextBox ID="maxcreditTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:Label Text="Previous Balance:" runat="server" />
                <asp:TextBox ID="balanceTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
        </div>

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Customer Ledger</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" CssClass="table" runat="server">
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->

    </div>

</asp:Content>
