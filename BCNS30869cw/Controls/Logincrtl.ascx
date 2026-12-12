<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="Logincrtl.ascx.cs" Inherits="BCNS30869cw.Controls.Logincrtl" %>

<div class="form-group col-md-12 mb-3">

    <asp:Label runat="server" AssociatedControlID="txtUsername" Text="Username"/>
    <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control" MaxLength="30"/>
    <asp:RequiredFieldValidator ID="rfvUsername" runat="server" ControlToValidate="txtUsername"
        ErrorMessage="Please enter your username." CssClass="hp-error" Display="Dynamic" SetFocusOnError="true" />
    <asp:RegularExpressionValidator ID="revUsername" runat="server" ControlToValidate="txtUsername"
        ValidationExpression="^[a-zA-Z]{5,30}$"
        ErrorMessage="Username must be 5 to 30 letters." Text="Incorrect" CssClass="hp-error" Display="Dynamic" SetFocusOnError="true" />

</div>

<div class="form-group col-md-12 mb-3">

    <asp:Label runat="server" AssociatedControlID="txtPassword" Text="Password" />
    <asp:TextBox ID="txtPassword" runat="server" TextMode="Password" CssClass="form-control" MaxLength="100" />
    <asp:RequiredFieldValidator ID="rfvPassword" runat="server" ControlToValidate="txtPassword"
        ErrorMessage="Please enter your password." Text="Required" CssClass="hp-error" Display="Dynamic" SetFocusOnError="true" />

</div>

<div class="col-md-12 mb-4">
    <asp:CheckBox ID="chkremem" runat="server" Text="Remember me on this device" CssClass="hp-remember" />
</div>