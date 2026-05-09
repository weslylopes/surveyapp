<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LoginPesquisa.aspx.cs" Inherits="CamadaWEB.APP.LoginPesquisa" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SISREPORT</title>
    <meta charset="utf-8" />
    <!-- Bootstrap Core CSS -->
    <link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    <script src="js/jquery-2.1.1.min.js"></script>
    <script src="bootstrap/js/bootstrap.min.js"></script>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <style type="text/css">
        body {
            /*background: url('http://farm3.staticflickr.com/2832/12303719364_c25cecdc28_b.jpg') fixed;*/
            background: url(images/background.jpg) fixed;
            background-size: cover;
            padding: 0;
            margin: 0;
        }

        .wrap {
            width: 100%;
            height: 100%;
            min-height: 100%;
            position: absolute;
            top: 0;
            left: 0;
            z-index: 99;
        }

        p.form-title {
            font-family: 'Open Sans', sans-serif;
            font-size: 20px;
            font-weight: 600;
            text-align: center;
            color: #FFFFFF;
            margin-top: 5%;
            text-transform: uppercase;
            letter-spacing: 4px;
        }

        form {
            width: 250px;
            margin: 0 auto;
        }

            form.login input[type="text"], form.login input[type="password"] {
                width: 100%;
                margin: 0;
                padding: 5px 10px;
                background: 0;
                border: 0;
                border-bottom: 1px solid #FFFFFF;
                outline: 0;
                font-style: italic;
                font-size: 12px;
                font-weight: 400;
                letter-spacing: 1px;
                margin-bottom: 5px;
                color: #FFFFFF;
                outline: 0;
            }

            form.login input[type="submit"] {
                width: 100%;
                font-size: 14px;
                text-transform: uppercase;
                font-weight: 500;
                margin-top: 16px;
                outline: 0;
                cursor: pointer;
                letter-spacing: 1px;
            }

                form.login input[type="submit"]:hover {
                    transition: background-color 0.5s ease;
                }

            form.login .remember-forgot {
                float: left;
                width: 100%;
                margin: 10px 0 0 0;
            }

            form.login .forgot-pass-content {
                min-height: 20px;
                margin-top: 10px;
                margin-bottom: 10px;
            }

            form.login label, form.login a {
                font-size: 12px;
                font-weight: 400;
                color: #FFFFFF;
            }

            form.login a {
                transition: color 0.5s ease;
            }

                form.login a:hover {
                    color: #2ecc71;
                }

        .pr-wrap {
            width: 100%;
            height: 100%;
            min-height: 100%;
            position: absolute;
            top: 0;
            left: 0;
            z-index: 999;
            display: none;
        }

        .show-pass-reset {
            display: block !important;
        }

        .pass-reset {
            margin: 0 auto;
            width: 250px;
            position: relative;
            margin-top: 22%;
            z-index: 999;
            background: #FFFFFF;
            padding: 20px 15px;
        }

            .pass-reset label {
                font-size: 12px;
                font-weight: 400;
                margin-bottom: 15px;
            }

            .pass-reset input[type="email"] {
                width: 100%;
                margin: 5px 0 0 0;
                padding: 5px 10px;
                background: 0;
                border: 0;
                border-bottom: 1px solid #000000;
                outline: 0;
                font-style: italic;
                font-size: 12px;
                font-weight: 400;
                letter-spacing: 1px;
                margin-bottom: 5px;
                color: #000000;
                outline: 0;
            }

            .pass-reset input[type="submit"] {
                width: 100%;
                border: 0;
                font-size: 14px;
                text-transform: uppercase;
                font-weight: 500;
                margin-top: 10px;
                outline: 0;
                cursor: pointer;
                letter-spacing: 1px;
            }

                .pass-reset input[type="submit"]:hover {
                    transition: background-color 0.5s ease;
                }

        .posted-by {
            position: absolute;
            bottom: 26px;
            margin: 0 auto;
            color: #FFF;
            background-color: rgba(0, 0, 0, 0.66);
            padding: 10px;
            left: 45%;
        }
    </style>

    <script type="text/javascript">
        function alertBootstrap() {
            $("#divAlertBootstrap").slideDown(500).delay(4000).slideUp(500);
        };
    </script>


