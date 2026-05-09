<%@ Page Title="" Language="C#" MasterPageFile="~/APP/Master.Master" AutoEventWireup="true" CodeBehind="AgradecimentoAPP.aspx.cs" Inherits="CamadaWEB.APP.Agradecimento" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <meta http-equiv="REFRESH" content="03; URL=/APP/IndexAPP.aspx" />
    <style>
       
    </style>
    <asp:literal runat="server" id="ltlRefresh"></asp:literal>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">


    <div class="section">
            <div class="container">
                <div class="row">
                    <div class="col-md-12 hidden-xs">
                        <h3 class="text-center text-success">SISREPORT</h3>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12 hidden-xs">
                        <div class="well well-sm">
                            <h2 class="text-center text-primary">
                                <asp:Label ID="lblDescricao"  runat="server" Text=""></asp:Label>
                            </h2>
                        </div>
                    </div>
                    <div class="col-sx-12 hidden-md hidden-sm hidden-lg">
                        <div class="well well-sm">
                            <h4 class="text-center text-primary">
                                <asp:Label ID="lblDescricaoSX"    SkinID="lblDescricao" runat="server"  Text="Label"></asp:Label><br />
                            </h4>
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:Image ID="imgFinalizar" ImageUrl="~/APP/images/ICONE4.png" runat="server"  class="center-block img-responsive"/>
                    </div>
                </div>
            </div>
        </div>












   <%-- <section id="logo-section" class="text-center">
        <div class="container" >
            <div class="row">
                <div class="col-md-12 col-xs-12">
                    <div class="logo text-center">
                        <h2><b><span>
                            <asp:Label ID="lblDescricao" class="col-md-12 col-xs-12" runat="server" Text=""></asp:Label>
                        </span></b></h2>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <br />
         <section id="services" class="page-section colord">
            <div class="container">
                <div class="row">
                    <div class="col-md-4 col-md-offset-4 col-xs-4 col-xs-offset-4">

                        <div class="form-group">
                                <asp:Button ID="btnFinalizar" runat="server" Text="Obrigado!" class="btn btn-success fa-3x responsive" OnClick="btnFinalizar_Click"/>
                        <div class="col-md-10 col-xs-10">
                            <asp:Image ID="imgFinalizar" ImageUrl="~/APP/images/ICONE4.png" runat="server"  CssClass="col-md-12" />
                        </div>
                    </div>
                    
                </div>
            </div>
            </div>
        <//section>
    --%>
</asp:Content>
