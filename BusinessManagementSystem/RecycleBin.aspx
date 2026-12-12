<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="RecycleBin.aspx.cs" Inherits="BusinessManagementSystem.RecycleBin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Products Available Stock</h4>

        <!-- Button trigger modal -->
        <div class="row mb-2">
            <div class="col-md-4 my-1">
                <label>Search Name</label>
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Account Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-2 d-grid my-1">
                <label>Filter</label>
                <asp:DropDownList ID="filterDDL" CssClass="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="filterDDL_SelectedIndexChanged">
                    <asp:ListItem>Customer</asp:ListItem>
                    <asp:ListItem>Product</asp:ListItem>
                    <asp:ListItem>Supplier</asp:ListItem>
                    <asp:ListItem>User</asp:ListItem>
                    <asp:ListItem>Employee</asp:ListItem>
                    <asp:ListItem>Company</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        <!-- Button trigger modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Recycle Bin</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" AutoGenerateColumns="false" CssClass="table" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowCommand="GridView1_RowCommand" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="Type" HeaderText="Type" />
                        <asp:CommandField ShowSelectButton="true" ControlStyle-CssClass="text-primary text-center" HeaderText="Restore" SelectText="<i class='bx bx-refresh me-1'></i>"></asp:CommandField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->
    </div>


</asp:Content>
