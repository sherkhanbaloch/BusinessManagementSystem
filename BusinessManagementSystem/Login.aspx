<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BusinessManagementSystem.Login" %>

<!DOCTYPE html>

<html lang="en" class="light-style customizer-hide" dir="ltr" data-theme="theme-default" data-assets-path="TemplateFiles/assets/" data-template="vertical-menu-template-free">
<head runat="server">
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=no, minimum-scale=1.0, maximum-scale=1.0">
    <title>Login - Business Management System</title>

    <!-- Favicon -->
    <link rel="icon" type="image/x-icon" href="TemplateFiles/assets/img/favicon/favicon.ico" />

    <!-- Fonts -->
    <link rel="preconnect" href="https://fonts.googleapis.com" />
    <link rel="preconnect" href="https://fonts.gstatic.com" crossorigin />
    <link
        href="https://fonts.googleapis.com/css2?family=Public+Sans:ital,wght@0,300;0,400;0,500;0,600;0,700;1,300;1,400;1,500;1,600;1,700&display=swap"
        rel="stylesheet" />

    <!-- Icons. Uncomment required icon fonts -->
    <link rel="stylesheet" href="TemplateFiles/assets/vendor/fonts/boxicons.css" />

    <!-- Core CSS -->
    <link rel="stylesheet" href="TemplateFiles/assets/vendor/css/core.css" class="template-customizer-core-css" />
    <link rel="stylesheet" href="TemplateFiles/assets/vendor/css/theme-default.css" class="template-customizer-theme-css" />
    <link rel="stylesheet" href="TemplateFiles/assets/css/demo.css" />

    <!-- Vendors CSS -->
    <link rel="stylesheet" href="TemplateFiles/assets/vendor/libs/perfect-scrollbar/perfect-scrollbar.css" />

    <!-- Page CSS -->
    <!-- Page -->
    <link rel="stylesheet" href="TemplateFiles/assets/vendor/css/pages/page-auth.css" />
    <!-- Helpers -->
    <script src="TemplateFiles/assets/vendor/js/helpers.js"></script>

    <!--! Template customizer & Theme config files MUST be included after core stylesheets and helpers.js in the head section -->
    <!--? Config:  Mandatory theme config file contain global vars & default theme options, Set your preferred theme option in this file.  -->
    <script src="TemplateFiles/assets/js/config.js"></script>

    <!-- Sweet Alert 2 -->
    <link href="TemplateFiles/libs/sweetalert2/sweetalert2.min.css" rel="stylesheet" />
    <script src="TemplateFiles/libs/sweetalert2/sweetalert2.min.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <!-- Content -->

        <div class="container-xxl">
            <div class="authentication-wrapper authentication-basic container-p-y">
                <div class="authentication-inner">

                    <!-- Register -->
                    <div class="card">
                        <div class="card-body">
                            <!-- Logo -->
                            <div class="app-brand justify-content-center">
                                <a href="index.html" class="app-brand-link gap-2">
                                    <span class="app-brand-logo demo">
                                        <img src="TemplateFiles/assets/img/icons/point-of-sale-icon.png" alt="application-logo" class="mx-auto w-75" />
                                    </span>
                                    <%--<span class="app-brand-text demo text-body fw-bolder text-capitalize">BMS - Pro</span>--%>
                                </a>
                            </div>
                            <!-- /Logo -->
                            <h4 class="mb-2 text-center">Business Management System</h4>
                            <br />
                            <div id="formAuthentication" class="mb-3">
                                <div class="mb-3">
                                    <label for="role" class="form-label">User Role</label>
                                    <asp:DropDownList ID="roleDDL" CssClass="form-control" runat="server">
                                        <asp:ListItem Text="Admin" />
                                        <asp:ListItem Text="User" />
                                    </asp:DropDownList>
                                </div>
                                <div class="mb-3">
                                    <label for="email" class="form-label">Email or Username</label>
                                    <asp:TextBox CssClass="form-control" ID="userNameTxt" name="email-username" placeholder="Enter your email or username" autofocus runat="server" />
                                </div>
                                <div class="mb-3 form-password-toggle">
                                    <div class="d-flex justify-content-between">
                                        <label class="form-label" for="password">Password</label>
                                        <a href="#">
                                            <small>Forgot Password?</small>
                                        </a>
                                    </div>
                                    <div class="input-group input-group-merge">
                                        <asp:TextBox TextMode="Password" CssClass="form-control" ID="passwordTxt" name="password" placeholder="&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;&#xb7;" aria-describedby="password" runat="server" />
                                        <span class="input-group-text cursor-pointer"><i class="bx bx-hide"></i></span>
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <div class="form-check">
                                        <asp:CheckBox ID="rememberMeChk" CssClass="form-check-input" runat="server" />
                                        <label class="form-check-label" for="rememberMeChk">Remember Me </label>
                                    </div>
                                </div>
                                <div class="mb-3">
                                    <asp:Button ID="btnLogin" CssClass="btn btn-primary d-grid w-100" Text="Sign In" OnClick="btnLogin_Click" runat="server" />
                                </div>
                                <div class="mb-3">
                                    <asp:Button ID="btnGoogleSignIn" CssClass="btn btn-danger d-grid w-100" Text="Continue With Google" OnClick="btnGoogleSignIn_Click" runat="server" />
                                </div>
                            </div>

                            <p class="text-center">
                                <span>New on our platform?</span>
                                <a href="auth-register-basic.html">
                                    <span>Create an account</span>
                                </a>
                            </p>
                        </div>
                    </div>
                    <!-- /Register -->
                </div>
            </div>
        </div>

        <!-- / Content -->
    </form>

    <!-- Core JS -->
    <!-- build:js assets/vendor/js/core.js -->
    <script src="TemplateFiles/assets/vendor/libs/jquery/jquery.js"></script>
    <script src="TemplateFiles/assets/vendor/libs/popper/popper.js"></script>
    <script src="TemplateFiles/assets/vendor/js/bootstrap.js"></script>
    <script src="TemplateFiles/assets/vendor/libs/perfect-scrollbar/perfect-scrollbar.js"></script>

    <script src="TemplateFiles/assets/vendor/js/menu.js"></script>
    <!-- endbuild -->

    <!-- Vendors JS -->

    <!-- Main JS -->
    <script src="TemplateFiles/assets/js/main.js"></script>

    <!-- Page JS -->

    <!-- Place this tag in your head or just before your close body tag. -->
    <script async defer src="https://buttons.github.io/buttons.js"></script>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>
</body>
</html>
