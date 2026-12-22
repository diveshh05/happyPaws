<%@ Page Title="My Applications | HappyPaws" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="MyApplications.aspx.cs" Inherits="BCNS30869cw.Adopter.MyApplications" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="section-top">
        <div class="container">
            <div class="col-lg-10 offset-lg-1 text-center">
                <div class="section-top-title wow fadeInRight" data-wow-duration="1s" data-wow-delay="0.3s" data-wow-offset="0">
                    <h1>My Applications</h1>
                    <ul>
                        <li><a runat="server" href="~/Default.aspx">Home</a></li>
                        <li>/ My Applications</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>

    <section class="section-padding">
        <div class="container">

            <div class="d-flex flex-wrap justify-content-between align-items-center mb-4">
                <div>
                    <h3 class="mb-1">Your adoption applications</h3>
                    <p class="mb-0">Track the progress of every pet you have applied for.</p>
                </div>
                <a runat="server" href="~/Catalogue.aspx" class="btn_one mt-3 mt-md-0">Browse more pets</a>
            </div>

            <asp:Label ID="lblNoApplications" runat="server" Visible="false" CssClass="d-block text-center mb-4"
                Text="You have not applied for any pets yet. Browse our catalogue to find your new friend!" />

            <div class="hp-card" id="divTable" runat="server">
                <div class="table-responsive">
                    <table class="table align-middle hp-table mb-0">
                        <thead>
                            <tr>
                                <th>Pet</th>
                                <th>Applied on</th>
                                <th>Status</th>
                                <th>Note from HappyPaws</th>
                                <th></th>
                            </tr>
                        </thead>
                        <tbody>
                            <%-- One <tr> is created for each application --%>
                            <asp:Repeater ID="rptApplications" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <div class="d-flex align-items-center">
                                                <%-- {0} is replaced by the file name from the database --%>
                                                <asp:Image ID="imgPet" runat="server" CssClass="hp-thumb"
                                                    ImageUrl='<%# Eval("PhotoURL", "~/Assets/public/img/happypaws/{0}") %>'
                                                    AlternateText='<%# Eval("PetName") %>' />
                                                <div>
                                                    <%-- <%#: shows the value AND HTML-encodes it (stops XSS) --%>
                                                    <strong><%#: Eval("PetName") %></strong><br />
                                                    <small><%#: Eval("TypeName") %> · <%#: Eval("Breed") %></small>
                                                </div>
                                            </div>
                                        </td>
                                        <td><%# Eval("DateSubmitted", "{0:dd MMM yyyy}") %></td>
                                        <td><span class='badge rounded-pill <%# Eval("BadgeClass") %>'><%#: Eval("Status") %></span></td>
                                        <td>
                                            <%#: Eval("Note") %>
                                            <%-- Only visible when a home visit date exists --%>
                                            <asp:Panel ID="pnlVisit" runat="server" Visible='<%# Eval("HomeVisitDate") != DBNull.Value %>'>
                                                <small>Home visit: <%# Eval("HomeVisitDate", "{0:dd MMM yyyy}") %></small>
                                            </asp:Panel>
                                        </td>
                                        <td>
                                            <asp:HyperLink ID="lnkPet" runat="server" Text="View pet"
                                                NavigateUrl='<%# Eval("PetID", "~/Adopter/PetProfile.aspx?id={0}") %>' />
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>
            <div class="hp-legend mt-4">
                <p class="mb-2"><span class="badge rounded-pill text-bg-warning">In Process</span>Received, our team is reviewing your application.</p>
                <p class="mb-2"><span class="badge rounded-pill text-bg-success">Approved</span>Congratulations! We will arrange a home visit and handover.</p>
                <p class="mb-0"><span class="badge rounded-pill text-bg-danger">Rejected</span>This pet is not the right match this time. See the note for details.</p>
            </div>

        </div>
    </section>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
