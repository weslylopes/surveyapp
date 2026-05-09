<%@ Page Title="" Language="C#" MasterPageFile="~/APP/Master.Master" AutoEventWireup="true" CodeBehind="IndicarAPP.aspx.cs" Inherits="CamadaWEB.APP.Indicar" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   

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
                                <asp:Label ID="lblDescricao"   runat="server" Text="Label"></asp:Label>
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

                    <div class="col-md-2 hidden-xs col-sm-2"></div>

                    <div class="col-md-3 col-sm-3 col-xs-6 text-center">
                        <asp:ImageButton ID="Indicar1"   runat="server" src="images/nao.png" class="center-block img-circle img-responsive img-hover" OnClick="Indicar1_Click" />
                        <h3 class="text-primary">Não</h3>
                    </div>

                    <div class="col-md-2 hidden-xs col-sm-2"></div>

                    <div class="col-md-3 col-xs-6 col-sm-3">
                        <asp:ImageButton ID="Indicar2"   runat="server" src="images/sim.png" class="center-block img-circle img-responsive img-hover" OnClick="Indicar2_Click"  />
                        <h3 class="text-center text-primary">Sim</h3>
                    </div>

                    <div class="col-md-2 hidden-xs col-sm-2"></div>

                </div>
            </div>
        </div>



    






    
</asp:Content>
