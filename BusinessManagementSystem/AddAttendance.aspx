<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="AddAttendance.aspx.cs" Inherits="BusinessManagementSystem.AddAttendance" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">Add New Attendance</h4>

        <!-- Button trigger modal -->
        <div class="row mb-2">
            <div class="col-md-4 my-1">
                <label>Attendance ID</label>
                <asp:TextBox ID="idTxt" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-4 my-1">
                <label>Select Date</label>
                <asp:TextBox ID="dateTxt" TextMode="Date" CssClass="form-control" runat="server"></asp:TextBox>
            </div>
            <div class="col-md-4 d-grid my-1">
                <label></label>
                <asp:Button ID="btnSave" CssClass="btn btn-primary" runat="server" Text="Save Attendance" OnClick="btnSave_Click" />
            </div>
        </div>
        <!-- Button trigger modal -->

        <!-- Basic Bootstrap Table -->
        <div class="card">
            <h5 class="card-header">Add Attendance</h5>
            <div class="table-responsive text-nowrap">
                <asp:GridView ID="GridView1" AutoGenerateColumns="false" CssClass="table" runat="server">
                    <Columns>
                        <asp:BoundField DataField="ID" HeaderText="ID" />
                        <asp:BoundField DataField="Name" HeaderText="Name" />
                        <asp:BoundField DataField="CNIC" HeaderText="CNIC" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                        <asp:BoundField DataField="Address" HeaderText="Address" />
                        <asp:TemplateField HeaderText="Present">
                            <ItemTemplate>
                                <asp:CheckBox ID="CheckBox1" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
        <!--/ Basic Bootstrap Table -->
    </div>

</asp:Content>
