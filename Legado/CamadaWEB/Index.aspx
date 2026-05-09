<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Index.aspx.cs" Inherits="CamadaWEB.Index" %>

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
    <link rel="stylesheet" type="text/css" href="css/isotope.css" media="screen" />
    <link rel="stylesheet" href="js/fancybox/jquery.fancybox.css" type="text/css" media="screen" />
    <link href="css/animate.css" rel="stylesheet" media="screen"/>
    <link href="flexslider/flexslider.css" rel="stylesheet" />
    <link href="js/owl-carousel/owl.carousel.css" rel="stylesheet"/>
    <link rel="stylesheet" href="css/styles.css" />
    <!-- Font Awesome -->
    <link href="font/css/font-awesome.min.css" rel="stylesheet"/>

    <%--<script>
        function abrir(URL) {

            var width = 150;
            var height = 250;

            var left = 99;
            var top = 99;

            window.open(URL, 'janela', 'width=' + width + ', height=' + height + ', top=' + top + ', left=' + left + ', scrollbars=yes, status=no, toolbar=no, location=no, directories=no, menubar=no, resizable=no, fullscreen=no');

        }
</script>--%>
</head>
<body>

    <!-- Piwik -->
        <script type="text/javascript">
          var _paq = _paq || [];
          _paq.push(['trackPageView']);
          _paq.push(['enableLinkTracking']);
          (function() {
            var u="http://cluster-piwik.locaweb.com.br/";
            _paq.push(['setTrackerUrl', u+'piwik.php']);
            _paq.push(['setSiteId', 2386]);
            var d=document, g=d.createElement('script'), s=d.getElementsByTagName('script')[0];
            g.type='text/javascript'; g.async=true; g.defer=true; g.src=u+'piwik.js'; s.parentNode.insertBefore(g,s);
          })();
        </script>
    <!-- End Piwik Code -->

    <header class="header">
        <div class="container">
            <nav class="navbar navbar-inverse" role="navigation">
                <div class="navbar-header">
                    <button type="button" id="nav-toggle" class="navbar-toggle" data-toggle="collapse" data-target="#main-nav"><span class="sr-only">Toggle navigation</span> <span class="icon-bar"></span><span class="icon-bar"></span><span class="icon-bar"></span></button>
                    <a href="#" class="navbar-brand scroll-top logo  animated bounceInLeft" style="padding-top:0px !important"><b>
                        <img src="images/sis.png" alt="" style="width: 15%;" /><i>SISREPORT</i></b></a>
                </div>
                <!--/.navbar-header-->
                <div id="main-nav" class="collapse navbar-collapse">
                    <ul class="nav navbar-nav" id="mainNav">
                        <li class="active" id="firstLink"><a href="#home" class="scroll-link">Início</a></li>
                        <li><a href="#services" class="scroll-link">Serviços</a></li>
                        <li><a href="#aboutUs" class="scroll-link">Sobre nós</a></li>
                        <li><a href="#team" class="scroll-link">Equipe</a></li>
                        <li><a href="#work" class="scroll-link">Galeria</a></li>                        
                        <li><a href="#contactUs" class="scroll-link">Contate-nos</a></li>
                        <li><a class="scroll-link" href="#signup" data-toggle="modal" data-target=".bs-modal-sm">Login</a></li>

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
    <form runat="server" defaultbutton="btnLogin">
        <section id="home">
            <div class="banner-container">
                <!-- Slider -->
                <div id="main-slider" class="flexslider">
                    <ul class="slides">
                        <li>
                            <img src="images/slides/1.jpg" alt="" />
                            <div class="flex-caption">
                                <h3>MELHOR DESEMPENHO PROFISSIONAL</h3>
                                <p>Desperte o desempenho profissinal em seus funcionários.</p>
                            </div>
                        </li>
                        <li>
                            <img src="images/slides/2.jpg" alt="" />
                            <div class="flex-caption">
                                <h3>FÁCIL ACESSO</h3>
                                <p>Não importa onde ou quando, acesse os resultados em qualquer dispositivo com acesso a web.</p>
                            </div>
                        </li>
                        <li>
                            <img src="images/slides/3.jpg" alt="" />
                            <div class="flex-caption">
                                <h3>GESTÃO DE RH INTELIGENTE</h3>
                                <p>Saiba como seus cliente estão sendo atendidos.</p>
                            </div>
                        </li>
                    </ul>
                </div>
                <!-- end slider -->
            </div>
            <div class="container hero-text2">
                <h3>Lorem ipsum dolor sit amet, ea eum labitur scsstie percipitoleat<br />
                    fabulas complectitur deterruisset at pro</h3>
            </div>
        </section>

        <section id="services" class="page-section colord">
            <div class="container">
                <div class="row">
                    <!-- item -->
                    <div class="col-md-3 text-center">
                        <i class="circle">
                            <img src="images/1.png" alt="" /></i>
                        <h3>Profissional</h3>
                        <p>Obtenha o melhor resultado de sua equipe, buscando a excelência no atendimento, um ótimo atendimento é o diferencial em relação à concorrência.</p>
                    </div>
                    <!-- end: -->

                    <!-- item -->
                    <div class="col-md-3 text-center">
                        <i class="circle">
                            <img src="images/2.png" alt="" /></i>
                        <h3>Projeto</h3>
                        <p>O projeto foi desenvolvido no intuito de oferecer uma ferramenta simples e consistente para que os clientes possam avaliar e expressarem suas satisfações através do voto, elegendo o nível de qualidade da empresa, bem como: humor, desempenho e afinidade de cada atendente. </p>
                    </div>
                    <!-- end: -->

                    <!-- item -->
                    <div class="col-md-3 text-center">
                        <i class="circle">
                            <img src="images/3.png" alt="" /></i>
                        <h3>Marketing</h3>
                        <p>Entre os conhecimentos mais importantes desta área de avaliação, a integração dos clientes com os colaboradores são conceitos relevantes e estes irão mostrar e fazê-lo entender o que seus clientes pensam da sua empresa. </p>
                    </div>
                    <!-- end: -->

                    <!-- item -->
                    <div class="col-md-3 text-center">
                        <i class="circle">
                            <img src="images/4.png" alt="" /></i>
                        <h3>Global IT</h3>
                        <p>Pessoas capacitadas no desenvolvimento de software e suporte em várias plataformas, Web, Mobile e Desktop. </p>
                    </div>
                    <!-- end:-->
                </div>
                
            </div>
            <!--/.container-->
        </section>
        <section id="video">
            <div class="container">
                <div class="heading text-center">
                    <!-- Heading -->
                    <h3>Sistema Responsivo</h3>
                    <p>A interface gráfica e a usabilidade de um sistema estão diretamente relacionadas a percepção de qualidade do produto pelo cliente.</p>
                </div>
                <div class="row">
                    <div class="col-md-6  col-sm-6 col-xs-12">
                        <div class="embed-responsive embed-responsive-16by9">
                            <iframe class="embed-responsive-item" width="560" height="315" src="http://www.youtube.com/embed/BjCiFCLBhhA?&rel=0&showinfo=0&color=white" frameborder="0" allowfullscreen></iframe>
                        </div>
                    </div>
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <div>
                            <img src="images/557892dcbea38.png" alt="" />
                        </div>
                    </div>
                </div>
            </div>

        </section>
        <section id="aboutUs">
            <div class="container">
                <div class="heading text-center">
                    <!-- Heading -->
                    <h2>Objetivo</h2>
                    <p>O Sisreport é um sistema elaborado com a finalidade de avaliar o desempenho e o atendimento de casa profissional, elevando a excelência no atendimento da empresa.</p>
                </div>
                <div class="row feature design">
                    <div class="area1 columns right">
                        <h2>Sobre Nós</h2>
                        <p>
                            ADS VIEIRA é uma empresa conceituada em desenvolvimento e suporte em software de avaliação e desempenho profissional e prestador de serviço em sistema de gestão empresarial. 
                        </p>
                        <p>
                            Desde 2013 que ADS VIEIRA vem prestando serviços no estado de RO como prospecções, vendas, implantações e suporte técnico para empresa TGA SISTAMAS que fica localizada na Cidade de Tangará Da Serra MT.
                        </p>
                        <p>
                            Nossos objetivos são oferecer serviços de qualidade para todos, com transparência e ética culminando com a responsabilidade de um grande fornecedor, garantindo a satisfação dos nossos clientes. 
                        </p>
                        
                    </div>
                    <div class="area2 columns feature-media left">
                        <img src="images/feature-img-1.png" alt="" width="100%"/>
                    </div>
                </div>
                <div class="row dataTxt">
                    <div class="col-md-4 col-sm-6">
                        <h4>Pesquisa WEB</h4>
                        <p>Sisreport proporciona pesquisa via Browser sem a nescecidade de aparelhos mobile.</p>
                        <p>A avaliação ou pesquisa pode ser realizada na internet apenas definindo um login específico para a pesquisa de sua empresa, basta entrar com o login em WWW.SISREPORT.COM.BR e pronto.</p>

                        <br/>
                    </div>

                    <div class="col-md-4 col-sm-6">
                        <h4>Dispositivos Mobile</h4>
                        <p>Sisreport possui um aplicativo específico para mobilidade das pesquisas e avaliações.</p>
                        <p>O aplicativo permitirá baixar as configurações de cada empresa individualmente, possibilitando realizar o uso sem conexão com a internet, armazenado os dados no própio aparelho, assim que obtiver conexão com a internet, automaticamente exportará as informaçoes para o servidor.</p>
                        <p>Baixa o aplicativo e realize a leitura do QRCode com as configurações da empresa.</p>
                        <a href="#">
                            <asp:HyperLink ID="lnkDowloadApk" class="btn" runat="server" NavigateUrl="~/mobile/android/Sisreport.apk">Baixar App Android</asp:HyperLink>
                        </a>
                        <br/>
                    </div>

                    <div class="col-md-4 col-sm-6">

                        <h4>Recursos Adicionais</h4>
                        <p>Precisa de um recurso adicional nas pesquisas ou avaliações?</p>                        
                        <ul class="listArrow">                            
                            <li>Cadastros rápidos;</li>
                            <li>Promoções;</li>
                            <li>Bonificações;</li>
                            <li>Prémios;</li>
                            <li>Newsletters.</li>
                        </ul>
                        <p>Fale Conosco. Estaremos prontos para atendê-lo!</p>
                    </div>

                    

                </div>
            </div>
        </section>

        <%--<section id="team" class="page-section">
            <div class="container">
                <div class="heading text-center">
                    <!-- Heading -->
                    <h2>Equipe</h2>
                    <p>Nossa equipe é sua equipe! Contamos com profissionais altamente qualificados e comprometidos com o sucesso da sua empresa.</p>
                </div>
                <!-- Team Member's Details -->
                <div class="team-content">
                    <div class="row">
                        <div class="col-md-3 col-sm-6 col-xs-6">
                            <!-- Team Member -->
                            <div class="team-member pDark">
                                <!-- Image Hover Block -->
                                <div class="member-img">
                                    <!-- Image  -->
                                    <img class="img-responsive" src="images/photo-1.jpg" alt=""/>
                                </div>
                                <!-- Member Details -->
                                <h4>John Doe</h4>
                                <!-- Designation -->
                                <span class="pos">CEO</span>
                                <div class="team-socials"><a href="#"><i class="fa fa-facebook"></i></a><a href="#"><i class="fa fa-google-plus"></i></a><a href="#"><i class="fa fa-twitter"></i></a></div>
                            </div>
                        </div>
                        <div class="col-md-3 col-sm-6 col-xs-6">
                            <!-- Team Member -->
                            <div class="team-member pDark">
                                <!-- Image Hover Block -->
                                <div class="member-img">
                                    <!-- Image  -->
                                    <img class="img-responsive" src="images/photo-2.jpg" alt=""/>
                                </div>
                                <!-- Member Details -->
                                <h4>Larry Doe</h4>
                                <!-- Designation -->
                                <span class="pos">Art Director</span>
                                <div class="team-socials"><a href="#"><i class="fa fa-facebook"></i></a><a href="#"><i class="fa fa-google-plus"></i></a></div>
                            </div>
                        </div>
                        <div class="col-md-3 col-sm-6 col-xs-6">
                            <!-- Team Member -->
                            <div class="team-member pDark">
                                <!-- Image Hover Block -->
                                <div class="member-img">
                                    <!-- Image  -->
                                    <img class="img-responsive" src="images/photo-3.jpg" alt=""/>
                                </div>
                                <!-- Member Details -->
                                <h4>Ranith Kays</h4>
                                <!-- Designation -->
                                <span class="pos">Manager</span>
                                <div class="team-socials"><a href="#"><i class="fa fa-facebook"></i></a><a href="#"><i class="fa fa-google-plus"></i></a><a href="#"><i class="fa fa-twitter"></i></a></div>
                            </div>
                        </div>
                        <div class="col-md-3 col-sm-6 col-xs-6">
                            <!-- Team Member -->
                            <div class="team-member pDark">
                                <!-- Image Hover Block -->
                                <div class="member-img">
                                    <!-- Image  -->
                                    <img class="img-responsive" src="images/photo-4.jpg" alt=""/>
                                </div>
                                <!-- Member Details -->
                                <h4>Joan Ray</h4>
                                <!-- Designation -->
                                <span class="pos">Creative</span>
                                <div class="team-socials"><a href="#"><i class="fa fa-facebook"></i></a><a href="#"><i class="fa fa-google-plus"></i></a><a href="#"><i class="fa fa-twitter"></i></a></div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            <!--/.container-->
        </section>

        <section id="work" class="page-section page">
            <div class="container text-center">
                <div class="heading">
                    <h2>Our Works</h2>
                    <p>Lorem ipsum dolor sit amet, consectetur adipisicing elit. Culpa, alias enim placeat earum quos ab.</p>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <div id="portfolio">
                            <ul class="filters list-inline">
                                <li><a class="active" data-filter="*" href="#">All</a> </li>
                                <li><a data-filter=".photography" href="#">Design</a> </li>
                                <li><a data-filter=".branding" href="#">Development</a> </li>
                                <li><a data-filter=".web" href="#">Marketing</a> </li>
                            </ul>
                            <ul class="items list-unstyled clearfix animated fadeInRight showing" data-animation="fadeInRight" style="position: relative; height: 438px;">
                                <li class="item branding" style="position: absolute; left: 0px; top: 0px;"><a href="images/work/1.jpg" class="fancybox">
                                    <img src="images/work/1.jpg" alt=""/>
                                    <div class="overlay"><span>Etiam porta</span> </div>
                                </a></li>
                                <li class="item photography" style="position: absolute; left: 292px; top: 0px;"><a href="images/work/2.jpg" class="fancybox">
                                    <img src="images/work/2.jpg" alt=""/>
                                    <div class="overlay"><span>Lorem ipsum</span> </div>
                                </a></li>
                                <li class="item branding" style="position: absolute; left: 585px; top: 0px;"><a href="images/work/3.jpg" class="fancybox">
                                    <img src="images/work/3.jpg" alt=""/>
                                    <div class="overlay"><span>Vivamus quis</span> </div>
                                </a></li>
                                <li class="item photography" style="position: absolute; left: 877px; top: 0px;"><a href="images/work/4.jpg" class="fancybox">
                                    <img src="images/work/4.jpg" alt=""/>
                                    <div class="overlay"><span>Donec ac tellus</span> </div>
                                </a></li>
                                <li class="item photography" style="position: absolute; left: 0px; top: 219px;"><a href="images/work/5.jpg" class="fancybox">
                                    <img src="images/work/5.jpg" alt=""/>
                                    <div class="overlay"><span>Etiam volutpat</span> </div>
                                </a></li>
                                <li class="item web" style="position: absolute; left: 292px; top: 219px;"><a href="images/work/6.jpg" class="fancybox">
                                    <img src="images/work/6.jpg" alt=""/>
                                    <div class="overlay"><span>Donec congue </span></div>
                                </a></li>
                                <li class="item photography" style="position: absolute; left: 585px; top: 219px;"><a href="images/work/7.jpg" class="fancybox">
                                    <img src="images/work/7.jpg" alt=""/>
                                    <div class="overlay"><span>Nullam a ullamcorper diam</span> </div>
                                </a></li>
                                <li class="item web" style="position: absolute; left: 877px; top: 219px;"><a href="images/work/8.jpg" class="fancybox">
                                    <img src="images/work/8.jpg" alt=""/>
                                    <div class="overlay"><span>Etiam consequat</span> </div>
                                </a></li>
                            </ul>
                        </div>
                    </div>
                </div>
            </div>
        </section>--%>

        <%--<section id="clients">
            <div id="demo" class="clients">
                <div class="container">
                    <div class="heading text-center">
                        <h2>Clients</h2>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="customNavigation">
                                <a class="prev">
                                    <i class="fa fa-chevron-circle-left"></i>
                                </a>
                                <a class="next">
                                    <i class="fa fa-chevron-circle-right"></i>
                                </a>
                            </div>
                            <div id="owl-demo" class="owl-carousel">
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-1.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-2.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-3.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-4.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-5.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-6.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-7.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-8.png" alt="client" /></span>
                                </div>
                                <div class="item">
                                    <span class="helper">
                                        <img src="images/clients/client-9.png" alt="client" /></span>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </section>--%>

        

        <section  id="map">

            <p class="map-error">Something went wrong... Unable to load map.</p>
           <%-- <iframe id="map" src="https://www.google.com/maps/embed?pb=!1m16!1m12!1m3!1d15294.942550834547!2d-63.04075916455512!3d-9.895165723902055!2m3!1f0!2f0!3f0!3m2!1i1024!2i768!4f13.1!2m1!1sAds+Vieira!5e0!3m2!1spt-BR!2sbr!4v1450386641222" width="600" height="450" frameborder="0" style="border:0" allowfullscreen></iframe>--%>

        </section>

        <section id="contactUs" class="contact-parlex">
            <div class="parlex-back">
                <div class="container">
                    <div class="row">
                        <div class="heading text-center">
                            <!-- Heading -->
                            <h2>Contate-nos</h2>
                            <p>Entre em contato conosco para solicitar mais informações sobre nossos serviços.</p>
                        </div>
                    </div>
                    <div class="row mrgn30">

                        <div class="col-sm-7">
                            <div class="form-group">
                                <label for="name">Name</label>
                                <asp:TextBox class="form-control" name="name" ID="txtnome" placeholder="Nome do remetente" title="Please enter your name (at least 2 characters)" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label for="email">Email</label>
                                <asp:TextBox class="form-control" name="assunto" ID="txtEmail" placeholder="Email" title="Please enter a valid email address" runat="server"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label for="comments">Comments</label>
                                <asp:TextBox TextMode="MultiLine" name="comment" class="form-control" id="txtMensagem" cols="70" rows="6" runat="server"></asp:TextBox>
                                <asp:Button ID="btnEmailSenha" class="btn btn-lg btn-primary"  runat="server" Text="Enviar" OnClick="btnEmailSenha_Click" />
                            </div>
                            <div class="result"></div>
                        </div>

                        <aside class="col-md-5">

                            <h3>Informações de Contato</h3>

                            <p>
                                Av. Jucelino kubthec
                            <br />
                                Nº 3946 Setor 06
                            <br />
                                CEP: 78.932-000
                            <br />
                                Ariquemes, RO
                            </p>

                            <p>
                                Fone: (69) 3536-6100/5678
                            <br />
                                Email: atendimento@sisreport.com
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

        <a href="#top" class="topHome"><i class="fa fa-chevron-up fa-2x"></i></a>


        <%--===========================================================================================================================--%>
        <div class="modal fade bs-modal-sm" id="myModal" tabindex="-1" role="dialog" aria-labelledby="mySmallModalLabel" aria-hidden="true">
            <div class="modal-dialog modal-sm" style="left: 0%;">
                <div class="modal-content">
                    <br/>
                    <div class="bs-example bs-example-tabs">
                        <ul id="myTab" class="nav nav-tabs">
                            <li class="active"><a href="#signin" data-toggle="tab">login</a></li>
                            <li class=""><a href="#why" data-toggle="tab">Esqueceu sua senha?</a></li>
                        </ul>
                    </div>
                    <div class="modal-body">
                        <div id="myTabContent" class="tab-content">
                            <div class="tab-pane fade in" id="why">
                                <p>Envie-nos um E-mail com as seguintes informações, para que você possa receber o acesso ao site e seu conteúdo.</p>
                                <div class="col-md-12 col-lg-12">
                                    <ul>
                                        <li>CNPJ;</li>
                                        <li>Inscrição Estadual;</li>
                                        <li>Nome do Requerente;</li>
                                        <li>Endereço da Unidade Requerente;</li>
                                        <li>Palavra Chave (Contrato);</li>
                                        <li>Login.</li>
                                    </ul>
                                </div>

                                <p>
                                    Entre em contato com<br/> 
                                    <asp:LinkButton  ID="LinkButton1" runat="server" OnClientClick="javascript:window.open('Suporte.aspx?','','left=50%, top=50%, width=750px, height=620px, scrollbars=no, status=no, resizable=no');return false;">suporte@sisreport.com</asp:LinkButton>                                   
                                                                        
                                </p>
                                
                            </div>
                            <div class="tab-pane fade active in" id="signin">
                                <div class="form-horizontal">
                                    <fieldset>
                                        <legend></legend>
                                        <!-- Sign In Form -->
                                        <!-- Text input-->
                                        <div class="control-group">
                                            <label class="control-label" for="userid">Login:</label>
                                            <div class="controls">
                                                <%--<input required="" id="userid" name="userid" type="text" class="form-control" placeholder="JoeSixpack" class="input-medium" required="">--%>
                                                <asp:TextBox ID="txtLogin" name="userid" type="text" class="form-control" placeholder="Ex: MatrixSalvador, FilialNatal" runat="server"></asp:TextBox>
                                            </div>
                                        </div>

                                        <!-- Password input-->
                                        <div class="control-group">
                                            <label class="control-label" for="passwordinput">Senha:</label>
                                            <div class="controls">
                                                <%--<input required="" id="passwordinput" name="passwordinput" class="form-control" type="password" placeholder="********" class="input-medium">--%>
                                                <asp:TextBox ID="txtSenha" name="passwordinput" type="password" class="form-control" placeholder="********" runat="server"></asp:TextBox>
                                            </div>
                                        </div>
                                        <div class="alert alert-danger alert-dismissible" role="alert" visible="false" runat="server" id="divAlert">
                                            <button type="button" class="close" data-dismiss="alert" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                                            <strong>Ops!</strong> Login ou senha incorreto!
                                            <asp:Label ID="lblAlertSenha"  runat="server" Text=""></asp:Label>                        
                                        </div>
                                        <!-- Multiple Checkboxes (inline) -->
                                        <%--<div class="control-group">
                                            <label class="control-label" for="rememberme"></label>
                                            <div class="controls">
                                                <label class="checkbox inline" for="rememberme-0">
                                                    <input type="checkbox" name="rememberme" id="rememberme-0" value="Remember me">
                                                    Lembrar
                                                </label>
                                            </div>
                                        </div>--%>

                                        <!-- Button -->
                                        <div class="control-group">
                                            <label class="control-label" for="signin"></label>
                                            <div class="controls">
                                                <%--<button id="Button2" name="signin" class="btn btn-success">Sign In</button>--%>
                                                <asp:Button ID="btnLogin" runat="server" class="btn btn-success pull-right" Text="Entrar" OnClick="btnLogin_Click" />
                                            </div>
                                        </div>
                                    </fieldset>
                                </div>
                            </div>

                        </div>

                       <%-- <button type="button" class="btn btn-primary btn-lg" data-toggle="modal" data-target="#mailModal">
                            Launch demo modal
                        </button>--%>


                    </div>

                    <div class="modal-footer">
                        <center>
                            <button type="button" class="btn btn-danger" data-dismiss="modal">Fechar</button>
                        </center>
                    </div>
                </div>
            </div>
        </div>
        <%--===========================================================================================================================--%>


        <%--===========================================================================================================================--%>


        <!-- Modal -->
        
        <%--===========================================================================================================================--%>

        <!--[if lte IE 8]><script src="//ajax.googleapis.com/ajax/libs/jquery/1.11.0/jquery.min.js"></script><![endif]-->
        <script src="js/modernizr-latest.js"></script>
        <script src="js/jquery-1.8.2.min.js" type="text/javascript"></script>
        <script src="js/bootstrap.min.js" type="text/javascript"></script>
        <script src="js/jquery.isotope.min.js" type="text/javascript"></script>
        <script src="js/fancybox/jquery.fancybox.pack.js" type="text/javascript"></script>
        <script src="js/jquery.nav.js" type="text/javascript"></script>
        <script src="http://maps.google.com/maps/api/js?sensor=true" type="text/javascript"></script>
        <script src="js/gmaps.js"></script>
        <script src="js/jquery.fittext.js"></script>
        <script src="js/waypoints.js"></script>
        <script src="flexslider/jquery.flexslider.js"></script>
        <script src="js/custom.js" type="text/javascript"></script>
        <script src="js/owl-carousel/owl.carousel.js"></script>
    </form>
</body>
</html>
