<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="ErrorPage.aspx.cs" Inherits="BusinessManagementSystem.ErrorPage" %>

<!DOCTYPE html>

<html lang="en" class="light-style customizer-hide" dir="ltr" data-theme="theme-default" data-assets-path="TemplateFiles/assets/" data-template="vertical-menu-template-free">
<head runat="server">
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=no, minimum-scale=1.0, maximum-scale=1.0">
    <meta name="description" content="" />

    <title>Error Page | Business Management System</title>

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
    <link rel="stylesheet" href="TemplateFiles/assets/vendor/css/pages/page-misc.css" />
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

        <!-- Error -->
        <div class="container-xxl container-p-y">
            <div class="misc-wrapper">
                <h2 class="mb-2 mx-2">Page Not Found :(</h2>
                <p class="mb-4 mx-2">Oops! 😖 The requested URL was not found on this server.</p>
                <asp:Button ID="btnBack" CssClass="btn btn-primary" runat="server" Text="Back to home" OnClick="btnBack_Click" />
                <div class="mt-3">
                    <img
                        src="TemplateFiles/assets/img/illustrations/page-misc-error-light.png"
                        alt="page-misc-error-light"
                        width="500"
                        class="img-fluid"
                        data-app-dark-img="illustrations/page-misc-error-dark.png"
                        data-app-light-img="illustrations/page-misc-error-light.png" />
                </div>
            </div>
        </div>
        <!-- /Error -->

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
