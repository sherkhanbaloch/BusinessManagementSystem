<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="AllReports.aspx.cs" Inherits="BusinessManagementSystem.AllReports" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">View All Reports</h4>

        <div class="row mb-2">
            <div class="col-md-3 my-1">
                <asp:TreeView ID="TreeView1" ForeColor="Black" ShowLines="true" runat="server">
                    <Nodes>
                        <asp:TreeNode Text="Accounting">
                            <asp:TreeNode Text="Balance Sheet"></asp:TreeNode>
                            <asp:TreeNode Text="Cashbook"></asp:TreeNode>
                            <asp:TreeNode Text="Trial Balance"></asp:TreeNode>
                        </asp:TreeNode>
                        <asp:TreeNode Text="Customers">
                            <asp:TreeNode Text="Registered Customers"></asp:TreeNode>
                            <asp:TreeNode Text="Customer Ledger"></asp:TreeNode>
                        </asp:TreeNode>
                        <asp:TreeNode Text="Invoices">
                            <asp:TreeNode Text="Date Wise Total Sale"></asp:TreeNode>
                        </asp:TreeNode>
                        <asp:TreeNode Text="Products">
                            <asp:TreeNode Text="Bar Code Stickers"></asp:TreeNode>
                            <asp:TreeNode Text="Current Stock"></asp:TreeNode>
                            <asp:TreeNode Text="Products Details"></asp:TreeNode>
                        </asp:TreeNode>
                        <asp:TreeNode Text="Suppliers">
                            <asp:TreeNode Text="Total Purchased (List)"></asp:TreeNode>
                            <asp:TreeNode Text="Total Purchased (Charts)"></asp:TreeNode>
                        </asp:TreeNode>
                    </Nodes>
                </asp:TreeView>
            </div>
            <div class="col-md-9 my-1 border bg-light">
                
            </div>
        </div>

    </div>

</asp:Content>
