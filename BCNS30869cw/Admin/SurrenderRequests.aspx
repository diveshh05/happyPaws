<%@ Page Title="Surrender Requests | HappyPaws Admin" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="SurrenderRequests.aspx.cs" Inherits="BCNS30869cw.Admin.SurrenderRequests" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <!-- ===== PAGE HEADING ===== -->
    <div class="mb-6">
        <h1 class="fs-3 mb-1">Surrender Requests</h1>
        <p class="mb-0 text-secondary">Review requests from pet owners, accept or reject them, and arrange drop-off.</p>
    </div>

    <!-- Message after an action -->
    <asp:Label ID="lblMessage" runat="server" CssClass="d-block mb-4 fw-semibold text-success" EnableViewState="false" />

    <!-- ===== LIST OF REQUESTS ===== -->
    <div class="card card-lg mb-6">

        <!-- Filters -->
        <div class="card-header border-bottom-0">
            <div class="row g-3 align-items-end">
                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="ddlStatusFilter" Text="Status" CssClass="form-label" />
                    <%-- The values are the same words as the CHECK rule in the database --%>
                    <asp:DropDownList ID="ddlStatusFilter" runat="server" CssClass="form-select">
                        <asp:ListItem Value="" Text="All statuses" />
                        <asp:ListItem Value="Pending" Text="Pending" />
                        <asp:ListItem Value="Approved" Text="Approved" />
                        <asp:ListItem Value="Rejected" Text="Rejected" />
                        <asp:ListItem Value="Cancelled" Text="Cancelled" />
                    </asp:DropDownList>
                </div>
                <div class="col-md-5">
                    <asp:Label runat="server" AssociatedControlID="txtSearch" Text="Search pet or owner" CssClass="form-label" />
                    <asp:TextBox ID="txtSearch" runat="server" CssClass="form-control" MaxLength="50" placeholder="e.g. Tiger or Priya" />
                    <asp:RegularExpressionValidator ID="revSearch" runat="server" ControlToValidate="txtSearch" ValidationGroup="Filter"
                        ValidationExpression="^[A-Za-z\s\-']{0,50}$"
                        ErrorMessage="Letters, spaces, hyphens and apostrophes only." CssClass="text-danger small" Display="Dynamic" />
                </div>
                <div class="col-md-3">
                    <asp:Button ID="btnFilter" runat="server" Text="Filter" CssClass="btn btn-primary w-100" ValidationGroup="Filter" OnClick="btnFilter_Click" />
                </div>
            </div>
        </div>

        <!-- Table: one row per request -->
        <div class="table-responsive">
            <asp:GridView ID="gvs" runat="server" DataKeyNames="RequestID" AutoGenerateColumns="false"
                AllowPaging="true" PageSize="8" GridLines="None"
                CssClass="table text-nowrap mb-0 table-centered table-hover"
                EmptyDataText="No requests found."
                OnPageIndexChanging="gvs_PageIndexChanging"
                OnSelectedIndexChanged="gvs_SelectedIndexChanged">
                <SelectedRowStyle CssClass="table-active" />
                <Columns>
                    <asp:BoundField DataField="RequestID" HeaderText="#" />
                    <asp:TemplateField HeaderText="Pet">
                        <ItemTemplate>
                            <div class="d-flex align-items-center gap-2">
                                <asp:Image ID="imgThumb" runat="server" CssClass="hp-admin-thumb"
                                    ImageUrl='<%# Eval("PhotoPath", "~/Assets/public/img/happypaws/{0}") %>'
                                    AlternateText='<%# Eval("PetName") %>' />
                                <span><%#: Eval("PetName") %> <small class="text-secondary">(<%#: Eval("TypeName") %>)</small></span>
                            </div>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="OwnerName" HeaderText="Owner" />
                    <asp:BoundField DataField="DateSubmitted" HeaderText="Submitted" DataFormatString="{0:dd MMM yyyy}" />
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <span class='badge <%# Eval("BadgeClass") %>'><%#: Eval("Status") %></span>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="DropOffStatus" HeaderText="Drop-off" />
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <%-- CommandName="Select" fires gvs_SelectedIndexChanged --%>
                            <asp:LinkButton ID="lbtnReview" runat="server" CommandName="Select" Text="Review"
                                CausesValidation="false" CssClass="btn btn-white btn-sm" />
                        </ItemTemplate>
                    </asp:TemplateField>
                </Columns>
            </asp:GridView>
        </div>
    </div>

    <!-- ===== REVIEW PANEL: hidden until "Review" is clicked ===== -->
    <asp:Panel ID="pnlReview" runat="server" Visible="false">
        <%-- Remembers which request is open --%>
        <asp:HiddenField ID="hfRequestId" runat="server" />

        <div class="card card-lg">
            <div class="card-header border-bottom-0">
                <h5 class="mb-0"><asp:Literal ID="litTitle" runat="server" Mode="Encode" /></h5>
            </div>
            <div class="card-body">
                <div class="row g-6">

                    <!-- LEFT: request details. Mode="Encode" makes the owner's text safe to show -->
                    <div class="col-lg-6">
                        <asp:Image ID="imgReview" runat="server" CssClass="hp-admin-photo mb-4" />

                        <h6 class="mb-2">Pet</h6>
                        <p class="mb-4"><asp:Literal ID="litPet" runat="server" Mode="Encode" /><br />
                            <span class="text-secondary"><asp:Literal ID="litOther" runat="server" Mode="Encode" /></span></p>

                        <h6 class="mb-2">Reason for surrender</h6>
                        <p class="mb-4"><b><asp:Literal ID="litReason" runat="server" Mode="Encode" /></b>
                            <asp:Literal ID="litReasonDetails" runat="server" Mode="Encode" /></p>

                        <h6 class="mb-2">Owner</h6>
                        <p class="mb-4"><asp:Literal ID="litOwner" runat="server" Mode="Encode" /></p>
                    </div>

                    <!-- RIGHT: decision -->
                    <div class="col-lg-6">

                        <%-- Shown when the request was already decided --%>
                        <asp:Panel ID="pnlDecided" runat="server" CssClass="border rounded-3 p-4">
                            <asp:Literal ID="litDecision" runat="server" Mode="Encode" />
                        </asp:Panel>

                        <%-- Shown only while the request is Pending --%>
                        <asp:Panel ID="pnlDecision" runat="server">

                            <!-- Option 1: ACCEPT -->
                            <div class="border rounded-3 p-4 mb-4">
                                <h6 class="mb-3 text-success"><i class="ti ti-check"></i> Accept and arrange drop-off</h6>
                                <div class="row g-3">
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" AssociatedControlID="txtDropOffDate" Text="Drop-off date" CssClass="form-label" />
                                        <asp:TextBox ID="txtDropOffDate" runat="server" TextMode="Date" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="rfvDropOffDate" runat="server" ControlToValidate="txtDropOffDate" ValidationGroup="Accept"
                                            ErrorMessage="Please choose a date." CssClass="text-danger small" Display="Dynamic" />
                                    </div>
                                    <div class="col-sm-6">
                                        <asp:Label runat="server" AssociatedControlID="txtDropOffTime" Text="Time" CssClass="form-label" />
                                        <asp:TextBox ID="txtDropOffTime" runat="server" TextMode="Time" CssClass="form-control" />
                                        <asp:RequiredFieldValidator ID="rfvDropOffTime" runat="server" ControlToValidate="txtDropOffTime" ValidationGroup="Accept"
                                            ErrorMessage="Please choose a time." CssClass="text-danger small" Display="Dynamic" />
                                    </div>
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtDropOffPlace" Text="Place" CssClass="form-label" />
                                        <asp:TextBox ID="txtDropOffPlace" runat="server" CssClass="form-control" MaxLength="100" Text="HappyPaws Shelter, Port Louis" />
                                        <asp:RequiredFieldValidator ID="rfvDropOffPlace" runat="server" ControlToValidate="txtDropOffPlace" ValidationGroup="Accept"
                                            ErrorMessage="Please enter the place." CssClass="text-danger small" Display="Dynamic" />
                                    </div>
                                    <div class="col-12">
                                        <asp:Label runat="server" AssociatedControlID="txtInstructions" Text="Instructions for the owner (optional)" CssClass="form-label" />
                                        <asp:TextBox ID="txtInstructions" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control"
                                            placeholder="e.g. Please bring the vaccination card and a favourite toy." />
                                        <asp:RegularExpressionValidator ID="revInstructions" runat="server" ControlToValidate="txtInstructions" ValidationGroup="Accept"
                                            ValidationExpression="^[\s\S]{0,300}$"
                                            ErrorMessage="300 characters or fewer." CssClass="text-danger small" Display="Dynamic" />
                                    </div>
                                    <div class="col-12">

                                        <asp:Label ID="lblDropOffError" runat="server" CssClass="d-block mb-2 text-danger small" EnableViewState="false" />

                                        <asp:Button ID="btnAccept" runat="server" Text="Accept &amp; email owner" CssClass="btn btn-success"
                                            ValidationGroup="Accept" OnClick="btnAccept_Click" />


                                    </div>
                                </div>
                            </div>

                            <!-- Option 2: REJECT -->
                            <div class="border rounded-3 p-4">
                                <h6 class="mb-3 text-danger"><i class="ti ti-x"></i> Reject</h6>
                                <asp:Label runat="server" AssociatedControlID="txtRejectReason" Text="Reason (sent to the owner)" CssClass="form-label" />
                                <asp:TextBox ID="txtRejectReason" runat="server" TextMode="MultiLine" Rows="2" CssClass="form-control" />
                                <asp:RequiredFieldValidator ID="rfvRejectReason" runat="server" ControlToValidate="txtRejectReason" ValidationGroup="Reject"
                                    ErrorMessage="Please give a reason." CssClass="text-danger small" Display="Dynamic" />
                                <asp:RegularExpressionValidator ID="revRejectReason" runat="server" ControlToValidate="txtRejectReason" ValidationGroup="Reject"
                                    ValidationExpression="^[\s\S]{0,300}$"
                                    ErrorMessage="300 characters or fewer." CssClass="text-danger small" Display="Dynamic" />
                                <div class="mt-3">
                                    <asp:Button ID="btnReject" runat="server" Text="Reject &amp; email owner" CssClass="btn btn-outline-danger"
                                        ValidationGroup="Reject" OnClick="btnReject_Click"
                                        OnClientClick="if (Page_ClientValidate('Reject')) { return confirm('Reject this request and email the owner?'); } return false;" />
                                </div>
                            </div>
                        </asp:Panel>

                    </div>
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>