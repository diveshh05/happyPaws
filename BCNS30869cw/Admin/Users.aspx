<%@ Page Title="Users | HappyPaws Admin" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="BCNS30869cw.Admin.Users" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%-- Page heading --%>
    <div class="mb-6">
        <h1 class="fs-3 mb-1">Users</h1>
        <p class="mb-0 text-secondary">Click "View" to see a user's details. Frozen users cannot sign in until they are unfrozen.</p>
    </div>

    <%-- Message after Freeze / Unfreeze. EnableViewState="false" = it disappears on the next click --%>
    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-4 fw-semibold" EnableViewState="false" />

    <div class="row g-6">

        <%-- ========== LEFT: list of all users (first DataList) ========== --%>
        <div class="col-lg-7">
            <div class="card card-lg">
                <div class="card-header border-bottom-0">
                    <h5 class="mb-0">All registered users</h5>
                </div>
                <div class="card-body pt-0">
                    <%-- RepeatLayout="Flow" = no HTML table around the items, so our own cards are used --%>
                    <asp:DataList ID="dlstuser" runat="server" RepeatLayout="Flow" CssClass="d-block">
                        <ItemTemplate>
                            <div class="d-flex align-items-center justify-content-between border-bottom py-3">
                                <div class="d-flex align-items-center gap-3">
                                    <%-- Circle with the first letter of the first name --%>
                                    <span class="avatar avatar-md rounded-circle bg-primary-subtle text-primary fw-bold d-inline-flex align-items-center justify-content-center"
                                          style="width:40px;height:40px;"><%#: Eval("Initial") %></span>
                                    <div>
                                        <%-- <%#: %> = like <%# %> but HTML-encodes the text (blocks XSS) --%>
                                        <div class="fw-semibold"><%#: Eval("FullName") %></div>
                                        <small class="text-secondary">@<%#: Eval("Username") %> · <%# Eval("RoleName") %></small>
                                    </div>
                                </div>
                                <div class="d-flex align-items-center gap-2">
                                    <span class='badge <%# Eval("StatusClass") %>'><%# Eval("AccountStatus") %></span>
                                    <%-- Link to the same page with ?ID=<UserID> (like the lecturer's viewusers.aspx?ID={0}) --%>
                                    <asp:HyperLink ID="hlView" runat="server" Text="View" CssClass="btn btn-white btn-sm"
                                        NavigateUrl='<%# Eval("UserID", "~/Admin/Users.aspx?ID={0}") %>' />
                                </div>
                            </div>
                        </ItemTemplate>
                    </asp:DataList>
                </div>
            </div>
        </div>

        <%-- ========== RIGHT: details of the chosen user (second DataList) ========== --%>
        <div class="col-lg-5">
            <%-- Hidden until a user is chosen with ?ID= --%>
            <asp:DataList ID="dlstuserdetails" runat="server" Visible="false" RepeatLayout="Flow" CssClass="d-block">
                <ItemTemplate>
                    <div class="card card-lg">
                        <div class="card-header text-center bg-dark text-white">
                            <div class="fs-1 fw-bold"><%#: Eval("Initial") %></div>
                            <div class="fs-5"><%#: Eval("FullName") %></div>
                            <small>@<%#: Eval("Username") %> · <%# Eval("RoleName") %></small>
                        </div>
                        <div class="card-body">
                            <p class="mb-1"><b>Email:</b> <%#: Eval("Email") %></p>
                            <p class="mb-1"><b>Phone:</b> <%#: Eval("Phone") %></p>
                            <p class="mb-1"><b>Address:</b> <%#: Eval("Address") %></p>
                            <%-- {0:dd MMM yyyy} formats the date, e.g. 12 Dec 2026 --%>
                            <p class="mb-0"><b>Member since:</b> <%# Eval("DateRegistered", "{0:dd MMM yyyy}") %></p>
                        </div>
                        <div class="card-footer">
                            <b>Account Status:</b>
                            <span class='badge <%# Eval("StatusClass") %>'><%# Eval("AccountStatus") %></span>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:DataList>

            <%-- Freeze / Unfreeze button (its text is set in the code) --%>
            <asp:Button ID="btnToggleStatus" runat="server" Visible="false" CausesValidation="false"
                CssClass="btn btn-outline-danger w-100 mt-3" OnClick="btnToggleStatus_Click"
                OnClientClick="return confirm('Are you sure you want to change this account status?');" />
        </div>

    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
