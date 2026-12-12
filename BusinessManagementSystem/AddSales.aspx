<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="AddSales.aspx.cs" Inherits="BusinessManagementSystem.AddSales" %>

<%@ Register Assembly="CrystalDecisions.Web, Version=13.0.4000.0, Culture=neutral, PublicKeyToken=692fbea5521e1304" Namespace="CrystalDecisions.Web" TagPrefix="CR" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript" src="/crystalreportviewers13/js/crviewer/crv.js">
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">
        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Add New Sale Invoice</h4>

        <div class="p-3 mb-3">
            <p class="lead">Invoice Setting:</p>
            <div class="row">
                <div class="col-3">
                    <div class="form-check">
                        <asp:RadioButton ID="RadioButton1" CssClass="form-check-input" runat="server" />
                        <label class="form-check-label" for="gridRadios1">Search By Barcode</label>
                    </div>
                </div>
                <div class="col-3">
                    <div class="form-check">
                        <asp:RadioButton ID="RadioButton2" CssClass="form-check-input" runat="server" />
                        <label class="form-check-label" for="gridRadios1">Search By Product Name </label>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="form-check">
                        <asp:CheckBox ID="CheckBox1" CssClass="form-check-input" runat="server" />
                        <label class="form-check-label" for="gridCheck">Auto Print</label>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="form-check">
                        <asp:CheckBox ID="CheckBox2" CssClass="form-check-input" runat="server" />
                        <label class="form-check-label" for="gridCheck">Thermal Print</label>
                    </div>
                </div>
            </div>
        </div>
        <hr />
        <div class="invoice p-3 mb-3">
            <p class="lead">Invoice Details:</p>
            <div class="row">
                <div class="col-md-3">
                    <asp:Label Text="Invoice ID:" runat="server" />
                    <asp:TextBox ID="invoiceIDTxt" CssClass="form-control" runat="server"></asp:TextBox>
                </div>
                <div class="col-md-3">
                    <asp:Label Text="Invoice Date:" runat="server" />
                    <asp:TextBox ID="dateTxt" CssClass="form-control" TextMode="Date" runat="server" />
                </div>
                <div class="col-md-3">
                    <asp:Label Text="Header" runat="server" />
                    <asp:DropDownList ID="headerDDL" CssClass="form-control" runat="server"></asp:DropDownList>
                </div>
                <div class="col-md-3">
                    <asp:Label Text="Sales Man" runat="server" />
                    <asp:DropDownList ID="saleManDDL" CssClass="form-control" runat="server"></asp:DropDownList>
                </div>
            </div>

            <hr />

            <asp:ScriptManager ID="ScriptManager1" runat="server" />

            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                <ContentTemplate>
                    <p class="lead">Customers Details:</p>
                    <div class="row">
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

                    <hr />

                    <p class="lead">Products Details:</p>
                    <div class="row">
                        <div class="col-md-3">
                            <asp:Label Text="Product:" runat="server" />
                            <asp:DropDownList ID="productDDL" CssClass="form-control" AppendDataBoundItems="true" AutoPostBack="true" runat="server" OnSelectedIndexChanged="productDDL_SelectedIndexChanged">
                                <asp:ListItem Text="Select Product" Value="0" />
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-2">
                            <asp:Label Text="Bar Code:" runat="server" />
                            <asp:TextBox ID="barcodeTxt" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label Text="Category:" runat="server" />
                            <asp:TextBox ID="categoryTxt" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <asp:Label Text="Purchase Rate:" runat="server" />
                            <asp:TextBox ID="prateTxt" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-2 d-grid">
                            <asp:Button ID="btnAddToCart" CssClass="btn btn-dark btn-block" Text="Add To Cart" runat="server" OnClick="btnAddToCart_Click" />
                        </div>
                    </div>
                    <div class="row mt-2">
                        <div class="col-md-3">
                            <asp:Label Text="Sale Rate:" runat="server" />
                            <asp:TextBox ID="srateTxt" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-2">
                            <asp:Label Text="Available Stock:" runat="server" />
                            <asp:TextBox ID="stockTxt" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <asp:Label Text="Quantity:" runat="server" />
                            <asp:TextBox ID="quantityTxt" CssClass="form-control" runat="server" />
                        </div>
                        <div class="col-md-2">
                            <asp:Label Text="Discount:" runat="server" />
                            <asp:TextBox ID="productDiscountTxt" CssClass="form-control" runat="server" />
                        </div>
                        <div class="col-md-2 d-grid">
                            <asp:Button ID="btnRemoveCart" CssClass="btn btn-dark btn-block" Text="Remove From Cart" runat="server" />
                        </div>
                    </div>
                    <hr />
                    <!-- Basic Bootstrap Table -->
                    <div class="card">
                        <h5 class="card-header">Items Cart</h5>
                        <div class="table-responsive text-nowrap">
                            <asp:GridView ID="GridView1" AutoGenerateColumns="false" CssClass="table" runat="server" OnSelectedIndexChanged="GridView1_SelectedIndexChanged">
                                <Columns>
                                    <asp:BoundField DataField="ID" HeaderText="ID" />
                                    <asp:BoundField DataField="Name" HeaderText="Name" />
                                    <asp:BoundField DataField="Purchase Rate" HeaderText="Purchase Rate" />
                                    <asp:BoundField DataField="Sale Rate" HeaderText="Sale Rate" />
                                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                                    <asp:BoundField DataField="Discount" HeaderText="Discount" />
                                    <asp:BoundField DataField="Amount" HeaderText="Amount" />
                                    <asp:CommandField ShowSelectButton="true" ControlStyle-CssClass="text-primary text-center" HeaderText="Delete" SelectText="<i class='bx bx-trash me-1'></i>"></asp:CommandField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                    <!--/ Basic Bootstrap Table -->

                    <hr />
                    <div class="row">
                        <div class="col-md-3">
                            <label>Sub Total:</label>
                            <asp:TextBox ID="subtotalTxt" TextMode="Number" CssClass="form-control" Text="0" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label>Discount %</label>
                            <asp:TextBox ID="discountPercentTxt" AutoPostBack="true" TextMode="Number" CssClass="form-control" Text="0" runat="server" OnTextChanged="discountPercentTxt_TextChanged"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label>Discount (Rs):</label>
                            <asp:TextBox ID="discountRSTxt" TextMode="Number" CssClass="form-control" Text="0" runat="server" />
                        </div>
                        <div class="col-md-3">
                            <label>GST %</label>
                            <asp:TextBox ID="gstTxt" TextMode="Number" CssClass="form-control" Text="0" runat="server"></asp:TextBox>
                        </div>
                    </div>
                    <div class="row mt-2">
                        <div class="col-md-3">
                            <label>Net Total:</label>
                            <asp:TextBox ID="netTotalTxt" TextMode="Number" CssClass="form-control" Text="0" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label>Description</label>
                            <asp:TextBox ID="descriptionTxt" CssClass="form-control" runat="server"></asp:TextBox>
                        </div>
                        <div class="col-md-3">
                            <label>Cash:</label>
                            <asp:TextBox ID="cashTxt" TextMode="Number" CssClass="form-control" AutoPostBack="true" Text="0" runat="server" />
                        </div>
                        <div class="col-md-3">
                            <label>Remaining</label>
                            <asp:TextBox ID="remainingTxt" TextMode="Number" CssClass="form-control" Text="0" runat="server"></asp:TextBox>
                        </div>
                    </div>
                </ContentTemplate>
            </asp:UpdatePanel>

            <div class="row mt-3">
                <div class="col-md-3 d-grid">
                    <asp:LinkButton ID="btnSave" CssClass="btn btn-success btn-block" runat="server" OnClick="btnSave_Click"><i class="fas fa-download">&nbsp;</i>Save Invoice</asp:LinkButton>
                </div>
                <div class="col-md-3 d-grid">
                    <asp:LinkButton ID="btnReset" CssClass="btn btn-danger btn-block" runat="server"><i class="fas fa-solid fa-rotate"></i>Reset Data</asp:LinkButton>
                </div>
                <div class="col-md-3 d-grid">
                    <asp:LinkButton ID="btnPrint" CssClass="btn btn-primary btn-block" runat="server" OnClick="btnPrint_Click"> <i class="fas fa-print">&nbsp;</i>Print Preview</asp:LinkButton>
                </div>
                <div class="col-md-3 d-grid">
                    <asp:LinkButton ID="directPrint" CssClass="btn btn-warning btn-block" runat="server"> <i class="fas fa-print">&nbsp;</i>Direct Print</asp:LinkButton>
                </div>
            </div>
        </div>
    </div>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>

</asp:Content>
