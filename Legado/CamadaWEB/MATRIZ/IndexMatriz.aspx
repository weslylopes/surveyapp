<%@ Page Title="" Language="C#" MasterPageFile="~/MATRIZ/MasterMatriz.Master" AutoEventWireup="true" CodeBehind="IndexMatriz.aspx.cs" Inherits="CamadaWEB.MATRIZ.IndexMatriz" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-md-12">
            <h1 class="page-head-line">BEM VINDO AO SISREPORT!</h1>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="alert alert-info">
                This is a free admin dashboard temple for personal and commercial use. Use this template for your projecs and save you money and time. Hope you will like it.
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
        <div class="list-group">
                <a class="list-group-item active">
                    <h4 class="list-group-item-heading">Legendas</h4>
                    <div class="row alert alert-info">

                        <div class="col-md-2 col-xs-12">
                            <img src="../APP/images/team/MuitoRuin36.jpg" class="img-circle " alt="Alternate Text" />
                            <label>Péssimo Humor!</label>
                        </div>

                        <div class="col-md-2 col-xs-12">
                            <img src="../APP/images/team/Medio36.jpg" class="img-circle " alt="Alternate Text" />
                            <label>Mau Humor!</label>
                        </div>

                        <div class="col-md-2 col-xs-12">
                            <img src="../APP/images/team/Bom36.jpg" class="img-circle " alt="Alternate Text" />
                            <label>Bom Humor!</label>
                        </div>

                        <div class="col-md-2 col-xs-12">
                            <img src="../APP/images/team/Excelente36.jpg" class="img-circle " alt="Alternate Text" />
                            <label>Ótimo Humor!</label>
                        </div>

                        <div class="col-md-3 col-xs-12">
                            <img src="../APP/images/team/Estrela36.png" class="img-circle " alt="Alternate Text" />
                            <label>Média de estrelas!</label>
                        </div>

                    </div>
                </a>
            </div>
            </div>
    </div>
    <%--<div class="row">
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-one">
                <a href="#">
                    <span class="glyphicon glyphicon-headphones"></span>
                    <h5>Some Sample Text</h5>
                </a>
            </div>
        </div>
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-two">
                <a href="#">
                    <span class="glyphicon glyphicon-repeat"></span>
                    <h5>Some Sample Text</h5>
                </a>
            </div>
        </div>
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-three">
                <a href="#">
                    <span class="glyphicon glyphicon-camera"></span>
                    <h5>Some Sample Text</h5>
                </a>
            </div>
        </div>
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-four">
                <a href="#">
                    <span class="glyphicon glyphicon-cog"></span>
                    <h5>Some Sample Text</h5>
                </a>
            </div>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="alert alert-danger">
                This is a free admin dashboard temple for personal and commercial use. Use this template for your projecs and save you money and time. Hope you will like it.
            </div>
        </div>
    </div>--%>
    <%--<div class="row">
        <div class=" col-md-4 col-sm-4">

            <div class="alert  alert-info">
                <div class="current-notices">

                    <h3>Current Notices :</h3>
                    <hr />
                    <ul>
                        <li>Lorem ipsum dolor sit amet, consectetur adipiscing elit.
                        </li>
                        <li>Lorem ipsum dolor sit amet, consectetur adipiscing elit.
                        </li>
                        <li>Lorem ipsum dolor sit amet, consectetur adipiscing elit.
                        </li>
                        <li>Lorem ipsum dolor sit amet, consectetur adipiscing elit.
                        </li>
                    </ul>
                </div>
            </div>

        </div>


        <div class=" col-md-8 col-sm-8">
            <div class="list-group">
                <a href="#" class="list-group-item active">
                    <h4 class="list-group-item-heading">List Group Heading</h4>
                    <p class="list-group-item-text" style="line-height: 30px;">
                        Lorem ipsum dolor sit amet, consectetur adipiscing elit.
        Lorem ipsum dolor sit amet, consectetur adipiscing elit.
        Lorem ipsum dolor sit amet, consectetur adipiscing elit.
        Lorem ipsum dolor sit amet, consectetur adipiscing elit.
                    </p>
                </a>
            </div>
            <br />
            <h2>Bootstrap Media Objects</h2>
            <br />

            <%--------------------------------------------------------%>
    <%--<asp:ListView ID="lsvIndicação" runat="server">
                <ItemTemplate>
                    <div class="media">
                        <a class="media-left" href="#">
                            <img src="assets/img/1.jpg" alt="" class="img-rounded" />
                        </a>
                        <div class="media-body">
                            <h4 class="media-heading">--%>
    <%--<asp:Label ID="lblNomeFilial" runat="server" Text='<%# Eval("lblNomeFilial") %>'></asp:Label>--%>

    <%--</h4>
                            <div class="well">
                                <div>
                                    <a>
                                        <div>
                                            <p>
                                                <strong>Indicação Positiva!</strong>
                                                <span class="pull-right text-muted">--%>
    <%--<asp:Label ID="lblPctPositivo" runat="server" Text='<%# Eval("labelPctPositivo") %>'></asp:Label>--%>
    <%--</span>
                                            </p>
                                            <div class="progress progress-striped active">--%>
    <%--                                                <div id="divPctPositivo" runat="server" style='<%# Eval("stylePctPositivo") %>' class="progress-bar progress-bar-info" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                                </div>--%>
    <%--</div>
                                        </div>
                                    </a>
                                </div>
                                <div class="divider"></div>
                                <div>
                                    <a href="#">
                                        <div>
                                            <p>
                                                <strong>Indicação Negativa!</strong>
                                                <span class="pull-right text-muted">--%>
    <%--<asp:Label ID="lblPctNegativo" runat="server" Text='<%# Eval("labelPctNegativo") %>'></asp:Label>--%>
    <%--</span>
                                            </p>
                                            <div class="progress progress-striped active">--%>
    <%--<div id="divPctNegativo" runat="server" style='<%# Eval("stylePctNegativo") %>' class="progress-bar progress-bar-danger" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                                </div>--%>
    <%--</div>
                                        </div>
                                    </a>
                                </div>
                                <div class="divider"></div>
                            </div>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:ListView>

            
        </div>
    </div>--%>
    <div class="row">
        <div class="col-md-12">
            <fieldset>
                <legend>Estatísticas de Filiais
                    <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                </legend>
                <div>
                    <asp:DropDownList ID="ddlAno" runat="server">
                        <asp:ListItem value="2015" Text="2015" />
                        <asp:ListItem value="2016" Text="2016" />
                        <asp:ListItem value="2017" Text="2017" />
                        <asp:ListItem value="2018" Text="2018" />
                        <asp:ListItem value="2019" Text="2019" />
                        <asp:ListItem value="2020" Text="2020" />
                        <asp:ListItem value="2021" Text="2021" />
                        <asp:ListItem value="2022" Text="2022" />
                        <asp:ListItem value="2023" Text="2023" />
                        <asp:ListItem value="2024" Text="2024" />
                        <asp:ListItem value="2025" Selected="True" Text="2025" />
                    </asp:DropDownList>
                </div>
                <asp:DataList ID="lsvHumorIndicFilial" OnItemCommand="lsvHumorIndicFilial_ItemCommand" runat="server"  CssClass="table table-responsive">
                    <ItemTemplate>
                        <div class="well well-small" style="margin-right: 20px">
                            <%--<a class="media-left">
                                <asp:Image ID="imgFuncionario" ImageUrl='<%# Eval("_Foto","~/ADM/assets/img/func/pequena/{0}") %>' Width="150px" runat="server" CssClass="img-circle" BorderStyle="Dashed" />
                            </a>--%>
                            <div class="media-body">
                                <div class="col-md-12 col-xs-12 well">
                                    <div class="col-md-10 col-xs-10">
                                        <h4>
                                            <strong>
                                                <asp:Label ID="lblNomeFilial"  runat="server" Text='<%# Eval("lblNomeFilial") %>'></asp:Label>
                                            </strong>
                                        </h4>
                                    </div>
                                    <div class="col-md-2 col-xs-2">
                                        <span class="pull-right ">
                                            <asp:Label ID="lblIdFilial" runat="server" Text='<%# Eval("idFilial") %>' Visible="false"></asp:Label>
                                            <asp:ImageButton ID="RedirectFilial" runat="server" ImageUrl="~/APP/images/team/chartLupa.png" Style="border: outset;"
                                                CommandName="GetCodigo" title="Acesso a Filial" />

                                        </span>
                                    </div>
                                </div>

                                <div class="col-md-12 col-xs-12">
                                    <a>

                                        <%------------------------------------------------------------------------%>
                                        <div class="row">
                                            <div class="col-md-1 col-xs-2 col-sm-1">
                                                <img src="../APP/images/team/Excelente36.jpg" class="img-circle " alt="Alternate Text" />
                                            </div>
                                            <div class="col-md-8 col-xs-7 col-sm-8">
                                                <div class="progress progress-striped active progressMatrix">Ótimo
                                                    <div id="Div1" runat="server" style='<%# Eval("styleExelente") %>' class="progress-bar progress-bar-info" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-2 col-xs-2 ">
                                                <span class="pull-left text-muted">
                                                    <asp:Label ID="lblPctExcelente" runat="server" Text='<%# Eval("labelPctExcelente") %>' CssClass="label  alert-info progressLabelPercent"></asp:Label>

                                                </span>
                                            </div>
                                        </div>
                                        <%------------------------------------------------------------------------%>
                                        <div class="row">
                                            <div class="col-md-1 col-xs-2 col-sm-1">
                                                <img src="../APP/images/team/Bom36.jpg" class="img-circle " alt="Alternate Text" />
                                            </div>
                                            <div class="col-md-8 col-xs-7 col-sm-8">
                                                <div class="progress progress-striped active progressMatrix">Bom
                                                    <div id="Div2" runat="server" style='<%# Eval("styleBom") %>' class="progress-bar progress-bar-success" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-2 col-xs-2">
                                                <span class="pull-left text-muted">
                                                    <asp:Label ID="lblPctBom" runat="server" Text='<%# Eval("labelPctBom") %>' CssClass="label  alert-success progressLabelPercent"></asp:Label>
                                                </span>
                                            </div>
                                        </div>
                                        <%-------------------------------------------------------------------------------%>
                                        <div class="row">
                                            <div class="col-md-1 col-xs-2 col-sm-1">
                                                <img src="../APP/images/team/Medio36.jpg" class="img-circle " alt="Alternate Text" />
                                            </div>
                                            <div class="col-md-8 col-xs-7 col-sm-8">
                                                <div class="progress progress-striped active progressMatrix">Mau
                                                    <div id="Div3" runat="server" style='<%# Eval("styleRuin") %>' class="progress-bar progress-bar-warning" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                        
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-2 col-xs-2">
                                                <span class="pull-left text-muted">
                                                    <asp:Label ID="lblPctRuin" runat="server" Text='<%# Eval("labelPctRuin") %>' CssClass="label  alert-warning progressLabelPercent"></asp:Label>
                                                </span>
                                            </div>
                                        </div>
                                        <%-----------------------------------------------------------------------------%>
                                        <div class="row">
                                            <div class="col-md-1 col-xs-2 col-sm-1">
                                                <img src="../APP/images/team/MuitoRuin36.jpg" class="img-circle " alt="Alternate Text" />
                                            </div>
                                            <div class="col-md-8 col-xs-7 col-sm-8">
                                                <div class="progress progress-striped active progressMatrix">Péssimo
                                                    <div id="Div4" runat="server" style='<%# Eval("styleMuitoRuin") %>' class="progress-bar progress-bar-danger" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                        
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-2 col-xs-2">
                                                <span class="pull-left text-muted">
                                                    <asp:Label ID="lblPctPositivo" runat="server" Text='<%# Eval("labelPctMuitoRuin") %>' CssClass="label  alert-danger progressLabelPercent"></asp:Label>
                                                </span>
                                            </div>
                                        </div>                                        
                                        <%-----------------------------------------------------------------------------%>
                                        <div class="row">
                                            <div class="col-md-1 col-xs-2 col-sm-1">
                                                <img src="../APP/images/team/Estrela36.png" class="img-circle " alt="Alternate Text" />
                                            </div>
                                            <div class="col-md-8 col-xs-7 col-sm-8">
                                                <div class="progress progress-striped active progressMatrix">
                                                    
                                                    <div id="Div5" runat="server" style='<%# Eval("styleEstrela") %>' class="progress-bar progress-bar-striped" role="progressbar" aria-valuenow="50" aria-valuemin="0" aria-valuemax="50">
                                                        <asp:Label ID="lblPctEstrela" class="pull-right text-nowrap progressLabelPercent" runat="server" Text='<%# Eval("labelPctEstrela") %>'></asp:Label>
                                                    </div>
                                                    
                                                </div>
                                            </div>
                                            <div class="col-md-2 col-xs-2">
                                                <span class="pull-left text-muted">
                                                    
                                                    <asp:Label ID="lblstyleestrela" Text='<%# Eval("styleEstrelaBarra") %>' runat="server" CssClass="label  alert-info progressLabelPercent"></asp:Label>
                                                </span>
                                            </div>
                                        </div>
                                        <%-----------------------------------------------------------------------------%>
                                        <div class="row">
                                            <div class="col-md-1 col-xs-2 col-sm-1">
                                                <img src="../APP/images/team/sim36.png" class="img-circle " alt="Alternate Text" />
                                            </div>
                                            <div class="col-md-8 col-xs-7 col-sm-8">
                                                <div class="progress progress-striped active progressMatrix">Positivo
                                                    <div id="divPctPositivo" runat="server" style='<%# Eval("stylePctPositivo") %>' class="progress-bar progress-bar-info" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-2 col-xs-2">
                                                <span class="pull-left text-muted">
                                                    <asp:Label ID="Label1" runat="server" CssClass="label  alert-info progressLabelPercent" Text='<%# Eval("labelPctPositivo") %>'></asp:Label>
                                                </span>
                                            </div>
                                        </div>
                                        <%-----------------------------------------------------------------------------%>
                                        <div class="row">
                                            <div class="col-md-1 col-xs-2 col-sm-1">
                                                <img src="../APP/images/team/nao36.png" class="img-circle " alt="Alternate Text" />
                                            </div>
                                            <div class="col-md-8 col-xs-7 col-sm-8">
                                                <div class="progress progress-striped active progressMatrix">Negativo
                                                    <div id="divPctNegativo" runat="server" style='<%# Eval("stylePctNegativo") %>' class="progress-bar progress-bar-danger" role="progressbar" aria-valuemin="0" aria-valuemax="100">
                                                        
                                                    </div>
                                                </div>
                                            </div>
                                            <div class="col-md-2 col-xs-2">
                                                <span class="pull-left text-muted">
                                                    <asp:Label ID="Label2" CssClass="label  alert-danger progressLabelPercent" runat="server" Text='<%# Eval("labelPctNegativo") %>'></asp:Label>
                                                </span>
                                            </div>
                                        </div>
                                        <%-----------------------------------------------------------------------------%>
                                    </a>
                                </div>
                            </div>
                        </div>

                    </ItemTemplate>
                </asp:DataList>
            </fieldset>
        </div>

    </div>
</asp:Content>
