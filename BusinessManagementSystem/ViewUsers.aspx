<%@ Page Title="" Language="C#" MasterPageFile="~/Dashboard.Master" AutoEventWireup="true" CodeBehind="ViewUsers.aspx.cs" Inherits="BusinessManagementSystem.ViewUsers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="https://maxcdn.bootstrapcdn.com/font-awesome/4.7.0/css/font-awesome.min.css" rel="stylesheet" />

    <script src="http://code.jquery.com/jquery-1.10.2.min.js" type="text/javascript"></script>
    <script type="text/javascript">

        function ImagePreview(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%=ImageBox.ClientID%>').prop('src', e.target.result)
                        .width(70)
                        .height(70);
                };
                reader.readAsDataURL(input.files[0]);
            }
        }

        function ImagePreviewEdit(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) {
                    $('#<%=ImageBoxEdit.ClientID%>').prop('src', e.target.result)
                        .width(70)
                        .height(70);
                };
                reader.readAsDataURL(input.files[0]);
            }
        }

    </script>


    <style>
        body {
            margin-top: 20px;
            background: #eee;
        }

        .single_advisor_profile {
            position: relative;
            margin-bottom: 50px;
            -webkit-transition-duration: 500ms;
            transition-duration: 500ms;
            z-index: 1;
            border-radius: 15px;
            -webkit-box-shadow: 0 0.25rem 1rem 0 rgba(47, 91, 234, 0.125);
            box-shadow: 0 0.25rem 1rem 0 rgba(47, 91, 234, 0.125);
        }

            .single_advisor_profile .advisor_thumb {
                position: relative;
                z-index: 1;
                border-radius: 15px 15px 0 0;
                margin: 0 auto;
                padding: 30px 30px 0 30px;
                background-color: #696cff;
                overflow: hidden;
            }

                .single_advisor_profile .advisor_thumb::after {
                    -webkit-transition-duration: 500ms;
                    transition-duration: 500ms;
                    position: absolute;
                    width: 150%;
                    height: 80px;
                    bottom: -45px;
                    left: -25%;
                    content: "";
                    background-color: #ffffff;
                    -webkit-transform: rotate(-15deg);
                    transform: rotate(-15deg);
                }

        @media only screen and (max-width: 575px) {
            .single_advisor_profile .advisor_thumb::after {
                height: 160px;
                bottom: -90px;
            }
        }

        .single_advisor_profile .advisor_thumb .social-info {
            position: absolute;
            z-index: 1;
            width: 100%;
            bottom: 0;
            right: 30px;
            text-align: right;
        }

            .single_advisor_profile .advisor_thumb .social-info a {
                font-size: 14px;
                color: #020710;
                padding: 0 5px;
            }

                .single_advisor_profile .advisor_thumb .social-info a:hover,
                .single_advisor_profile .advisor_thumb .social-info a:focus {
                    color: #3f43fd;
                }

                .single_advisor_profile .advisor_thumb .social-info a:last-child {
                    padding-right: 0;
                }

        .single_advisor_profile .single_advisor_details_info {
            position: relative;
            z-index: 1;
            padding: 30px;
            text-align: right;
            -webkit-transition-duration: 500ms;
            transition-duration: 500ms;
            border-radius: 0 0 15px 15px;
            background-color: #ffffff;
        }

            .single_advisor_profile .single_advisor_details_info::after {
                -webkit-transition-duration: 500ms;
                transition-duration: 500ms;
                position: absolute;
                z-index: 1;
                width: 100px;
                height: 3px;
                background-color: #3f43fd;
                content: "";
                top: 12px;
                right: 30px;
            }

            .single_advisor_profile .single_advisor_details_info h6 {
                margin-bottom: 0.25rem;
                -webkit-transition-duration: 500ms;
                transition-duration: 500ms;
            }

        @media only screen and (min-width: 768px) and (max-width: 991px) {
            .single_advisor_profile .single_advisor_details_info h6 {
                font-size: 14px;
            }
        }

        .single_advisor_profile .single_advisor_details_info p {
            -webkit-transition-duration: 500ms;
            transition-duration: 500ms;
            margin-bottom: 0;
            font-size: 14px;
        }

        @media only screen and (min-width: 768px) and (max-width: 991px) {
            .single_advisor_profile .single_advisor_details_info p {
                font-size: 12px;
            }
        }

        .single_advisor_profile:hover .advisor_thumb::after,
        .single_advisor_profile:focus .advisor_thumb::after {
            background-color: #070a57;
        }

        .single_advisor_profile:hover .advisor_thumb .social-info a,
        .single_advisor_profile:focus .advisor_thumb .social-info a {
            color: #ffffff;
        }

            .single_advisor_profile:hover .advisor_thumb .social-info a:hover,
            .single_advisor_profile:hover .advisor_thumb .social-info a:focus,
            .single_advisor_profile:focus .advisor_thumb .social-info a:hover,
            .single_advisor_profile:focus .advisor_thumb .social-info a:focus {
                color: #ffffff;
            }

        .single_advisor_profile:hover .single_advisor_details_info,
        .single_advisor_profile:focus .single_advisor_details_info {
            background-color: #070a57;
        }

            .single_advisor_profile:hover .single_advisor_details_info::after,
            .single_advisor_profile:focus .single_advisor_details_info::after {
                background-color: #ffffff;
            }

            .single_advisor_profile:hover .single_advisor_details_info h6,
            .single_advisor_profile:focus .single_advisor_details_info h6 {
                color: #ffffff;
            }

            .single_advisor_profile:hover .single_advisor_details_info p,
            .single_advisor_profile:focus .single_advisor_details_info p {
                color: #ffffff;
            }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="container-xxl flex-grow-1 container-p-y">

        <h4 class="fw-light py-3 mb-4 bg-primary text-white rounded px-3">View users</h4>

        <!-- Button trigger modal -->
        <div class="row">
            <div class="col-md-7 my-1">
                <asp:TextBox ID="searchTxt" CssClass="form-control" placeholder="Search User Name" AutoPostBack="true" OnTextChanged="searchTxt_TextChanged" runat="server"></asp:TextBox>
            </div>

            <div class="col-md-2 d-grid my-1">
                <asp:Button ID="btnRefresh" Text="Refresh" CssClass="btn btn-success" runat="server" />
            </div>
            <div class="col-md-3 d-grid my-1">
                <button type="button" class="btn btn-primary" data-bs-toggle="modal" data-bs-target="#staticBackdrop">
                    Add New User
                </button>
            </div>
        </div>
        <!-- Button trigger modal -->

        <br />
        <br />

        <!-- Save Modal -->
        <div class="modal fade" id="staticBackdrop" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="staticBackdropLabel">Add New User</h1>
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
                                <label class="form-label">Role</label>
                                <asp:DropDownList ID="roleDDL" CssClass="form-control" runat="server">
                                    <asp:ListItem Text="Select Role"></asp:ListItem>
                                    <asp:ListItem Text="Administrator"></asp:ListItem>
                                    <asp:ListItem Text="User"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Password</label>
                                <asp:TextBox ID="passwordTxt" CssClass="form-control" placeholder="Password" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <asp:Label Text="User Image" CssClass="col-form-label" runat="server" />
                                <asp:Label ID="lblMessage" Text="" CssClass="col-form-label" runat="server" />
                                <asp:FileUpload ID="FileUpload1" CssClass="form-control" onchange="ImagePreview(this);" runat="server" />
                            </div>
                            <div class="col mb-3">
                                <asp:Image ID="ImageBox" CssClass="border border-dark" Height="70px" Width="70px" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('staticBackdrop')">Close</button>
                        <asp:Button ID="btnSave" CssClass="btn btn-primary" Text="Save User" runat="server" OnClick="btnSave_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Save Modal -->

        <!-- Repeater -->
        <div class="row">
            <asp:Repeater ID="Repeater1" OnItemCommand="Repeater1_ItemCommand" runat="server">
                <ItemTemplate>
                    <!-- Single Advisor-->
                    <div class="col-12 col-sm-6 col-lg-3">
                        <div class="single_advisor_profile wow fadeInUp" data-wow-delay="0.2s" style="visibility: visible; animation-delay: 0.2s; animation-name: fadeInUp;">
                            <!-- Team Thumb-->
                            <div class="advisor_thumb">
                                <asp:Image ID="Image1" runat="server" Width="200" ImageUrl='<%# Eval("userImageURL") %>' />
                                <%--<img src="https://bootdey.com/img/Content/avatar/avatar1.png" alt="">--%>
                                <!-- Social Info-->
                                <div class="social-info">
                                    <asp:LinkButton ID="editLink" Text="Edit" CssClass="text-primary mx-2" CommandName="cmdEdit" CommandArgument='<%# Eval("userID") %>' runat="server"> <i class=" bx bx-edit-alt me-1"></i> </asp:LinkButton><asp:LinkButton ID="deleteLink" Text="Delete" CssClass="text-danger mx-2" CommandName="cmdDelete" CommandArgument='<%# Eval("userID") %>' runat="server" OnClientClick="return confirmDeleteRecord(this);"> <i class="bx bx-trash me-1"></i> </asp:LinkButton>
                                </div>
                            </div>
                            <!-- Team Details-->
                            <div class="single_advisor_details_info">
                                <h6>
                                    <asp:Label ID="LabelUserName" Text='<%# Eval("userName") %>' runat="server" />
                                </h6>
                                <p class="designation">
                                    <asp:Label ID="LabelRole" Text='<%# Eval("userRole") %>' runat="server" />
                                </p>
                                <asp:HiddenField ID="passwordHidden" Value='<%# Eval("userPassword") %>' runat="server" />
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>
        </div>

        <!-- /Repeater -->

        <!-- Update Modal -->
        <div class="modal fade" id="updateModal" data-bs-backdrop="static" data-bs-keyboard="false" tabindex="-1" aria-labelledby="staticBackdropLabel" aria-hidden="true">
            <div class="modal-dialog">
                <div class="modal-content">
                    <div class="modal-header">
                        <h1 class="modal-title fs-5" id="updateModalLabel">Edit User Details</h1>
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
                                <label class="form-label">Role</label>
                                <asp:DropDownList ID="roleDDLEdit" CssClass="form-control" runat="server">
                                    <asp:ListItem Text="Select Role"></asp:ListItem>
                                    <asp:ListItem Text="Administrator"></asp:ListItem>
                                    <asp:ListItem Text="User"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="col mb-3">
                                <label class="form-label">Password</label>
                                <asp:TextBox ID="passwordTxtEdit" CssClass="form-control" placeholder="Password" runat="server"></asp:TextBox>
                            </div>
                        </div>
                        <div class="row g-2">
                            <div class="col mb-3">
                                <asp:Label Text="User Image" CssClass="col-form-label" runat="server" />
                                <asp:Label ID="lblMessageEdit" Text="" CssClass="col-form-label" runat="server" />
                                <asp:FileUpload ID="FileUpload2" CssClass="form-control" onchange="ImagePreviewEdit(this);" runat="server" />
                            </div>
                            <div class="col mb-3">
                                <asp:Image ID="ImageBoxEdit" CssClass="border border-dark" Height="70px" Width="70px" runat="server" />
                            </div>
                        </div>
                    </div>
                    <div class="modal-footer">
                        <button type="button" class="btn btn-outline-secondary" data-bs-dismiss="modal" onclick="closeModal('updateModal')">Close</button>
                        <asp:Button ID="btnUpdate" CssClass="btn btn-primary" Text="Update User" runat="server" OnClick="btnUpdate_Click" />
                    </div>
                </div>
            </div>
        </div>
        <!-- /Update Modal -->

    </div>

    <!-- Custom JS -->
    <script src="TemplateFiles/js/myJavaScript.js"></script>

</asp:Content>
