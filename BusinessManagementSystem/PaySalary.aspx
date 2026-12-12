<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="PaySalary.aspx.cs" Inherits="BusinessManagementSystem.PaySalary" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Pay Salary To Employees</h4>

        <!-- Button trigger modal -->
        <div class="row mb-2">
            <div class="col-md-3 my-1">
                <label>Salary ID</label>
                <asp:TextBox ID="idTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-3 my-1">
                <label>Select Month</label>
                <asp:TextBox ID="monthTxt" TextMode="Month" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-3 my-1">
                <label>Select Date</label>
                <asp:TextBox ID="dateTxt" TextMode="Date" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-3 d-grid my-1">
                <label></label>
                <asp:Button ID="btnSave" CssClass="btn btn-primary" runat="server" Text="Save Salary" OnClick="btnSave_Click" />
            </div>
        </div>
        <!-- Button trigger modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Pay Salary</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" AutoGenerateColumns="false" CssClass="table" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="Basic Pay" HeaderText="Basic Pay" />
                        <asp:TemplateField HeaderText="Allowance">
                            <ItemTemplate>
                                <asp:TextBox ID="allowanceTxt" AutoPostBack="true" runat="server" Text="0" OnTextChanged="allowanceTxt_TextChanged"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Account Balance">
                            <ItemTemplate>
                                <asp:TextBox ID="accountBalanceTxt" AutoPostBack="true" runat="server" Text="0" OnTextChanged="accountBalanceTxt_TextChanged"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Advance">
                            <ItemTemplate>
                                <asp:TextBox ID="advanceTxt" AutoPostBack="true" runat="server" Text="0" OnTextChanged="advanceTxt_TextChanged"></asp:TextBox>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Total Paid">
                            <ItemTemplate>
                                <asp:Label ID="lblTotalPaid" runat="server"></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Pay">
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->

        <div class="row">
            <div class="col-md-3 my-1">
                <label>Total Paid</label>
                <asp:TextBox ID="totalTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
        </div>

    </div>

</asp:Content>
