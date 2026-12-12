<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="BusinessManagementSystem.Dashboard1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container-xxl flex-grow-1 container-p-y">
        <div class="row">
            <div class="col-lg-12 mb-4 order-0">
                <div class="card mb-4">
                    <div class="d-flex align-items-end row">
                        <div class="col-sm-3 text-center text-sm-left">
                            <div class="card-body d-flex align-items-center justify-content-center">
                                <img
                                    src="TemplateFiles/assets/img/point-of-sale.png"
                                    height="140"
                                    alt="View Badge User" />
                            </div>
                        </div>
                        <div class="col-sm-9">
                            <div class="card-body">
                                <h5 class="card-title text-primary">Software Information</h5>
                                <p class="mb-0">Name: <span class="fw-bold">Business Management System</span></p>
                                <p class="mb-0">Developer: <span class="fw-bold">Sher Khan Baloch</span></p>
                                <p class="mb-0">Contact: <span class="fw-bold">03282342800</span></p>
                                <p class="mb-0">Company: <span class="fw-bold">AWB Software & Business Solutions</span></p>
                                <p class="mb-0">Licenced To: <span class="fw-bold">Demo Version</span></p>
                            </div>
                        </div>

                    </div>
                </div>
            </div>

            <div class="col-lg-12 mb-4 order-0">
                <div class="card mb-4">
                    <div class="d-flex align-items-end row">
                        <div class="col-sm-3 text-center text-sm-left">
                            <div class="card-body d-flex align-items-center justify-content-center">
                                <asp:Image ID="Image1" ImageUrl="imageurl" Height="140" AlternateText="View Badge User" runat="server" />
                            </div>
                        </div>
                        <div class="col-sm-9">
                            <div class="card-body">
                                <h5 class="card-title text-primary">User Information</h5>
                                <p class="mb-0">User ID: <span class="fw-bold"><% Response.Write(Session["id"]); %></span></p>
                                <p class="mb-0">User Name: <span class="fw-bold"><% Response.Write(Session["userName"]); %></span></p>
                                <p class="mb-0">Position: <span class="fw-bold"><%Response.Write(Session["role"]); %></span></p>
                                <p class="mb-0">
                                    Logged In: <span class="fw-bold">
                                        <asp:Label ID="lblLoginTime" Text="text" runat="server" /></span>
                                </p>
                                <p class="mb-0">
                                    Last Login: <span class="fw-bold">
                                        <asp:Label ID="lblLastLogin" Text="text" runat="server" /></span>
                                </p>
                            </div>
                        </div>

                    </div>
                </div>
            </div>


            <div class="col-lg-12 col-md-4 order-1">
                <div class="row">
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/customer.png"
                                            alt="chart success"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Customers</span>
                                <h3 class="card-title mb-2 text-success">
                                    <asp:Label ID="lblTotalCustomers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/customer.png"
                                            alt="Credit Card"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Customer Balances</span>
                                <h3 class="card-title text-nowrap mb-1 text-danger">
                                    <asp:Label ID="lblCustomerBalance" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/customer.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Active Customers</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblActiveCustomers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/customer.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Inactive Customers</span>
                                <h3 class="card-title mb-2 text-danger">
                                    <asp:Label ID="lblDeactiveCustomers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/products.png"
                                            alt="chart success"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Products</span>
                                <h3 class="card-title mb-2 text-success">
                                    <asp:Label ID="lblTotalProducts" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/products.png"
                                            alt="Credit Card"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Out of Stock</span>
                                <h3 class="card-title text-nowrap mb-1 text-danger">
                                    <asp:Label ID="lblOutofStock" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/products.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Near Expiry</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblNearExpiry" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/products.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Expired Products</span>
                                <h3 class="card-title mb-2 text-danger">
                                    <asp:Label ID="lblExpired" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/delivery.png"
                                            alt="chart success"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Suppliers</span>
                                <h3 class="card-title mb-2 text-success">
                                    <asp:Label ID="lblTotalSupplier" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/delivery.png"
                                            alt="Credit Card"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Suppliers Balances</span>
                                <h3 class="card-title text-nowrap mb-1 text-danger">
                                    <asp:Label ID="lblSupplierBalance" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/delivery.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Active Suppliers</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblActiveSuppliers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/delivery.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Inactive Suppliers</span>
                                <h3 class="card-title mb-2 text-danger">
                                    <asp:Label ID="lblDeactiveSuppliers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/employee.png"
                                            alt="chart success"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Employees</span>
                                <h3 class="card-title mb-2 text-success">
                                    <asp:Label ID="lblTotalEmployee" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/employee.png"
                                            alt="Credit Card"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Employee Salary</span>
                                <h3 class="card-title text-nowrap mb-1 text-danger">
                                    <asp:Label ID="lblEmployeeSalary" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/employee.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Present Employees</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblPresentEmployee" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/employee.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Absent Employees</span>
                                <h3 class="card-title mb-2 text-danger">
                                    <asp:Label ID="lblAbsentEmployee" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/operator.png"
                                            alt="chart success"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Users</span>
                                <h3 class="card-title mb-2 text-success">
                                    <asp:Label ID="lblUsers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/operator.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Active Users</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblActiveUsers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/operator.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Inactive Users</span>
                                <h3 class="card-title mb-2 text-danger">
                                    <asp:Label ID="lblDeactiveUsers" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/category-icon.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Categories</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblCategories" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/office-building.png"
                                            alt="chart success"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Companies</span>
                                <h3 class="card-title mb-2 text-success">
                                    <asp:Label ID="lblCompanies" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/sale-tag.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Today Sales</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblSaleToday" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/money.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Today Purchased</span>
                                <h3 class="card-title mb-2 text-danger">
                                    <asp:Label ID="lblPurchasedToday" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/payment receiving.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Today Received Balance</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblReceivedToday" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img
                                            src="TemplateFiles/assets/img/icons/unicons/dollar.png"
                                            alt="chart success"
                                            class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Today Paid Balances</span>
                                <h3 class="card-title mb-2 text-success">
                                    <asp:Label ID="lblPaidToday" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/cc-primary.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Today Credit</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblCreditToday" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/wallet.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Today Debit</span>
                                <h3 class="card-title mb-2 text-danger">
                                    <asp:Label ID="lblDebitToday" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                    <div class="col-lg-3 col-md-3 col-sm-6 mb-4">
                        <div class="card">
                            <div class="card-body">
                                <div class="card-title d-flex align-items-start justify-content-between">
                                    <div class="avatar flex-shrink-0">
                                        <img src="TemplateFiles/assets/img/icons/unicons/paypal.png" alt="Credit Card" class="rounded" />
                                    </div>
                                </div>
                                <span class="fw-semibold d-block mb-1">Total Transactions</span>
                                <h3 class="card-title text-nowrap mb-2 text-primary">
                                    <asp:Label ID="lblTransaction" runat="server"></asp:Label></h3>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
