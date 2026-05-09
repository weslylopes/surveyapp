<%@ Page Title="" Language="C#" MasterPageFile="~/APP/Master.Master" AutoEventWireup="true" CodeBehind="FuncionarioAPP.aspx.cs" Inherits="CamadaWEB.APP.Funcionario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
   
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="container">
        <div class="row">
            <div class="col-md-12">
                <h3 class="hidden-xs text-center text-success">SISREPORT</h3>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12 hidden-xs">
                <div class="text-center well well-sm">
                    <h2 class="text-center text-primary">
                        <asp:Label ID="lblDescricao"  runat="server" Text="Label"></asp:Label>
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
            <asp:ListView ID="lsvSelectFunc" runat="server" OnItemCommand="lsvSelectFunc_ItemCommand">
                <ItemTemplate>
                    <div class="col-md-3 col-xs-6 col-sm-3 ">
                        <a>
                            <asp:ImageButton ID="ImageButton1" CssClass="img-circle img-responsive img-hover" runat="server"
                                ImageUrl='<%# Eval("_Foto","~/ADM/assets/img/func/ImgFinal/{0}") %>'  />
                        </a>
                        <h4 class="text-center text-primary">
                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("_Nome") %>'></asp:Label>
                        </h4>
                        <asp:Label ID="lblIdFuncionario" runat="server" Text='<%# Eval("_IdFuncionario") %>' Visible="false"></asp:Label>
                    </div>
                </ItemTemplate>
            </asp:ListView>                   
        </div>
    </div>
    <%-- <section id="logo-section" class="text-center">
        <div class="container">
            <div class="row">
                <div class="col-md-12"> 
                    <div class="logo text-center">                        
                        <h2><b><span>
                        <asp:Label ID="Label1"   Style="font-size: 140%;" CssClass="col-md-12 col-sm-12" runat="server" Text="Label"></asp:Label>

                        </span></b></h2>
                    </div>
                </div>
            </div>
        </div>
    </section>--%>
    <!-- Start Main Body Section -->
   <%-- <section id="services" class="page-section colord">
        <div class="container">
            <div class="row">
                <asp:ListView ID="lsvSelectFunc" runat="server" OnItemCommand="lsvSelectFunc_ItemCommand">
                    <ItemTemplate>
                        <div class="col-xs-6 col-sm-3 col-md-3">
                            <div class="wow bounceInUp responsive-2" data-wow-delay="0.2s">
                                <div class="team boxed-grey">
                                    <div class="inner" style="min-width: 200px;">
                                        <h5></h5>
                                        <p class="subtitle" style="min-width: 200px;">
                                            <asp:Label ID="Label2" runat="server" Text='<%# Eval("_Nome") %>'></asp:Label>
                                        </p>
                                        <asp:Label ID="lblIdFuncionario" runat="server" Text='<%# Eval("_IdFuncionario") %>' Visible="false"></asp:Label>
                                        <div class="avatar circle">
                                            <asp:ImageButton ID="ImageButton1" CssClass="col-xs-12 col-sm-12 col-md-12 img-circle" runat="server"
                                                ImageUrl='<%# Eval("_Foto","~/ADM/assets/img/func/pequena/{0}") %>'
                                                Style="max-width: 180px;" />


                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:ListView>
            </div>
        </div>
    </section>--%>
    <!-- End Main Body Section -->



</asp:Content>
