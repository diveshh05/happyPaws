<%@ Page Title="My Requests | HappyPaws" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyRequests.aspx.cs" Inherits="BCNS30869cw.Owner.MyRequests" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- START PAGE BANNER -->
    <section class="section-top">
        <div class="container">
            <div class="col-lg-10 offset-lg-1 text-center">
                <div class="section-top-title wow fadeInRight" data-wow-duration="1s" data-wow-delay="0.3s" data-wow-offset="0">
                    <h1>My Requests</h1>
                    <ul>
                        <li><a runat="server" href="~/Default.aspx">Home</a></li>
                        <li> / My Requests</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>
    <!-- END PAGE BANNER -->

    <!-- START MY REQUESTS (F6) -->
    <section class="section-padding">
        <div class="container">

            <div class="mb-4">
                <h3 class="mb-1">Your surrender requests</h3>
                <p class="mb-0">Follow each request and its drop-off status here.</p>
            </div>

            <!-- Shown when the owner has no requests -->
            <asp:Label ID="lblNoRequests" runat="server" Visible="false" CssClass="d-block text-center mb-4"
                Text="You have not submitted any surrender requests." />

            <!-- One card per request -->
            <asp:Repeater ID="rptRequests" runat="server">
                <ItemTemplate>
                    <div class="hp-card mb-4">
                        <div class="row align-items-center">
                            <div class="col-md-3 mb-3 mb-md-0">
                                <asp:Image ID="imgRequest" runat="server" CssClass="hp-request-img"
                                    ImageUrl='<%# Eval("PhotoPath", "~/Assets/public/img/happypaws/{0}") %>'
                                    AlternateText='<%# Eval("PetName") %>' />
                            </div>
                            <div class="col-md-9">
                                <div class="d-flex flex-wrap justify-content-between align-items-center">
                                    <h4 class="mb-1"><%# Eval("PetName") %>
                                        <small class="text-muted">· <%# Eval("TypeName") %> · Request #<%# Eval("RequestID") %></small></h4>
                                    <span class='badge rounded-pill <%# Eval("BadgeClass") %>'><%# Eval("Status") %></span>
                                </div>
                                <p class="mb-1"><small>Submitted on <%# Eval("DateSubmitted", "{0:dd MMM yyyy}") %></small></p>
                                <p class="mb-2"><small>Drop-off: <%# Eval("DropOffStatus") %></small></p>

                                <!-- Note from HappyPaws: only when the admin wrote one -->
                                <asp:Panel ID="pnlNote" runat="server" Visible='<%# Eval("AdminComments") != DBNull.Value %>'>
                                    <p class="mb-0"><b>Note from HappyPaws:</b>
                                        <asp:Literal ID="litNote" runat="server" Mode="Encode" Text='<%# Eval("AdminComments") %>' /></p>
                                </asp:Panel>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

        </div>
    </section>
    <!-- END MY REQUESTS -->

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
