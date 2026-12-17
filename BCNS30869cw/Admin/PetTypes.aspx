<%@ Page Title="Pet Types | HappyPaws Admin" Language="C#" MasterPageFile="~/Admin/AdminMaster.Master" AutoEventWireup="true" CodeBehind="PetTypes.aspx.cs" Inherits="BCNS30869cw.Admin.PetTypes" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

    <%-- Page heading --%>
    <div class="mb-6">
        <h1 class="fs-3 mb-1">Pet Types</h1>
        <p class="mb-0 text-secondary">Add, update or delete the types of pets HappyPaws accepts.</p>
    </div>

    <%-- ========== THE FORM (like the lecturer's dashboard table) ========== --%>
    <div class="card card-lg mb-6">
        <div class="card-body">

            <%-- Green/red message after Insert/Update/Delete --%>
            <asp:Label ID="lblMsg" runat="server" Text="" CssClass="d-block fw-semibold mb-3" />

            <div class="row g-3">
                <%-- ID of the selected type: shown but disabled (the admin can't type in it) --%>
                <div class="col-md-2">
                    <asp:Label ID="lblTypeId" runat="server" Text="Pet Type ID" CssClass="form-label" AssociatedControlID="txtPetTypeId" />
                    <asp:TextBox ID="txtPetTypeId" runat="server" CssClass="form-control" Enabled="false" />
                </div>

                <%-- Name: required, 2–30 letters --%>
                <div class="col-md-4">
                    <asp:Label ID="lblTypeName" runat="server" Text="Pet Type Name" CssClass="form-label" AssociatedControlID="txtTypeName" />
                    <asp:TextBox ID="txtTypeName" runat="server" CssClass="form-control" MaxLength="30" placeholder="e.g. Hamster" />
                    <asp:RequiredFieldValidator ID="rfvTypeName" runat="server" ControlToValidate="txtTypeName" ValidationGroup="vgAdd"
                        Text="*" ErrorMessage="Please enter a pet type name." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                    <asp:RegularExpressionValidator ID="revTypeName" runat="server" ControlToValidate="txtTypeName" ValidationGroup="vgAdd"
                        ValidationExpression="^[A-Za-z\s\-]{2,30}$"
                        Text="*" ErrorMessage="Name must be 2 to 30 letters, spaces or hyphens." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>

                <%-- Description: optional, max 200 characters --%>
                <div class="col-md-6">
                    <asp:Label ID="lblDesc" runat="server" Text="Description (optional)" CssClass="form-label" AssociatedControlID="txtDescription" />
                    <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" MaxLength="200" placeholder="e.g. Small rodents that live in pairs" />
                    <asp:RegularExpressionValidator ID="revDescription" runat="server" ControlToValidate="txtDescription" ValidationGroup="vgAdd"
                        ValidationExpression="^[\s\S]{0,200}$"
                        Text="*" ErrorMessage="Description must be 200 characters or fewer." ForeColor="Red" Display="Dynamic" SetFocusOnError="true" />
                </div>
            </div>

            <%-- Error list + pop-up for the vgAdd group --%>
            <asp:ValidationSummary ID="ValidationSummary1" runat="server" ValidationGroup="vgAdd"
                HeaderText="Errors in the form are:" DisplayMode="BulletList"
                ShowSummary="true" ShowMessageBox="true" ForeColor="DarkBlue" CssClass="mt-3" />

            <%-- The four buttons (same as the lecturer's) --%>
            <div class="mt-3 d-flex flex-wrap gap-2">
                <asp:Button ID="btnInsert" runat="server" Text="Insert" ValidationGroup="vgAdd"
                    CssClass="btn btn-primary" OnClick="btnInsert_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" ValidationGroup="vgAdd"
                    CssClass="btn btn-warning" OnClick="btnUpdate_Click" />
                <%-- confirm() asks "Are you sure?" in the browser; Cancel stops the delete --%>
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CausesValidation="false"
                    CssClass="btn btn-outline-danger" OnClick="btnDelete_Click"
                    OnClientClick="return confirm('Are you sure you want to delete this pet type?');" />
                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="false"
                    CssClass="btn btn-white" OnClick="btnCancel_Click" />
            </div>
        </div>
    </div>

    <%-- ========== THE GRIDVIEW (list of pet types) ========== --%>
    <div class="card card-lg">
        <div class="card-header border-bottom-0">
            <h5 class="mb-0">All pet types</h5>
        </div>
        <div class="table-responsive">
            <%-- DataKeyNames = the primary key of each row (hidden, read in SelectedIndexChanged) --%>
            <asp:GridView ID="gvs" runat="server" DataKeyNames="PetTypeID" AutoGenerateColumns="false"
                AllowPaging="true" PageSize="5" GridLines="None"
                CssClass="table mb-0 table-centered table-hover"
                OnPageIndexChanging="gvs_PageIndexChanging"
                OnSelectedIndexChanged="gvs_SelectedIndexChanged">
                <SelectedRowStyle CssClass="table-active" />
                <Columns>
                    <%-- Select button: CommandName="Select" fires SelectedIndexChanged --%>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <asp:LinkButton ID="lbtnSelect" runat="server" CommandName="Select" Text="Select"
                                CausesValidation="false" CssClass="btn btn-white btn-sm" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <%-- Name inside a Label so the code can read it with FindControl --%>
                    <asp:TemplateField HeaderText="Pet Type">
                        <ItemTemplate>
                            <asp:Label ID="lblPetTypeName" runat="server" Text='<%#Eval("TypeName")%>' CssClass="fw-semibold" />
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:BoundField DataField="Description" HeaderText="Description" />
                    <asp:BoundField DataField="PetCount" HeaderText="Pets" />
                </Columns>
            </asp:GridView>
        </div>
    </div>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="scripts" runat="server">
</asp:Content>
