<%@ Page Title="" Language="C#" MasterPageFile="~/APP/Master.Master" AutoEventWireup="true" CodeBehind="EstrelasAPP.aspx.cs" Inherits="CamadaWEB.APP.Estrelas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
       

        @media (max-width: 768px) {
            #ContentPlaceHolder1_imgFuncionario {
                width: 40% !important;
            }
            #h2{font-size: 15px !important;}
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="section">
        <div class="container">
            <div class="row">
                <div class="col-md-3 col-sm-3">
                    <div class="row">
                        <div class="col-md-12 col-sm-12 col-xs-12">

                            <asp:Image ID="imgFuncionario" runat="server" class="center-block img-circle img-responsive " />
                            <h4 class="text-center text-primary">
                                <asp:Label ID="lblFuncionario" runat="server" Text=""></asp:Label>
                            </h4>

                        </div>
                        <%--<div class="col-xs-12 hidden-lg hidden-md hidden-sm">                                
                                
                                
                                <asp:Image ID="imgFuncionarioXS" Width="40%"  runat="server"  class="center-block img-circle img-responsive" />
                                <h4 class="text-center text-primary">
                                    <asp:Label ID="lblFuncionarioXS" runat="server" Text=""></asp:Label>
                                </h4>

                            </div>--%>
                    </div>
                </div>
                <div class="col-md-9 col-sm-9">
                    <div class="row">
                        <div class="col-md-12">
                            <h3 class="hidden-xs text-center text-success">SISREPORT</h3>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-md-12">
                            <div class="text-center well well-sm">
                                <h2 id="h2" class="text-primary">
                                    <asp:Label ID="lblDescricao"  runat="server" Text="Label"></asp:Label>
                                </h2>
                            </div>
                        </div>
                        <%--<div class="col-sx-12 hidden-md hidden-sm hidden-lg">
                            <div class="well well-sm">
                                <h4 class="text-center text-primary">
                                    <asp:Label ID="lblDescricaoSX"  SkinID="lblDescricao" runat="server" Text="Label"></asp:Label><br />
                                </h4>
                            </div>
                        </div>--%>
                    </div>
                </div>
            </div>
            <div class="hidden-xs row">
                <div class="col-md-1 col-sm-1"></div>
                <div class="col-md-2 col-sm-2">
                    <asp:ImageButton ID="Estrela1" runat="server" src="images/Estrela.png" class="img-responsive img-hover" OnClick="Estrela1_Click" />
                    <h4 class="text-center text-primary">1 Estrela</h4>
                </div>
                <div class="col-md-2 col-sm-2">
                    <asp:ImageButton ID="Estrela2" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela2_Click" />
                    <h4 class="text-center text-primary">2 Estrelas</h4>
                </div>
                <div class="col-md-2 col-sm-2">
                    <asp:ImageButton ID="Estrela3" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela3_Click" />
                    <h4 class="text-center text-primary">3 Estrelas</h4>
                </div>
                <div class="col-md-2 col-sm-2">
                    <asp:ImageButton ID="ImageButton1" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela4_Click" />
                    <h4 class="text-center text-primary">4 Estrelas</h4>
                </div>
                <div class="col-md-2 col-sm-2">
                    <asp:ImageButton ID="ImageButton2" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela5_Click" />
                    <h4 class="text-center text-primary">5 Estrelas</h4>
                </div>
                <div class="col-md-1 col-sm-1"></div>
            </div>
            <div class="hidden-lg hidden-md hidden-sm row">
                <div class="col-md-12">
                    <div class="col-xs-4">
                        <asp:ImageButton ID="ImageButton3" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela1_Click" />
                        <h4 class="text-center text-primary">1 Estrela</h4>
                    </div>
                    <div class="col-xs-4">
                        <asp:ImageButton ID="ImageButton4" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela2_Click" />
                        <h4 class="text-center text-primary">2 Estrelas</h4>
                    </div>
                    <div class="col-xs-4">
                        <asp:ImageButton ID="ImageButton5" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela3_Click" />
                        <h4 class="text-center text-primary">3 Estrelas</h4>
                    </div>
                </div>
                <div class="col-xs-12">
                    <div class="col-xs-2"></div>
                    <div class="col-xs-4">
                        <asp:ImageButton ID="ImageButton6" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela4_Click" />
                        <h4 class="text-center text-primary">4 Estrelas</h4>
                    </div>
                    <div class="col-xs-4">
                        <asp:ImageButton ID="ImageButton7" runat="server" src="images/Estrela.png" Class="img-responsive img-hover" OnClick="Estrela5_Click" />
                        <h4 class="text-center text-primary">5 Estrelas</h4>
                    </div>
                    <div class="col-xs-2"></div>
                </div>
            </div>
        </div>
    </div>













    <%-- <div class="mainbody-section text-center">
        <div class="container">
            <div class="row">
                <div class="col-md-3 col-xs-12 col-sm-3">
                    <div class="responsive">
                        <a href="#service-modal" data-toggle="modal">
                            <i class="circle">
                                <asp:Image ID="imgFuncionario" ImageUrl="~/APP/images/Estrela.png" runat="server" CssClass="col-md-12 col-xs-10 img-circle" />

                            </i>
                            <p>
                                <asp:Label ID="lblFuncionario" Style="  margin-top: 7%;" CssClass="col-md-12 col-xs-8" runat="server" Text=""></asp:Label></p>
                        </a>
                    </div>
                </div>
                <div class="col-md-9 col-lg-9 col-sm-9">
                    <div class="logo text-center">
                        <h2><b><span>
                            <asp:Label ID="lblDescricao" Style="font-size: 140%; " CssClass="col-md-12 col-sm-12" runat="server" Text="Label"></asp:Label>
                        </span></b></h2>
                    </div>
                </div>
            </div>

        </div>
    </div>


    <section id="services" class="page-section colord">
        <div class="container">
            <div class="row">
                <div class="col-md-3 col-lg-3 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Estrela1"  runat="server" src="images/Estrela.png" Class="col-md-12 col-lg-12 col-sm-12 img-circle" OnClick="Estrela1_Click" />
                    </i>
                    <h3>1 Estrela!</h3>
                </div>
                <div class="col-md-3 col-lg-3 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Estrela2"  runat="server" src="images/Estrela.png" Class="col-md-12 col-lg-12 col-sm-12 img-circle" OnClick="Estrela2_Click" />
                    </i>
                    <h3>2 Estrelas!</h3>
                </div>
                
                <div class="col-md-3 col-lg-3 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Estrela3"  runat="server" src="images/Estrela.png" Class="col-md-12 col-lg-12 col-sm-12 img-circle" OnClick="Estrela3_Click" />
                    </i>
                    <h3>3 Estrelas!</h3>
                </div>
                
                <div class="col-md-3 col-lg-3 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Estrela4"  runat="server" src="images/Estrela.png" Class="col-md-12 col-lg-12 col-sm-12 img-circle" OnClick="Estrela4_Click" />
                    </i>
                    <h3>4 Estrelas!</h3>
                </div>
                
                <div class="col-md-3 col-lg-3 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Estrela5"  runat="server" src="images/Estrela.png" Class="col-md-12 col-lg-12 col-sm-12 img-circle" OnClick="Estrela5_Click" />
                    </i>
                    <h3>5 Estrelas!</h3>
                </div>
               
            </div>
        </div>
    </section>--%>
</asp:Content>
