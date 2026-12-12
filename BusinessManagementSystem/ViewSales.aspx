<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewSales.aspx.cs" Inherits="BusinessManagementSystem.ViewSales" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">View Sales</h4>

        <!-- Button trigger modal -->
        <div class="row mb-2">
            <div class="col-md-4 my-1">
                <label>Customer Name</label>
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Customer Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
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
            <h5 class="card-header">View Sales</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" AutoGenerateColumns="false" CssClass="table" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowCommand="GridView1_RowCommand" runat="server">
                    <Columns>
                        <asp:BoundField DataField="Bill ID" HeaderText="Bill ID" />
                        <asp:BoundField DataField="Customer Name" HeaderText="Customer Name" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                        <asp:BoundField DataField="Address" HeaderText="Address" />
                        <asp:BoundField DataField="Bill Date" HeaderText="Bill Date" />
                        <asp:BoundField DataField="Net Amount" HeaderText="Net Amount" />
                        <asp:BoundField DataField="Cash Received" HeaderText="Cash Received" />
                        <asp:CommandField ShowSelectButton="true" ControlStyle-CssClass="text-primary text-center" HeaderText="Edit" SelectText="<i class='bx bx-edit-alt me-1'></i>"></asp:CommandField>
                    </Columns>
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
