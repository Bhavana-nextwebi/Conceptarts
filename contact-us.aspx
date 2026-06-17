<%@ Page Title="" Language="C#" MasterPageFile="./MasterPage.master" AutoEventWireup="true" CodeFile="contact-us.aspx.cs" Inherits="contact_us" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <style>
        .capcha-refreshbox {
            height: 25px;
            width: 25px !important;
        }

        .img-captcha {
            position: relative !important;
            right: 0 !important;
            top: 6px !important;
        }

        .capcha-field {
            display: flex;
            align-items: center;
        }

            .capcha-field input {
                width: 40%;
                margin-left: 20px;
            }

            .capcha-field .form-control {
                margin-bottom: 0px;
            }

        @media only screen and (min-width:320px) and (max-width:767px) {
            .capcha-field input {
                margin-left: 5px;
                width: 53%;
            }
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="Server">
    <!-- Page Banner Start -->
    <div class="page-banner section">
        <div class="container">
            <div class="page-banner-wrapper text-center">
                <h2 class="title">Contact us</h2>
                <ul class="breadcrumb justify-content-center">
                    <li class="breadcrumb-item"><a href="Default.aspx">Home</a></li>
                    <li class="breadcrumb-item active">Contact us</li>
                </ul>
            </div>
        </div>
    </div>
    <!-- Page Banner End -->

    <!-- Contact Start -->
    <div class="section section-padding-02 mt-n10">
        <div class="container">
            <div class="row">
                <div class="col-lg-7">
                    <!-- Contact Wrapper Start -->
                    <div class="contact-wrapper">
                        <h4 class="contact-title">Get in touch</h4>
                        <p>
                            Sed ut perspiciatis unde omnis iste natus error sit voluptatem accusantium doloremque laudantium, totam rem aperiam, eaque ipsa quae ab illo inventore veritatis.
                        </p>
                        <p>
                            <asp:Label ID="lblStatus" runat="server" Visible="false" Width="100%"></asp:Label>
                        </p>

                        <div class="contact-form">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="single-form">
                                        <%--                                        <input type="text" name="name" placeholder="Full Name*">--%>
                                        <asp:TextBox ID="txtName" runat="server" placeholder="Full Name" CssClass="alphaonly"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtName" runat="server" ControlToValidate="txtName" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>


                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="single-form">
                                        <%--                                        <input type="email" name="email" placeholder="Email Address*">--%>
                                        <asp:TextBox ID="txtEmail" placeholder="Email" runat="server"></asp:TextBox>
                                        <asp:RegularExpressionValidator ID="rev1" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Invalid e-mail address" ValidationExpression="\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*"></asp:RegularExpressionValidator>
                                        <asp:RequiredFieldValidator ID="rfvtxtEmail" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtEmail" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>


                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="single-form">
                                        <%--                                        <input type="tel" name="num" placeholder="Mobile Number*">--%>
                                        <asp:TextBox ID="txtphone" runat="server" placeholder="Mobile Number" onkeypress="return isNumber(event)" MaxLength="10"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtphone" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtphone" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>
                                    </div>
                                </div>
                                <div class="col-md-6">
                                    <div class="single-form">
                                        <%--                                        <input type="text" name="city" placeholder="City*">--%>
                                        <asp:TextBox ID="txtCity" runat="server" placeholder="City" CssClass="alphaonly"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtCity" Display="Dynamic" ForeColor="Red" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>


                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <div class="single-form">
                                        <%--                                        <textarea name="message" placeholder="Write Your Message"></textarea>--%>
                                        <asp:TextBox ID="txtMessage" runat="server" placeholder=" Your Message" TextMode="MultiLine" Rows="20"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvtxtMessage" runat="server" Display="Dynamic" ForeColor="Red" ControlToValidate="txtMessage" SetFocusOnError="true" ValidationGroup="Contact" ErrorMessage="Field can't be empty"></asp:RequiredFieldValidator>


                                    </div>
                                </div>
                                <div class="col-md-12">
                                    <p class="capcha-field">


                                        <asp:Image ID="Image1" class="img-captcha" CssClass="border-width: 0px;" src="/capchanum.aspx?637725949916051783" runat="server" />
                                        <asp:ImageButton ID="ImageButton1" OnClick="ImageButton1_Click" ImageUrl="~/assets/img/refresh.jpg" CssClass="capcha-refreshbox" formnovalidate="" runat="server" />
                                        <asp:TextBox ID="txtCaptcha" placeholder="Please enter result here" CssClass="form-control capcha-box" runat="server"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" CssClass="clearfix" Display="Dynamic" ForeColor="Red" ControlToValidate="txtCaptcha" SetFocusOnError="true" ValidationGroup="cd" ErrorMessage="Enter Captcha here"></asp:RequiredFieldValidator>


                                    </p>
                                </div>
                                <p class="form-message"></p>
                                <div class="col-md-12">
                                    <div class="single-form">
                                        <%--                                        <button class="btn btn-primary btn-hover-dark rounded-pill">Send Message</button>--%>
                                        <asp:LinkButton ID="submit" runat="server" Text="Send Message" CssClass="btn btn-primary btn-hover-dark rounded-pill" OnClick="submit_Click" ValidationGroup="Contact"></asp:LinkButton>

                                    </div>
                                </div>
                            </div>

                        </div>
                    </div>
                    <!-- Contact Wrapper End -->
                </div>
                <div class="col-lg-5">
                    <!-- Contact Wrapper Start -->
                    <div class="contact-information">
                        <div class="single-information">
                            <div class="cnt-iconsec">
                                <span class="icofont-google-map"></span>
                            </div>
                            <div class="cnt-textsec">
                                <h5 class="title">Office Address</h5>
                                <p>245 Southern Street, Apartment no. 174 Central Twon, New Yourk, USa</p>
                            </div>
                        </div>
                        <div class="single-information">
                            <div class="cnt-iconsec">
                                <span class="icofont-phone"></span>
                            </div>
                            <div class="cnt-textsec">
                                <h5 class="title">Call</h5>
                                <p><a href="tel:+919876543210">+91 98765 43210</a></p>

                            </div>
                        </div>
                        <div class="single-information">
                            <div class="cnt-iconsec">
                                <span class="icofont-envelope"></span>
                            </div>
                            <div class="cnt-textsec">
                                <h5 class="title">Email</h5>
                                <p><a href="mailto:info@conceptsarts.com">info@conceptsarts.com</a></p>

                            </div>
                        </div>
                    </div>
                    <!-- Contact Wrapper End -->
                </div>
            </div>
        </div>
    </div>
    <!-- Contact End -->

</asp:Content>

