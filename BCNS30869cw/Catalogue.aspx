<%@ Page Title="Pet Catalogue | HappyPaws" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalogue.aspx.cs" Inherits="BCNS30869cw.Catalogue" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="section-top">
        <div class="container">
            <div class="col-lg-10 offset-lg-1 text-center">
                <div class="section-top-title wow fadeInRight" data-wow-duration="1s" data-wow-delay="0.3s" data-wow-offset="0">
                    <h1>Pet Catalogue</h1>
                    <ul>
                        <li><a runat="server" href="~/Default.aspx">Home</a></li>
                        <li>/ Pet Catalogue</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>

    <!-- catalogue -->
    <section class="home_course section-padding">
        <div class="container">
            <div class="d-flex flex-wrap justify-content-between align-items-center mb-4">
                <div>
                    <asp:Label ID="lblResultInfo" runat="server" Text="" />
                    <asp:HyperLink ID="hlShowAll" runat="server" NavigateUrl="~/Catalogue.aspx" Text="Show all pets" CssClass="ms-2" Visible="false" />
                </div>
                <a runat="server" href="~/Adopter/AdvancedSearch.aspx">Need more filters? Try Advanced Search <i class="ti-arrow-top-right"></i></a>
            </div>

            <div class="row">
                <!-- The Repeater creates one card per pet from the database -->
                <asp:Repeater ID="rptPets" runat="server">
                    <ItemTemplate>
                        <div class="col-lg-4 col-sm-6 col-xs-12">
                            <div class="single_course hp-pet-card">
                                <div class="single_c_img">
                                    <asp:Image ID="imgPet" runat="server" CssClass="img-fluid"
                                        ImageUrl='<%# Eval("PhotoURL", "~/Assets/public/img/happypaws/{0}") %>'
                                        AlternateText='<%# Eval("PetName") %>' />
                                    <span><%# Eval("TypeName") %></span>
                                </div>
                                <h4>
                                    <asp:HyperLink ID="hlPet" runat="server"
                                        NavigateUrl='<%# Eval("PetID", "~/Adopter/PetProfile.aspx?id={0}") %>'
                                        Text='<%# Eval("PetName") %>' />
                                </h4>
                                <p><i class="fa-solid fa-paw"></i><%# Eval("Breed") %></p>
                                <p><i class="fa-solid fa-cake-candles"></i><%# Eval("AgeText") %></p>
                                <p><i class='fa-solid <%# Eval("GenderIcon") %>'></i><%# Eval("Gender") %></p>
                                <div class="price">Available for adoption</div>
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
