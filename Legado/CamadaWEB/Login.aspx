<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="CamadaWEB.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SISRÉPORT</title>
    <link href="bootstrap/css/bootstrap.css" rel="stylesheet" />
    <link href="bootstrap/css/bootstrap-theme.css" rel="stylesheet" />
    <link href="font/css/font-awesome.css" rel="stylesheet" />
    <script src="bootstrap/js/bootstrap.js"></script>
    <script src="http://mymaplist.com/js/vendor/TweenLite.min.js"></script>
    <link media="all" type="text/css" rel="stylesheet" href="http://bootsnipp.com/css/fullscreen.css">
    <script src="js/jquery-1.8.2.min.js"></script>
    <script>
        $(document).ready(function () {
            $(document).mousemove(function (e) {
                TweenLite.to($('body'),
                   .5,
                   {
                       css:
                         {
                             backgroundPosition: "" + parseInt(event.pageX / 8) + "px " + parseInt(event.pageY / '12') + "px, " + parseInt(event.pageX / '15') + "px " + parseInt(event.pageY / '15') + "px, " + parseInt(event.pageX / '30') + "px " + parseInt(event.pageY / '30') + "px"
                         }
                   });
            });
        });
    </script>
    <style>
        body
        {
            background: url(http://mymaplist.com/img/parallax/back.png);
            background-color: #444;
            background: url(http://mymaplist.com/img/parallax/pinlayer2.png),url(http://mymaplist.com/img/parallax/pinlayer1.png),url(http://mymaplist.com/img/parallax/back.png);
        }

        .vertical-offset-100
        {
            padding-top: 100px;
        }
    </style>

</head>
<body>

    <div class="container">
        
        <div class="row vertical-offset-100">
            <div class="col-md-4 col-md-offset-4">
                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h3 class="panel-title">APLICAÇÃO EM DESENVOLVIMENTO</h3>
                    </div>
                    <div class="panel-body">
                        <form accept-charset="UTF-8" role="form" runat="server">
                            <fieldset>
                                <legend></legend>
                                <div class="form-group">
                                    <asp:TextBox ID="txtLogin" class="form-control" placeholder="Login" name="email" runat="server"></asp:TextBox>
                                </div>
                                <div class="form-group">
                                    <asp:TextBox ID="txtSenha" class="form-control" placeholder="Password" name="password" type="password" runat="server"></asp:TextBox>

                                </div>
                                <div class="checkbox">
                                    <label>
                                        <input name="remember" type="checkbox" value="Remember Me">
                                        Lembrar
                                    </label>
                                </div>
                                <asp:Button ID="btnLogin" class="btn btn-lg btn-success btn-block" runat="server" Text="Logar" OnClick="btnLogin_Click" />
                            </fieldset>
                        </form>
                    </div>
                </div>
            </div>
        </div>

        <div class="row vertical-offset-70">
            <div class="col-md-4 col-md-offset-4">
                <div class="panel panel-info">
                    <div class="panel-heading text-center">
                        <h4 class="panel-title">EM BREVE SISRÉPORT</h4>
                    </div>
                    <div class="panel-body alert alert-success"">
                        <div class="col-md-4 col-md-offset-4">                              
                            <i class="fa fa fa-cog fa-spin fa-5x "></i>
                         </div>
                    </div>
                    <div class="panel panel-info panel-footer text-center"><a href="www.sisreport.com">www.sisreport.com</a></div>
                </div>
            </div>
        </div>
    </div>

</body>
</html>
