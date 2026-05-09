<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Suporte.aspx.cs" Inherits="CamadaWEB.Suporte" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8"/>
    <meta name="viewport" content="width=device-width, initial-scale=1, maximum-scale=1"/>
    <!--[if lt IE 9]> 
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1">
    <![endif]-->
    <title>SISREPORT</title>
    <meta name="description" content=""/>
    <meta name="author" content="WebThemez"/>
    <!--[if lt IE 9]>
        <script src="http://html5shim.googlecode.com/svn/trunk/html5.js"></script>
    <![endif]-->
    <!--[if lte IE 8]>
		<script type="text/javascript" src="http://explorercanvas.googlecode.com/svn/trunk/excanvas.js"></script>
	<![endif]-->
    <link rel="stylesheet" href="css/bootstrap.min.css" />
    <link href="bootstrap/css/bootstrap.min.css" rel="stylesheet" />
    
    <link rel="stylesheet" href="css/styles.css" />
    <!-- Font Awesome -->
    <link href="font/css/font-awesome.min.css" rel="stylesheet"/>

  
</head>
<body>

    <header class="header">
        <div class="container">
            <nav class="navbar navbar-inverse" role="navigation">
                <div class="navbar-header">
                    <button type="button" id="nav-toggle" class="navbar-toggle" data-toggle="collapse" data-target="#main-nav"><span class="sr-only">Toggle navigation</span> <span class="icon-bar"></span><span class="icon-bar"></span><span class="icon-bar"></span></button>
                    <a href="#" class="navbar-brand scroll-top logo  animated bounceInLeft"><b><i>SISREPORT</i></b></a>
                </div>
                <!--/.navbar-header-->
                <div id="main-nav" class="collapse navbar-collapse">
                    <ul class="nav navbar-nav" id="mainNav">
                        <li class="active" id="firstLink"><a href="#home" class="scroll-link"><h4>Email para Suporte</h4> </a></li>
                        

                    </ul>
                </div>
                <!--/.navbar-collapse-->
            </nav>



            <!--/.navbar-->
        </div>
        <!--/.container-->
    </header>
    <!--/.header-->
    <div id="#top"></div>
    
        

        <section id="contactUs" class="contact-parlex">
            <div class="parlex-back">
                <div class="container">
                    
                    <div class="row mrgn10">

                        <div class="col-sm-7">
                            <form name="formulario" runat="server">
                            <div class="form-group">
                                <label for="name">Nome</label>
                                <asp:TextBox runat="server" ID="txtNome" type="text" class="form-control" name="nome" size="45"/>
                            </div>
                            <div class="form-group">
                                <label for="email">Email</label>
                                <asp:TextBox runat="server" ID="txtEmail" type="text" class="form-control" name="email" size="45"/>
                            </div>

                            <div class="form-group">
                                <label for="email">Assunto</label>
                                <asp:TextBox runat="server" ID="txtAssunto" type="text" class="form-control" name="assunto" size="45"/>
                            </div>

                            <div class="form-group">
                                <label for="comments">Mensagem</label>                               
                                <asp:TextBox runat="server" TextMode="MultiLine" ID="txtMensagem" name="Mensagem" class="form-control" rows="5" cols="60" >CNPJ:
Inscrição Estadual:
Nome do Requerente:
Endereço da Unidade Requerente:
Palavra Chave (Contrato):
Login:
                                </asp:TextBox>
                                
                                <asp:Button ID="btnEmailSenha" class="btn btn-lg btn-primary"  runat="server" Text="Enviar Email" OnClick="btnEmailSenha_Click" />
                            </div>
                                
                            <div class="result"></div>
                                </form>
                        </div>

                        <aside class="col-md-5">

                            <h3>Informações de Contato</h3>

                            <p>
                                Rockline Corporate
                            <br />
                                AV.Juscelino Kubitschek Nº3946, Setor 06
                            <br />
                                Ariquemes, Rondônia
                            </p>

                            <p>
                                Fone: (69) 3536-5678 / 3536-6100
                            <br />
                                Email: suporte@sisreport.com
                            </p>
                            <br />


                        </aside>


                    </div>
                </div>
                <!--/.container-->
            </div>
        </section>

        <section class="copyright">
            <div class="container">
                <div class="row">
                    <div class="col-sm-12 text-center">Copyright 2014 | All Rights Reserved -- Template by <a href="http://webThemez.com">WebThemez.com</a> </div>
                </div>
                <!-- / .row -->
            </div>
        </section>

      

        <!--[if lte IE 8]><script src="//ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script><![endif]-->
        <script src="js/modernizr-latest.js"></script>
        <script src="js/jquery-1.8.2.min.js" type="text/javascript"></script>
        <script src="js/bootstrap.min.js" type="text/javascript"></script>
        <script src="js/jquery.isotope.min.js" type="text/javascript"></script>
        <script src="js/fancybox/jquery.fancybox.pack.js" type="text/javascript"></script>
        <script src="js/jquery.nav.js" type="text/javascript"></script>
        <%--<script src="http://maps.google.com/maps/api/js?sensor=true" type="text/javascript"></script>
        <script src="js/gmaps.js"></script>
        <script src="js/jquery.fittext.js"></script>
        <script src="js/waypoints.js"></script>
        <script src="flexslider/jquery.flexslider.js"></script>
        <script src="js/custom.js" type="text/javascript"></script>
        <script src="js/owl-carousel/owl.carousel.js"></script>--%>
   
</body>
</html>
