<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewCustomers.aspx.cs" Inherits="BusinessManagementSystem.ViewCustomers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">View Customers</h4>

        <!-- Button trigger modal -->
        <div class="row">
            <div class="col-md-7 my-1">
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Customer Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>

            <div class="col-md-2 d-grid my-1">
                <asp:Button ID="btnRefresh" Text="Refresh" CssClass="btn btn-success" runat="server" />
            </div>
            <div class="col-md-3 d-grid my-1">
                <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#staticBackdrop">
                    Add New Customer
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
                        <h1 class="modal-title fs-5" id="staticBackdropLabel">Add New Customer</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeModal('staticBackdrop')"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Name</label>
                                <asp:TextBox ID="nameTxt" CssClass="form-control" MaxLength="30" placeholder="Name" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Phone</label>
                                <asp:TextBox ID="phoneTxt" CssClass="form-control" MaxLength="15" placeholder="Phone" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Address</label>
                                <asp:TextBox ID="addressTxt" CssClass="form-control" placeholder="Address" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Opening Balance</label>
                                <asp:TextBox ID="balanceTxt" CssClass="form-control" TextMode="Number" placeholder="Opening Balance" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Max Credit</label>
                                <asp:TextBox ID="creditTxt" CssClass="form-control" TextMode="Number" placeholder="Max Credit" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('staticBackdrop')">Close</button>
                        <asp:Button ID="btnSave" CssClass="btn btn-primary" Text="Save Customer" runat="server" OnClick="btnSave_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Save Modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Customers</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" AutoGenerateColumns="false" CssClass="table" OnSelectedIndexChanged="GridView1_SelectedIndexChanged" OnRowCommand="GridView1_RowCommand" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                        <asp:BoundField DataField="Address" HeaderText="Address" />
                        <asp:BoundField DataField="Opening Balance" HeaderText="Opening Balance" />
                        <asp:BoundField DataField="Max Credit" HeaderText="Max Credit" />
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
                        <h1 class="modal-title fs-5" id="updateModalLabel">Edit Customer Details</h1>
                        <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close" onclick="closeModal('updateModal')"></button>
                    </div>
                    <div class="modal-body">
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Name</label>
                                <asp:TextBox ID="nameTxtEdit" CssClass="form-control" MaxLength="30" placeholder="Name" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Phone</label>
                                <asp:TextBox ID="phoneTxtEdit" CssClass="form-control" MaxLength="15" placeholder="Phone" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Address</label>
                                <asp:TextBox ID="addressTxtEdit" CssClass="form-control" placeholder="Address" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Opening Balance</label>
                                <asp:TextBox ID="balanceTxtEdit" CssClass="form-control" TextMode="Number" placeholder="Opening Balance" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Max Credit</label>
                                <asp:TextBox ID="creditTxtEdit" CssClass="form-control" TextMode="Number" placeholder="Max Credit" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('updateModal')">Close</button>
                        <asp:Button ID="btnUpdate" CssClass="btn btn-primary" Text="Update Customer" runat="server" OnClick="btnUpdate_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Update Modal -->

    </div>

     <!-- Custom JS -->
 <script src="TemplateFiles/js/myJavaScript.js"></script>

</asp:Content>
