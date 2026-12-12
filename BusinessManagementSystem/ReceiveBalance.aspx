<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ReceiveBalance.aspx.cs" Inherits="BusinessManagementSystem.ReceiveBalance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Receive Balance From Customer</h4>

        <div class="row">
            <div class="col-4">

                <asp:HiddenField ID="IDHidden" runat="server" />

                <div class="row">
                    <div class="col-12 mb-2">
                        <asp:Label Text="Customer:" runat="server" />
                        <asp:DropDownList ID="customerDDL" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true" runat="server" OnSelectedIndexChanged="customerDDL_SelectedIndexChanged">
                            <asp:ListItem Text="Select Customer" Value="0" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-12 mb-2">
                        <asp:Label Text="Phone:" runat="server" />
                        <asp:TextBox ID="phoneTxt" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-12 mb-2">
                        <asp:Label Text="Previous Balance:" runat="server" />
                        <asp:TextBox ID="balanceTxt" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-12 mb-2">
                        <asp:Label Text="Date and Time:" runat="server" />
                        <asp:TextBox ID="dateTxt" TextMode="Date" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-12 mb-2">
                        <asp:Label Text="Receiving Amount:" runat="server" />
                        <asp:TextBox ID="amountTxt" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-12 mb-2">
                        <asp:Label Text="Payment Method:" runat="server" />
                        <asp:DropDownList ID="methodDDL" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true" runat="server">
                            <asp:ListItem Text="Cash" />
                            <asp:ListItem Text="Card" />
                            <asp:ListItem Text="Cheque" />
                            <asp:ListItem Text="Mobile Wallet" />
                        </asp:DropDownList>
                    </div>
                    <div class="col-12 mb-2">
                        <asp:Label Text="Description:" runat="server" />
                        <asp:TextBox ID="descriptionTxt" CssClass="form-control" runat="server"></asp:TextBox>
                    </div>
                    <div class="col-6 d-grid mb-2">
                        <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSave_Click"><i class="fas fa-download">&nbsp;</i>Receive</asp:LinkButton>
                    </div>
                    <div class="col-6 d-grid mb-2">
                        <asp:LinkButton ID="btnReset" CssClass="btn btn-danger btn-block" runat="server"><i class="fas fa-solid fa-rotate">&nbsp;</i>Reset</asp:LinkButton>
                    </div>
                    <div class="col-12 d-grid mb-2">
                        <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-block" runat="server"><i class="fas fa-print">&nbsp;</i>Print Receipt</asp:LinkButton>
                    </div>
                </div>
            </div>

            <div class="col-8">
                <div class="row">
                    <div class="col-md-12 my-1">
                        <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Customer Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
                    </div>
                </div>
                <!-- Basic Bootstrap Table -->
                <div class="card">
                    <h5 class="card-header">Received Balances</h5>
                    <div class="table-responsive text-nowrap">
                        <asp:GridView ID="GridView1" CssClass="table" runat="server">
                            <Columns>
                                <asp:TemplateField HeaderText="Print">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="btnPrint" runat="server" CommandName="cmdPrint" CommandArgument='<%# Eval("ID") %>'><i class="bx bx-printer me-1"></i></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                    </div>
                </div>
                <!--/ Basic Bootstrap Table -->
            </div>
        </div>

    </div>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>

</asp:Content>
