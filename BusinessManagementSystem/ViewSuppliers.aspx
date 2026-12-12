<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewSuppliers.aspx.cs" Inherits="BusinessManagementSystem.ViewSuppliers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">View Suppliers</h4>

        <!-- Button trigger modal -->
        <div class="row">
            <div class="col-md-7 my-1">
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search Supplier Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>

            <div class="col-md-2 d-grid my-1">
                <asp:Button ID="btnRefresh" Text="Refresh" CssClass="btn btn-success" runat="server" />
            </div>
            <div class="col-md-3 d-grid my-1">
                <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#staticBackdrop">
                    Add New Supplier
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
                        <h1 class="modal-title fs-5" id="staticBackdropLabel">Add New Supplier</h1>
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
                                <label class="form-label">Company</label>
                                <asp:DropDownList ID="companyDDL" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                    <asp:ListItem Value="0">Select Company</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Phone</label>
                                <asp:TextBox ID="phoneTxt" CssClass="form-control" MaxLength="15" placeholder="Phone" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <label class="form-label">Address</label>
                                <asp:TextBox ID="addressTxt" CssClass="form-control" placeholder="Address" runat="server"></asp:TextBox>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Opening Balance</label>
                                <asp:TextBox ID="balanceTxt" CssClass="form-control" TextMode="Number" placeholder="Opening Balance" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('staticBackdrop')">Close</button>
                        <asp:Button ID="btnSave" CssClass="btn btn-primary" Text="Save Supplier" runat="server" OnClick="btnSave_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Save Modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Suppliers</h5>
            <div class="table-responsive text-nowrap">
                <asp:Repeater ID="Repeater1" runat="server" OnItemCommand="Repeater1_ItemCommand">
                    <HeaderTemplate>
                        <table id="example1" class="table">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Name</th>
                                    <th>Company</th>
                                    <th>Phone</th>
                                    <th>Address</th>
                                    <th>Opening Balance</th>
                                    <th>Edit</th>
                                    <th>Delete</th>
                                </tr>
                            </thead>
                            <tbody>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <asp:Label ID="LabelID" Text='<%# Eval("ID") %>' runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="LabelName" Text='<%# Eval("Name") %>' runat="server" />
                            </td>
                            <asp:HiddenField ID="hidCompanyID" Value='<%# Eval("Company ID") %>' runat="server" />
                            <td>
                                <asp:Label ID="LabelCompany" Text='<%# Eval("Company") %>' runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="LabelPhone" Text='<%# Eval("Phone") %>' runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="LabelAddress" Text='<%# Eval("Address") %>' runat="server" />
                            </td>
                            <td>
                                <asp:Label ID="LabelOpeningBalance" Text='<%# Eval("Opening Balance") %>' runat="server" />
                            </td>
                            <td>
                                <asp:LinkButton ID="editLink" Text="Edit" CssClass="text-primary" CommandName="cmdEdit" CommandArgument='<%# Eval("ID") %>' runat="server"> <i class='bx bx-edit-alt me-1'></i> </asp:LinkButton>
                            </td>
                            <td>
                                <asp:LinkButton ID="deleteLink" Text="Delete" CssClass="text-danger" CommandName="cmdDelete" CommandArgument='<%# Eval("ID") %>' runat="server" OnClientClick="return confirmDeleteRecord(this);"> <i class="bx bx-trash me-1"> </i> </asp:LinkButton>
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        </tbody>    
                 </table>
                    </FooterTemplate>
                </asp:Repeater>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->


        <!-- Update Modal -->
        <div class="modal fade" id="updateModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="updateModalLabel">Edit Supplier Details</h1>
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
                                <label class="form-label">Company</label>
                                <asp:DropDownList ID="companyDDLEdit" CssClass="form-control" AppendDataBoundItems="true" runat="server">
                                    <asp:ListItem Value="0">Select Company</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('updateModal')">Close</button>
                        <asp:Button ID="btnUpdate" CssClass="btn btn-primary" Text="Update Supplier" runat="server" OnClick="btnUpdate_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Update Modal -->

    </div>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>

</asp:Content>
