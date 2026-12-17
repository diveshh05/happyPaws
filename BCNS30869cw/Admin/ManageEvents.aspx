<%@ Page Title="Events | HappyPaws Admin" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="ManageEvents.aspx.cs" Inherits="BCNS30869cw.Admin.ManageEvents" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%-- Page heading --%>
    <div class="mb-6">
        <h1 class="fs-3 mb-1">Events</h1>
        <p class="mb-0 text-secondary">Post, update or delete the events shown on the website.</p>
    </div>

    <%-- ========== THE FORM ========== --%>
    <div class="card card-lg mb-6">
        <div class="card-body">

            <%-- Green/red message after Insert/Update/Delete --%>
            <asp:Label ID="lblMsg" runat="server" Text="" CssClass="d-block fw-semibold mb-3" />

            <div class="row g-3">
                <%-- ID of the selected event: shown but disabled --%>
                <div class="col-md-2">
                    <asp:Label runat="server" AssociatedControlID="txtEventId" Text="Event ID" CssClass="form-label" />
                    <asp:TextBox ID="txtEventId" runat="server" CssClass="form-control" Enabled="false" />
                </div>

                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtTitle" Text="Title" CssClass="form-label" />
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" MaxLength="100" placeholder="e.g. HappyPaws Adoption Day" />
                    <asp:RequiredFieldValidator ID="rfvTitle" runat="server" ControlToValidate="txtTitle" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="Please enter a title." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="ddlCategory" Text="Category" CssClass="form-label" />
                    <%-- The 5 values allowed by the CHECK constraint on Events.Category --%>
                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                        <asp:ListItem Value="" Text="-- Choose --" />
                        <asp:ListItem Value="Adoption Day" Text="Adoption Day" />
                        <asp:ListItem Value="Fundraiser" Text="Fundraiser" />
                        <asp:ListItem Value="Workshop" Text="Workshop" />
                        <asp:ListItem Value="Volunteering" Text="Volunteering" />
                        <asp:ListItem Value="Other" Text="Other" />
                    </asp:DropDownList>
                    <asp:RequiredFieldValidator ID="rfvCategory" runat="server" ControlToValidate="ddlCategory" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="Please choose a category." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtDate" Text="Date" CssClass="form-label" />
                    <asp:TextBox ID="txtDate" runat="server" TextMode="Date" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvDate" runat="server" ControlToValidate="txtDate" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="Please choose a date." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtStartTime" Text="Start time" CssClass="form-label" />
                    <asp:TextBox ID="txtStartTime" runat="server" TextMode="Time" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvStartTime" runat="server" ControlToValidate="txtStartTime" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="Please enter a start time." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <div class="col-md-4">
                    <asp:Label runat="server" AssociatedControlID="txtEndTime" Text="End time" CssClass="form-label" />
                    <asp:TextBox ID="txtEndTime" runat="server" TextMode="Time" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvEndTime" runat="server" ControlToValidate="txtEndTime" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="Please enter an end time." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                    <%-- Times look like "09:30", so comparing them as text works --%>
                    <asp:CompareValidator ID="cvEndTime" runat="server" ControlToValidate="txtEndTime" ControlToCompare="txtStartTime"
                        Operator="GreaterThan" Type="String" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="End time must be after the start time." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="txtLocation" Text="Location" CssClass="form-label" />
                    <asp:TextBox ID="txtLocation" runat="server" CssClass="form-control" MaxLength="150" placeholder="e.g. Caudan Waterfront, Port Louis" />
                    <asp:RequiredFieldValidator ID="rfvLocation" runat="server" ControlToValidate="txtLocation" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="Please enter a location." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <div class="col-md-6">
                    <asp:Label runat="server" AssociatedControlID="fuPhoto" Text="Photo (JPG or PNG; optional when updating)" CssClass="form-label" />
                    <asp:FileUpload ID="fuPhoto" runat="server" CssClass="form-control" accept=".jpg,.jpeg,.png" />
                    <asp:RegularExpressionValidator ID="revPhoto" runat="server" ControlToValidate="fuPhoto" ValidationGroup="vgEvent"
                        ValidationExpression="^.+\.([jJ][pP][gG]|[jJ][pP][eE][gG]|[pP][nN][gG])$"
                        Text="*" ErrorMessage="Only JPG or PNG images are allowed." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <div class="col-12">
                    <asp:Label runat="server" AssociatedControlID="txtDescription" Text="Short description" CssClass="form-label" />
                    <asp:TextBox ID="txtDescription" runat="server" TextMode="MultiLine" Rows="3" CssClass="form-control" />
                    <asp:RequiredFieldValidator ID="rfvDescription" runat="server" ControlToValidate="txtDescription" ValidationGroup="vgEvent"
                        Text="*" ErrorMessage="Please enter a description." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                    <asp:RegularExpressionValidator ID="revDescription" runat="server" ControlToValidate="txtDescription" ValidationGroup="vgEvent"
                        ValidationExpression="^[\s\S]{0,500}$"
                        Text="*" ErrorMessage="Description must be 500 characters or fewer." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>
            </div>

            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="vgEvent"
                HeaderText="Errors in the form are:" DisplayMode="BulletList"
                ShowSummary="true" ShowMessageBox="true" ForeColor="DarkBlue" CssClass="mt-3" />

            <div class="mt-3 d-flex flex-wrap gap-2">
                <asp:Button ID="btnInsert" runat="server" Text="Insert" ValidationGroup="vgEvent"
                    CssClass="btn btn-primary" OnClick="btnInsert_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" ValidationGroup="vgEvent"
                    CssClass="btn btn-warning" OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CausesValidation="false"
                    CssClass="btn btn-outline-danger" OnClick="btnDelete_Click"
                    OnClientClick="return confirm('Are you sure you want to delete this event?');" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false"
                    CssClass="btn btn-white" OnClick="btnCancel_Click" />
            </div>
        </div>
    </div>

    <%-- ========== THE GRIDVIEW (all events) ========== --%>
    <div class="card card-lg">
        <div class="card-header border-bottom-0">
            <h5 class="mb-0">All events</h5>
        </div>
        <div class="table-responsive">
            <asp:GridView ID="gvs" runat="server" DataKeyNames="EventID" AutoGenerateColumns="false"
                AllowPaging="true" PageSize="5" GridLines="None"
                CssClass="table mb-0 table-centered table-hover"
                OnPageIndexChanging="gvs_PageIndexChanging"
                OnSelectedIndexChanged="gvs_SelectedIndexChanged">
                <SelectedRowStyle CssClass="table-active" />
                <Columns>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Select" Text="Select"
                                CausesValidation="false" CssClass="btn btn-white btn-sm" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%-- Small photo: {0} is replaced by the file name --%>
                    <asp:TemplateField HeaderText="Photo">
                        <ItemTemplate>
                            <asp:Image ID="imgEvent" runat="server" Width="70" Height="50" Style="object-fit:cover;border-radius:6px;"
                                ImageUrl='<%# Eval("PhotoPath", "~/Assets/public/img/happypaws/{0}") %>' />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Title" HeaderText="Title" />
                    <asp:BoundField DataField="Category" HeaderText="Category" />
                    <asp:BoundField DataField="EventDate" HeaderText="Date" DataFormatString="{0:dd MMM yyyy}" />
                    <asp:BoundField DataField="TimeText" HeaderText="Time" />
                    <asp:BoundField DataField="Location" HeaderText="Location" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

</asp:Content><asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
