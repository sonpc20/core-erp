<%@ Page Language="C#" AutoEventWireup="true" EnableEventValidation="false" CodeBehind="Login.aspx.cs" Inherits="Core.Sites.Apps.Login" %>
<%@ Register Src="~/Web/Controls/ResourcesFooter.ascx" TagName="ResourcesFooter" TagPrefix="web" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
        <title><%= PortalContext.GlobalConfig.Config.PageLoginConfig.LoginTitle %></title>
        <meta charset="UTF-8" />
        <meta name="viewport" content="width=device-width, initial-scale=1.0, user-scalable=no, minimum-scale=1.0, maximum-scale=1.0" />
        <meta name="robots" content="noindex, nofollow" />
        <link rel="shortcut icon" runat="server" id="linkShortcut" />
        <asp:PlaceHolder runat="server" ID="plcHeaderLogin"></asp:PlaceHolder>

        <link rel="stylesheet" href="/Web/Resources/es/dist/material.css" />        
        <meta name="author" content="Syncfusion" />
        
        <script src="/Web/Resources/material/vendor/js/helpers.js"></script>        
        <script src="/Web/Resources/material/vendor/js/config.js"></script>
    </head>
    <body class='e-view ej2-new' aria-busy="true">
        <form id="form1" runat="server" autocomplete="off">
            <input id="username" style="display:none" type="text" name="fakeusernameremembered" />
            <input id="password" style="display:none" type="password" name="fakepasswordremembered" />        

            <asp:PlaceHolder runat="server" ID="plc"></asp:PlaceHolder>

        </form>
        <script src="/Web/Resources/material/vendor/libs/jquery/jquery.js"></script>
        <script src="/Services/JsLabel.aspx?lang=<%= PortalContext.Language %>"></script>
        <script src='https://cdnjs.cloudflare.com/ajax/libs/bluebird/3.3.5/bluebird.min.js' type="text/javascript"></script>
        <script src="/Web/Resources/es/dist/ej2.min.js" type="text/javascript"></script>
        <script src="/Web/Resources/Scripts/Core.js" type="text/javascript"></script>
        <script>
            ej.base.registerLicense('Ngo9BigBOggjHTQxAR8/V1NNaF5cXmBCf1FpRmJGdld5fUVHYVZUTXxaS00DNHVRdkdmWXpdcXRRRGRdWUN1WkZWYUA=');
            ej.base.enableRipple(window.ripple)
        </script>
        <script>
            document.addEventListener("DOMContentLoaded", function ()
            {
                var userNameInput = document.querySelector("[name=RealUserName]");
                var passwordInput = document.querySelector("[name=RealPassword]");

                // Hàm hỗ trợ phát hiện phím Enter
                function onEnter(inputElement, callback)
                {
                    inputElement.addEventListener("keydown", function (event) { if (event.key === "Enter") callback(); });
                }

                // Gắn sự kiện Enter cho input username
                onEnter(userNameInput, function ()
                {
                    if (userNameInput.value.trim() !== "")
                        passwordInput.focus();
                });

                // Gắn sự kiện Enter cho input password
                onEnter(passwordInput, function () { document.querySelector('input[type="submit"]').click(); });
            });
        </script>
        <script type="text/javascript">Core.receiverMessage(<%= ResponseMessage.Current.ToJson() %>);</script>
    </body>
</html>
