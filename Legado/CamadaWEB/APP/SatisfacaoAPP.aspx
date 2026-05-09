<%@ Page Title="" Language="C#" MasterPageFile="~/APP/Master.Master" AutoEventWireup="true" CodeBehind="SatisfacaoAPP.aspx.cs" Inherits="CamadaWEB.APP.Satisfacao" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
       
        @media (max-width: 768px) {
            #ContentPlaceHolder1_imgFuncionario {
                width: 40% !important;
            }
            #h2{font-size: 15px !important;}
            .Menor{width:70% !important;}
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
                                <asp:Image ID="imgFuncionarioXS" Width="40%" runat="server"  class="center-block img-circle img-responsive" />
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
                                    <asp:Label ID="lblDescricaoSX"   runat="server" Text="Label"></asp:Label><br />
                                </h4>
                            </div>
                        </div>--%>
                    </div>
                </div>
            </div>

            <div class="hidden-xs row">
                <div class="col-md-3 col-sm-3">
                    <asp:ImageButton ID="Satisfacao1" runat="server" src="images/MuitoRuin.png" class=" img-responsive  img-hover" OnClick="Satisfacao1_Click" />
                    <h4 class="text-center text-primary">Péssimo</h4>
                </div>
                <div class="col-md-3 col-sm-3">
                    <asp:ImageButton ID="Satisfacao2" runat="server" src="images/Medio.png" class=" img-responsive img-hover" OnClick="Satisfacao2_Click" />
                    <h4 class="text-center text-primary">Mau</h4>
                </div>
                <div class="col-md-3 col-sm-3">
                    <asp:ImageButton ID="Satisfacao3" runat="server" src="images/Bom.png" class=" img-responsive img-hover" OnClick="Satisfacao3_Click" />
                    <h4 class="text-center text-primary">Bom</h4>
                </div>
                <div class="col-md-3 col-sm-3">
                    <asp:ImageButton ID="Satisfacao4" runat="server" src="images/Excelente.png" class=" img-responsive img-hover" OnClick="Satisfacao4_Click" />
                    <h4 class="text-center text-primary">Ótimo</h4>
                </div>
            </div>

            <div class="hidden-lg hidden-md hidden-sm row">
                <div class="col-xs-6">
                    <asp:ImageButton ID="ImageButton1" runat="server" src="images/MuitoRuin.png" class=" img-responsive Menor center-block img-hover" OnClick="Satisfacao1_Click" />
                    <h4 class="text-center text-primary">Péssimo</h4>
                </div>
                <div class="col-xs-6">
                    <asp:ImageButton ID="ImageButton2" runat="server" src="images/Medio.png" class=" img-responsive Menor center-block img-hover" OnClick="Satisfacao2_Click" />
                    <h4 class="text-center text-primary">Mau</h4>
                </div>
            </div>

            <div class="hidden-lg hidden-md hidden-sm row">
                <div class="col-xs-6">
                    <asp:ImageButton ID="ImageButton3" runat="server" src="images/Bom.png" class=" img-responsive Menor center-block img-hover" OnClick="Satisfacao3_Click" />
                    <h4 class="text-center text-primary">Bom</h4>
                </div>
                <div class="col-xs-6">
                    <asp:ImageButton ID="ImageButton4" runat="server" src="images/Excelente.png" class=" img-responsive Menor center-block img-hover" OnClick="Satisfacao4_Click" />
                    <h4 class="text-center text-primary">Ótimo</h4>
                </div>
            </div>
        </div>
    </div>













    <%--<div class="mainbody-section text-center">
        <div class="container">
            <div class="row">

                <div class="col-md-3 col-xs-12 col-sm-3">
                    <div class="responsive">
                        <a href="#service-modal" data-toggle="modal">
                            <i class="circle">
                                <asp:Image ID="imgFuncionario" ImageUrl="~/APP/images/Medio.jpg" runat="server" CssClass="col-md-12 col-xs-8 img-circle" />

                            </i>
                            <p>
                                <asp:Label ID="lblFuncionario" Style=" margin-top: 7%;" CssClass="col-md-12 col-xs-8" runat="server" Text=""></asp:Label></p>
                        </a>
                    </div>
                </div>
                <div class="col-md-9 col-sm-9">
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
                <div class="col-md-3 col-xs-12  col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Satisfacao1" runat="server" src="images/MuitoRuin.png" Class="col-md-12 col-xs-8  img-circle" OnClick="Satisfacao1_Click" />
                    </i>
                    <p class="humor">Péssimo Humor!</p>
                </div>

                <div class="col-md-3 col-xs-12 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Satisfacao2" runat="server" src="images/Medio.jpg" Class="col-md-12 col-xs-8  img-circle" OnClick="Satisfacao2_Click" />
                    </i>
                    <p class="humor">Mau Humor!</p>
                </div>

                <div class="col-md-3 col-xs-12 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Satisfacao3" runat="server" src="images/Bom.jpg" Class="col-md-12 col-xs-8  img-circle" OnClick="Satisfacao3_Click" />
                    </i>
                    <p class="humor">Bom Humor!</p>
                </div>
                <div class="col-md-3 col-xs-12 col-sm-3 text-center">
                    <i class="circle">
                        <asp:ImageButton ID="Satisfacao4" runat="server" src="images/Excelente.jpg" Class="col-md-12 col-xs-8  img-circle" OnClick="Satisfacao4_Click" />
                    </i>
                    <p class="humor">Ótimo Humor!</p>
                </div>
            </div>
        </div>
    </section>--%>
</asp:Content>
