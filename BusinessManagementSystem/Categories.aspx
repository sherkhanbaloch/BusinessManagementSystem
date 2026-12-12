<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Categories.aspx.cs" Inherits="BusinessManagementSystem.Categories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">
        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Product Categories</h4>

        <!-- Button trigger modal -->
        <div class="row">
            <div class="col-md-7 my-1">
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Category Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>

            <div class="col-md-2 d-grid my-1">
                <asp:Button ID="btnRefresh" Text="Refresh" CssClass="btn btn-success" runat="server" />
            </div>
            <div class="col-md-3 d-grid my-1">
                <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#staticBackdrop">
                    Add New Category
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
                        <h1 class="modal-title fs-5" id="staticBackdropLabel">Add New Category</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeModal('staticBackdrop')"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Name</label>
                                <asp:TextBox ID="nameTxt" CssClass="form-control" MaxLength="30" placeholder="Name" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('staticBackdrop')">Close</button>
                        <asp:Button ID="btnSave" CssClass="btn btn-primary" Text="Save Category" runat="server" OnClick="btnSave_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Save Modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Categories</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" AutoGenerateColumns="false" CssClass="table" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowCommand="GridView1_RowCommand" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Category Name" HeaderText="Category Name" />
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
                        <h1 class="modal-title fs-5" id="updateModalLabel">Edit Category Details</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeModal('updateModal')"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Name</label>
                                <asp:TextBox ID="nameTxtEdit" CssClass="form-control" MaxLength="30" placeholder="Name" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('updateModal')">Close</button>
                        <asp:Button ID="btnUpdate" CssClass="btn btn-primary" Text="Update Category" runat="server" OnClick="btnUpdate_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Update Modal -->

    </div>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>

</asp:Content>