</head>
<body>

    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <div class="pr-wrap">
                    <div class="pass-reset">
                        <label>
                            Enter the email you signed up with</label>
                        <input type="email" placeholder="Email" />
                        <input type="submit" value="Submit" class="pass-reset-submit btn btn-success btn-sm" />
                    </div>
                </div>
                <div class="wrap">
                    <p class="form-title">
                        LOGIN
                    </p>
                    <form class="login" runat="server">

                        <asp:TextBox ID="txtLogin" placeholder="Nome de Login" name="email" runat="server"></asp:TextBox>

                        <asp:TextBox ID="txtSenha" placeholder="Senha" name="password" type="password" runat="server"></asp:TextBox>

                        <asp:Button ID="btnLogin" class="btn btn-success btn-sm" runat="server" Text="Entrar" OnClick="btnLogin_Click" />
                        <asp:Label ID="txtIdFilial" runat="server" Visible="false" />
                        <asp:Label ID="txtIdMatriz" runat="server" Visible="false" />

                        <%--<div class="remember-forgot">
                            <div class="row">
                                <div class="col-md-6">
                                    <div class="checkbox">
                                        <label>
                                            <input type="checkbox" />
                                            Remember Me
                               
                                        </label>
                                    </div>
                                </div>
                                <div class="col-md-6 forgot-pass-content">
                                    <a href="javascription:void(0)" class="forgot-pass">Forgot Password</a>
                                </div>
                            </div>
                        </div>--%>
                    </form>
                </div>
            </div>
        </div>
        <div class="posted-by hidden-xs"><a href="http://www.sisreport.com">WWW.SISREPORT.COM.BR</a></div>
    </div>

    <script type="text/javascript">
        $(document).ready(function () {
            $('.forgot-pass').click(function (event) {
                $(".pr-wrap").toggleClass("show-pass-reset");
            });

            $('.pass-reset-submit').click(function (event) {
                $(".pr-wrap").removeClass("show-pass-reset");
            });
        });
    </script>













    <%-- <div class="section">
      <div class="container">
        <div class="row">
          <div class="col-md-12">
            <form role="form" id="form1" runat="server">

                <div class="row">
                    <div class="col-md-4 col-sm-4 hidden-xs"></div>
                    
                    <div class="col-md-4 col-sm-4" >
                        <h3 class="text-center text-success" style="FONT-WEIGHT: 600;">LOGIN</h3>
                    </div>
                    <div class="col-md-4 col-sm-4 hidden-xs"></div>
                </div>

                <div class="row">
                    <div class="col-md-4 col-sm-4 hidden-xs"></div>
                    <div class="col-md-4 col-sm-4 ">
                        <div class="form-group">
                        <label class="control-label" style="color:white;" for="exampleInputEmail1">Login</label>
                          <asp:TextBox ID="txtLogin" class="form-control" placeholder="Nome de Login" name="email" runat="server"></asp:TextBox>
                      </div>
                    </div>
                    <div class="col-md-4 col-sm-4 hidden-xs"></div>
                </div>
                
                <div class="row">
                        <div class="col-md-4 col-sm-4 hidden-xs"></div>
                        <div class="col-md-4 col-sm-4 ">
                          <div class="form-group">
                            <label class="control-label" style="color:white;" for="exampleInputPassword1">Senha</label>
                              <asp:TextBox ID="txtSenha" class="form-control" placeholder="Password" name="password" type="password" runat="server"></asp:TextBox>
                          </div>
                        </div>
                        <div class="col-md-4 col-sm-4 hidden-xs"></div>
                    </div>

                <div class="row">
                    <div class="col-md-4 col-sm-4 hidden-xs"></div>
                    <div class="col-md-4 col-sm-4">
                  
                        <asp:Button ID="btnLogin" class="btn btn-block btn-lg btn-success" runat="server" Text="Entrar" OnClick="btnLogin_Click" />
                                    <asp:Label ID="txtIdFilial" runat="server" Visible="false" />
                                    <asp:Label ID="txtIdMatriz" runat="server"  Visible="false" />
                    </div>
                    <div class="col-md-4 col-sm-4 hidden-xs"></div>
                  </div>
            </form>
          </div>
        </div>
      </div>
    </div>--%>















    <%-- <form id="form1" runat="server">
    <div class="row vertical-offset-100">
            <div class="col-md-4 col-xs-8 col-sm-4  col-md-offset-4 col-xs-offset-2 col-sm-offset-4"  style=" margin-top: 3%">
                <div class="panel panel-default">
                    <div class="panel-heading">
                        <h3 class="panel-title">APLICAÇÃO DE PESQUISA</h3>
                    </div>
                    <div class="panel-body">
                        <div>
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
                                        <input name="remember" type="checkbox" value="Remember Me"/>
                                        Lembrar
                                    </label>
                                </div>
                                <asp:Button ID="btnLogin" class="btn btn-lg btn-success btn-block" runat="server" Text="Logar" OnClick="btnLogin_Click" />
                                <asp:Label ID="txtIdFilial" runat="server" Visible="false" />
                                <asp:Label ID="txtIdMatriz" runat="server"  Visible="false" />
                            </fieldset>
                        </div>
                    </div>
                </div>
            </div>
        </div>--%>
    <!-- Start Copyright Section -->
    <%--<div class="copyright text-center navbar-fixed-bottom">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <div><a href="http://sisreport.com" target="_blank">SISRÉPORT</a> - Design & Desenvolvimento - <a href="https://sisreport.com" target="_blank">ADS VIEIRA</a>  </div>
                </div>
            </div>
        </div>
    </div>
    </form>--%>
</body>
</html>
