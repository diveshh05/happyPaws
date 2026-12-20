<%@ Page Title="Events | HappyPaws" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Events.aspx.cs" Inherits="BCNS30869cw.Events" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="section-top">
        <div class="container">
            <div class="col-lg-10 offset-lg-1 text-center">
                <div class="section-top-title wow fadeInRight" data-wow-duration="1s" data-wow-delay="0.3s" data-wow-offset="0">
                    <h1>Upcoming Events</h1>
                    <ul>
                        <li><a runat="server" href="~/Default.aspx">Home</a></li>
                        <li>/ Events</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>

    <!--events -->
    <section class="blog_area section-padding">
        <div class="container">
            <%-- Shown only when there are no upcoming events --%>
            <asp:Label ID="lblNoEvents" runat="server" Visible="false" CssClass="d-block text-center mb-4"
                Text="There are no upcoming events right now. Please check back soon!" />
            <div class="row">
                <%-- One card per event from the database --%>
                <asp:Repeater ID="rptEvents" runat="server">
                    <ItemTemplate>
                        <div class="col-lg-4 col-sm-6 col-xs-12 mb-4">
                            <div class="single_blog hp-event-card">
                                <asp:Image ID="imgEvent" runat="server" CssClass="img-fluid"
                                    ImageUrl='<%# Eval("PhotoPath", "~/Assets/public/img/happypaws/{0}") %>'
                                    AlternateText='<%#: Eval("Title") %>' />
                                <div class="content_box">
                                    <%-- {0:ddd d MMM yyyy} gives e.g. "Sat 19 Dec 2026" --%>
                                    <span><i class="fa-regular fa-calendar"></i><%# Eval("EventDate", "{0:ddd d MMM yyyy}") %> |
                                        <strong class="hp-event-cat"><%# Eval("Category") %></strong></span>
                                    <%-- <%#: %> = HTML-encoded, so typed text can't run as script --%>
                                    <h2><%#: Eval("Title") %></h2>
                                    <p class="hp-event-meta"><i class="fa-regular fa-clock"></i><%# Eval("TimeText") %></p>
                                    <p class="hp-event-meta"><i class="fa-solid fa-location-dot"></i><%#: Eval("Location") %></p>
                                    <p class="hp-event-desc"><%#: Eval("Description") %></p>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </section>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
