<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewProducts.aspx.cs" Inherits="BusinessManagementSystem.ViewProducts" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">View Products</h4>

        <!-- Button trigger modal -->
        <div class="row">
            <div class="col-md-7 my-1">
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Product Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>

            <div class="col-md-2 d-grid my-1">
                <asp:Button ID="btnRefresh" Text="Refresh" CssClass="btn btn-success" runat="server" />
            </div>
            <div class="col-md-3 d-grid my-1">
                <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#staticBackdrop">
                    Add New Product
                </button>
            </div>
        </div>
        <!-- Button trigger modal -->

        <br />
        <br />

        <asp:HiddenField ID="IDHidden" runat="server" />

        <!-- Save Modal -->
        <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="staticBackdropLabel">Add New Product</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeModal('staticBackdrop')"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Name</label>
                                <asp:TextBox ID="nameTxt" CssClass="form-control" MaxLength="50" placeholder="Name" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Bar Code</label>
                                <asp:TextBox ID="barcodeTxt" CssClass="form-control" MaxLength="15" placeholder="Bar Code" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Category</label>
                                <asp:DropDownList ID="categoryDDL" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                    <asp:ListItem Value="0">Select Category</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Purchase Rate</label>
                                <asp:TextBox ID="purchaseTxt" CssClass="form-control" TextMode="Number" placeholder="Purchase Rate" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Sale Rate</label>
                                <asp:TextBox ID="saleTxt" CssClass="form-control" TextMode="Number" placeholder="Sale Rate" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Opening Stock</label>
                                <asp:TextBox ID="stockTxt" CssClass="form-control" TextMode="Number" placeholder="Opening Stock" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('staticBackdrop')">Close</button>
                        <asp:Button ID="btnSave" CssClass="btn btn-primary" Text="Save Product" runat="server" OnClick="btnSave_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Save Modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Products</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" CssClass="table" AutoGenerateColumns="false" DataKeyNames="CategoryID" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowCommand="GridView1_RowCommand" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="Bar Code" HeaderText="Bar Code" />
                        <asp:BoundField DataField="CategoryID" HeaderText="Category ID" Visible="false" />
                        <asp:BoundField DataField="Category" HeaderText="Category" />
                        <asp:BoundField DataField="Purchase Rate" HeaderText="Purchase Rate" />
                        <asp:BoundField DataField="Sale Rate" HeaderText="Sale Rate" />
                        <asp:BoundField DataField="Opening Stock" HeaderText="Opening Stock" />
                        <asp:CommandField ShowSelectButton="true" ControlStyle-CssClass="text-primary text-center" HeaderText="Edit" SelectText="<i class='bx bx-edit-alt me-1'></i>"></asp:CommandField>
                        <asp:TemplateField HeaderText="Delete">
                            <ItemTemplate>
                                <asp:LinkButton ID="btnDelete" runat="server" CommandName="cmdDelete" CommandArgument='<%# Eval("ID") %>' OnClientClick="return confirmDeleteRecord(this);"><i class="bx bx-trash me-1"></i></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->


        <!-- Update Modal -->
        <div class="modal fade" id="updateModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="updateModalLabel">Edit Product Details</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeModal('updateModal')"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Name</label>
                                <asp:TextBox ID="nameTxtEdit" CssClass="form-control" MaxLength="50" placeholder="Name" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Bar Code</label>
                                <asp:TextBox ID="barcodeTxtEdit" CssClass="form-control" MaxLength="15" placeholder="Bar Code" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Category</label>
                                <asp:DropDownList ID="categoryDDLEdit" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                    <asp:ListItem Value="0">Select Category</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Purchase Rate</label>
                                <asp:TextBox ID="purchaseTxtEdit" CssClass="form-control" TextMode="Number" placeholder="Purchase Rate" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Sale Rate</label>
                                <asp:TextBox ID="saleTxtEdit" CssClass="form-control" TextMode="Number" placeholder="Sale Rate" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Opening Stock</label>
                                <asp:TextBox ID="stockTxtEdit" CssClass="form-control" TextMode="Number" placeholder="Opening Stock" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('updateModal')">Close</button>
                        <asp:Button ID="btnUpdate" CssClass="btn btn-primary" Text="Update Product" runat="server" OnClick="btnUpdate_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Update Modal -->

    </div>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>

</asp:Content>

