<%@ Page Title="Sign In | HappyPaws" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="BCNS30869cw.Login" %>

<%@ Register TagPrefix="user" TagName="Login" Src="~/Controls/Logincrtl.ascx" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="section-top">
        <div class="container">
            <div class="col-lg-10 offset-lg-1 text-center">
                <div class="section-top-title wow fadeInRight" data-wow-duration="1s" data-wow-delay="0.3s" data-wow-offset="0">
                    <h1>Sign In</h1>
                    <ul>
                        <li><a runat="server" href="~/Default.aspx">Home</a></li>
                        <li>/ Sign In</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    
    <div class="contact_area section-padding">
        <div class="container">
            <div class="row">

                <div class="col-lg-7 col-sm-12 col-xs-12 mb-4">
                    <div class="contact">
                        <h3 class="mb-2">Welcome back</h3>
                        <p class="mb-4">Sign in as a pet owner, adopter or administrator.</p>

                        <!-- Error message from the server (e.g. wrong password, frozen account) -->
                        <asp:Label ID="lblMessage" runat="server" CssClass="hp-error mb-3" EnableViewState="false" />

                        <div class="row">

                            <user:Login ID="ucuserlogin" runat="server" />

                            <!-- Sign in button -->
                            <div class="col-md-12">

                                <asp:ValidationSummary ID="ValidationSummary1" runat="server" HeaderText="Please fix the following errors:" CssClass="hp-error" DisplayMode="BulletList" ShowSummary="true" ShowMessageBox="true" ForeColor="Red" />

                                <asp:Button ID="btnLogin" runat="server" Text="Sign In" CssClass="btn_one" />
                            </div>

                            <div class="col-md-12 mt-3 text-center">
                                <p>Don't have an account? <a runat="server" href="~/Register.aspx">Register here</a></p>
                            </div>
                        </div>
                    </div>
                </div>

                <div class="col-lg-5 col-sm-12 col-xs-12">
                    <div class="hp-side-panel">
                        <img runat="server" src="~/Assets/public/img/happypaws/login-side.jpg" class="hp-side-img" alt="A rescued pet waiting for a home" />
                        <h4>New to HappyPaws?</h4>
                        <p class="mb-4">Create a free account to adopt a pet, or to find a safe new home for yours.</p>
                        <a runat="server" href="~/Register.aspx" class="btn_one">Create an account</a>
                    </div>
                </div>

            </div>
        </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
