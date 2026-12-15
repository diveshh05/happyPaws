<%@ Page Title="Advanced Search | HappyPaws" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdvancedSearch.aspx.cs" Inherits="BCNS30869cw.Adopter.AdvancedSearch" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <section class="section-top">
        <div class="container">
            <div class="col-lg-10 offset-lg-1 text-center">
                <div class="section-top-title wow fadeInRight" data-wow-duration="1s" data-wow-delay="0.3s" data-wow-offset="0">
                    <h1>Advanced Search</h1>
                    <ul>
                        <li><a runat="server" href="~/Default.aspx">Home</a></li>
                        <li>/ Advanced Search</li>
                    </ul>
                </div>
            </div>
        </div>
    </section>

    <section class="home_course section-padding">
        <div class="container">
            <div class="row">

                <!-- FILTER PANEL -->
                <div class="col-lg-4 col-sm-12 mb-4">
                    <div class="hp-filter">
                        <h4 class="mb-3">Filter pets</h4>

                        <!-- Breed -->
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="txtBreed" Text="Breed" CssClass="form-label" />
                            <asp:TextBox ID="txtBreed" runat="server" CssClass="form-control" MaxLength="50" placeholder="e.g. Labrador" />
                            <asp:RegularExpressionValidator ID="revBreed" SetFocusOnError="true" runat="server" ControlToValidate="txtBreed"
                                ValidationExpression="^[A-Za-z\s\-]{0,50}$"
                                ErrorMessage="Breed: letters, spaces and hyphens only." Text="Incorrect" CssClass="hp-error" Display="Dynamic" />
                        </div>

                        <!-- Gender -->
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="ddlGender" Text="Gender" CssClass="form-label" />
                            <asp:DropDownList ID="ddlGender" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="Any gender" />
                                <asp:ListItem Value="Male" Text="Male" />
                                <asp:ListItem Value="Female" Text="Female" />
                            </asp:DropDownList>
                        </div>

                        <!-- Vaccinated -->
                        <div class="mb-3">
                            <asp:Label runat="server" AssociatedControlID="ddlVaccinated" Text="Vaccinated" CssClass="form-label" />
                            <asp:DropDownList ID="ddlVaccinated" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="Any" />
                                <asp:ListItem Value="1" Text="Vaccinated only" />
                                <asp:ListItem Value="0" Text="Not yet vaccinated" />
                            </asp:DropDownList>
                        </div>

                        <!-- Starting character: the first letter of the pet's name -->
                        <div class="mb-4">
                            <asp:Label runat="server" AssociatedControlID="ddlLetter" Text="Name starts with" CssClass="form-label" />
                            <asp:DropDownList ID="ddlLetter" runat="server" CssClass="form-select">
                                <asp:ListItem Value="" Text="Any letter" />
                                <asp:ListItem>A</asp:ListItem><asp:ListItem>B</asp:ListItem><asp:ListItem>C</asp:ListItem>
                                <asp:ListItem>D</asp:ListItem><asp:ListItem>E</asp:ListItem><asp:ListItem>F</asp:ListItem>
                                <asp:ListItem>G</asp:ListItem><asp:ListItem>H</asp:ListItem><asp:ListItem>I</asp:ListItem>
                                <asp:ListItem>J</asp:ListItem><asp:ListItem>K</asp:ListItem><asp:ListItem>L</asp:ListItem>
                                <asp:ListItem>M</asp:ListItem><asp:ListItem>N</asp:ListItem><asp:ListItem>O</asp:ListItem>
                                <asp:ListItem>P</asp:ListItem><asp:ListItem>Q</asp:ListItem><asp:ListItem>R</asp:ListItem>
                                <asp:ListItem>S</asp:ListItem><asp:ListItem>T</asp:ListItem><asp:ListItem>U</asp:ListItem>
                                <asp:ListItem>V</asp:ListItem><asp:ListItem>W</asp:ListItem><asp:ListItem>X</asp:ListItem>
                                <asp:ListItem>Y</asp:ListItem><asp:ListItem>Z</asp:ListItem>
                            </asp:DropDownList>
                        </div>

                        <!-- Buttons -->
                        <asp:ValidationSummary ID="ValidationSummary1" runat="server"
                            HeaderText="Please correct the following errors:" DisplayMode="BulletList"
                            ShowSummary="true" ShowMessageBox="true" ForeColor="Red" />
                        <asp:Button ID="btnFilter" runat="server" Text="Apply Filters" CssClass="btn_one w-100 border-0 mb-2" OnClick="btnFilter_Click" />
                        <div class="text-center">
                            <a runat="server" href="~/Adopter/AdvancedSearch.aspx">Clear all filters</a>
                        </div>
                    </div>
                </div>

                <!-- RESULTS -->
                <div class="col-lg-8 col-sm-12">
                    <asp:Label ID="lblResultInfo" runat="server" CssClass="d-block mb-4" />
                    <div class="row">
                        <asp:Repeater ID="rptPets" runat="server">
                            <ItemTemplate>
                                <div class="col-md-6">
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
                                        <div class="hp-badges">
                                            <span class="badge rounded-pill text-bg-light"><%# Eval("Temperament") %></span>
                                            <span class='badge rounded-pill <%# Eval("VaccClass") %>'><%# Eval("VaccText") %></span>
                                        </div>
                                        <div class="hp-needs">Special needs:
                                            <asp:Literal ID="litNeeds" runat="server" Mode="Encode" Text='<%# Eval("Needs") %>' /></div>
                                        <div class="price">Available for adoption</div>
                                    </div>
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
