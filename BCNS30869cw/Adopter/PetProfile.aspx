<%@ Page Title="Pet Profile | HappyPaws" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="PetProfile.aspx.cs" Inherits="BCNS30869cw.Adopter.PetProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="section-top">
        <div class="container">
            <div class="col-lg-10 offset-lg-1 text-center">
                <div class="section-top-title wow fadeInRight" data-wow-duration="1s" data-wow-delay="0.3s" data-wow-offset="0">
                    <h1>Meet <asp:Literal ID="litBannerName" runat="server" Mode="Encode" /></h1>
                    <ul>
                        <li><a runat="server" href="~/Default.aspx">Home</a></li>
                        <li>/ <a runat="server" href="~/Catalogue.aspx">Pet Catalogue</a></li>
                        <li>/ Pet Profile</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>

    <!-- Pet profile -->
    <section class="our_event section-padding">
        <div class="container">
            <div class="row">

                <div class="col-lg-8 col-sm-12 col-xs-12 mb-4">
                    <div class="single_event_single">
                        <asp:Image ID="imgPet" runat="server" CssClass="img-fluid hp-profile-img" />
                        <div class="single_event_text_single">
                            <h4><asp:Literal ID="litName" runat="server" Mode="Encode" /></h4>
                            <span><i class="fa-solid fa-paw"></i><asp:Literal ID="litBreed" runat="server" Mode="Encode" /></span>
                            <span><i class="fa-solid fa-cake-candles"></i><asp:Literal ID="litAge" runat="server" /></span>
                            <span><i class="fa-solid fa-venus-mars"></i><asp:Literal ID="litGender" runat="server" /></span>
                        </div>
                    </div>

                    <div class="course-details-content section-bg">
                        <ul class="nav nav-tabs" role="tablist">
                            <li class="nav-item"><a href="#overview" class="nav-link active" data-bs-toggle="tab">Overview</a></li>
                            <li class="nav-item"><a href="#health" class="nav-link" data-bs-toggle="tab">Health</a></li>
                        </ul>
                        <div class="tab-content">
                            <!-- Overview (temperament + history) -->
                            <div class="tab-pane show fade active" id="overview">
                                <div class="overview">
                                    <p><b>Temperament:</b> <asp:Literal ID="litTemperament" runat="server" Mode="Encode" /></p>
                                    <p><b>History:</b> <asp:Literal ID="litHistory" runat="server" Mode="Encode" /></p>
                                </div>
                            </div>
                            <!-- Health -->
                            <div class="tab-pane fade" id="health">
                                <div class="overview">
                                    <ul class="list-unstyled hp-health">
                                        <li><b>Vaccinated:</b> <asp:Literal ID="litVaccinated" runat="server" /></li>
                                        <li><b>Special needs:</b> <asp:Literal ID="litSpecialNeeds" runat="server" Mode="Encode" /></li>
                                    </ul>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>

                <!-- details box, status, apply, related pets -->
                <div class="col-lg-4 col-sm-12 col-xs-12">
                    <div class="course_features">
                        <h3>Pet details</h3>
                        <ul>
                            <li><i class="fa-solid fa-dog"></i>Type <b><asp:Literal ID="litType" runat="server" Mode="Encode" /></b></li>
                            <li><i class="fa-solid fa-paw"></i>Breed <b><asp:Literal ID="litBreed2" runat="server" Mode="Encode" /></b></li>
                            <li><i class="fa-solid fa-cake-candles"></i>Age <b><asp:Literal ID="litAge2" runat="server" /></b></li>
                            <li><i class="fa-solid fa-venus-mars"></i>Gender <b><asp:Literal ID="litGender2" runat="server" /></b></li>
                            <li><i class="fa-solid fa-ruler"></i>Size <b><asp:Literal ID="litSize" runat="server" /></b></li>
                            <li><i class="fa-solid fa-weight-scale"></i>Weight <b><asp:Literal ID="litWeight" runat="server" /></b></li>
                            <li><i class="fa-solid fa-syringe"></i>Vaccinated <b><asp:Literal ID="litVaccinated2" runat="server" /></b></li>
                        </ul>
                    </div>
                    <div class="event_info_price mt-4">
                        <h4>Status: <asp:Literal ID="litStatus" runat="server" /></h4>
                    </div>
                    <div class="event_info_register">
                        <asp:HyperLink ID="hlApply" runat="server" CssClass="btn_one" Text="Apply to Adopt" />
                    </div>

                    <!-- You may also like: 3 other available pets -->
                    <div class="related_course">
                        <h3>You may also like</h3>
                        <asp:Repeater ID="rptRelated" runat="server">
                            <ItemTemplate>
                                <div class="single_rc">
                                    <div class="rc_img">
                                        <asp:Image ID="imgRelated" runat="server"
                                            ImageUrl='<%# Eval("PhotoURL", "~/Assets/public/img/happypaws/{0}") %>'
                                            AlternateText='<%# Eval("PetName") %>' />
                                    </div>
                                    <h4>
                                        <asp:HyperLink ID="hlRelated" runat="server"
                                            NavigateUrl='<%# Eval("PetID", "~/Adopter/PetProfile.aspx?id={0}") %>'
                                            Text='<%# Eval("PetName") %>' />
                                    </h4>
                                    <span><%# Eval("TypeName") %></span>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                    </div>
                </div>

            </div>
        </div>
    </section>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
