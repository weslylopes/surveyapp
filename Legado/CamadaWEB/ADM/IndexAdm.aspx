<%@ Page Title="" Language="C#" MasterPageFile="~/ADM/MasterAdm.Master" AutoEventWireup="true" CodeBehind="IndexAdm.aspx.cs" Inherits="CamadaWEB.ADM.IndexAdm" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        h6{
            margin-top: 0px !important;
            margin-bottom: 0px !important;

        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-md-12">
            <h2 class="page-head-line">Bem Vindo ao Sisreport!</h2>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <div class="alert alert-info">
                <p><i class="fa fa-comment fa-flip-horizontal fa-2x"></i>...Aqui você tem acesso a análise de relatórios desta filial bem como a configurãção da pesquisa e funcionários.</p>

            </div>
        </div>
    </div>
    <div class="row">
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-one">
                <a href="WFFuncionario.aspx">
                    <span><i class="fa fa-users"></i></span>
                    <h5>Funcionários</h5>
                </a>
            </div>
        </div>
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-two">
                <a href="WFOrdem.aspx">
                    <span><i class="fa fa-cogs fa-4"></i></span>
                    <h5>Configurador</h5>
                </a>
            </div>
        </div>
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-three">
                <a href="WFChart02.aspx">
                    <span><i class="fa fa-bar-chart"></i></span>
                    <h5>Relatório Sintético</h5>
                </a>
            </div>
        </div>
        <div class=" col-md-3 col-sm-3">
            <div class="style-box-one Style-one-clr-four">
                <a href="WFChart01.aspx">
                    <span><i class="fa fa-pie-chart"></i></span>
                    <h5>Relatório Analítico</h5>
                </a>
            </div>
        </div>
    </div>

    <div class="row">

        <div class=" col-md-12 col-sm-12">

            <div class="list-group">
                <a class="list-group-item active">
                    <h4 class="list-group-item-heading">Legendas</h4>
                    <div class="row alert alert-info">
                        <div class="col-md-5">
                            <div class="col-md-6 col-xs-12 text-center">
                                <img src="../APP/images/team/MuitoRuin36.jpg" class="img-circle  center-block" alt="Alternate Text" />
                                <label>Péssimo Humor!</label>
                            </div>

                            <div class="col-md-6 col-xs-12 text-center">
                                <img src="../APP/images/team/Medio36.jpg" class="img-circle center-block " alt="Alternate Text" />
                                <label>Mau Humor!</label>
                            </div>
                        </div>
                        <div class="col-md-7">
                            <div class="col-md-4 col-xs-12 text-center">
                                <img src="../APP/images/team/Bom36.jpg" class="img-circle center-block " alt="Alternate Text" />
                                <label>Bom Humor!</label>
                            </div>

                            <div class="col-md-4 col-xs-12 text-center">
                                <img src="../APP/images/team/Excelente36.jpg" class="img-circle center-block " alt="Alternate Text" />
                                <label>Ótimo Humor!</label>
                            </div>

                            <div class="col-md-4 col-xs-12 text-center">

                                <img src="../APP/images/team/Estrela36.png" class="img-circle center-block" alt="Alternate Text" />
                                <label>Média de estrelas!</label>
                            </div>
                        </div>
                    </div>
                </a>
            </div>

            <br />
            <div>

                <fieldset>
                    <legend>Médias de Humor da Filial
                        <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important"
                            data-toggle="popover"
                            title="title"
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                    </legend>
                    <div class="col-md-12 col-xs-12">
                        <a>
                            <%------------------------------------------------------------------------%>
                            <div class="row">
                                <div class="col-md-1 col-xs-2 col-sm-1">
                                    <div class="text-center">
                                        <img src="../APP/images/team/Excelente36.jpg" class="img-circle " alt="Alternate Text" />
                                        <div class="caption">
                                            <h6>Ótimo</h6>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-8 col-xs-7 col-sm-8">
                                    <div class="progress progress-striped active">
                                        
                                        <div id="styleExelente" runat="server" class="progress-bar progress-bar-info" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-2 col-xs-2 ">
                                    <span class="pull-left text-muted">
                                        <asp:Label ID="labelPctExcelente" CssClass="label label-info" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                            </div>
                            <%------------------------------------------------------------------------%>
                            <div class="row">
                                <div class="col-md-1 col-xs-2 col-sm-1">
                                    <div class="text-center">
                                        <img src="../APP/images/team/Bom36.jpg" class="img-circle " alt="Alternate Text" />
                                        <div class="caption">
                                            <h6>Bom</h6>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-8 col-xs-7 col-sm-8">
                                    <div class="progress progress-striped active">
                                        
                                        <div id="styleBom" runat="server" style="" class="progress-bar progress-bar-success" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-2 col-xs-2 ">
                                    <span class="pull-left text-muted">
                                        <asp:Label ID="labelPctBom" CssClass="label label-success" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                            </div>
                            <%-------------------------------------------------------------------------------%>
                            <div class="row">
                                <div class="col-md-1 col-xs-2 col-sm-1">
                                    <div class="text-center">
                                        <img src="../APP/images/team/Medio36.jpg" class="img-circle " alt="Alternate Text" />
                                        <div class="caption">
                                            <h6>Mau</h6>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-8 col-xs-7 col-sm-8">
                                    <div class="progress progress-striped active">
                                        
                                        <div id="styleRuin" runat="server" style="" class="progress-bar progress-bar-warning" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-2 col-xs-2 ">
                                    <span class="pull-left text-muted">
                                        <asp:Label ID="labelPctRuin" CssClass="label label-warning" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                            </div>
                            <%-----------------------------------------------------------------------------%>
                            <div class="row">
                                <div class="col-md-1 col-xs-2 col-sm-1">
                                    <div class="text-center">
                                        <img src="../APP/images/team/MuitoRuin36.jpg" class="img-circle " alt="Alternate Text" />
                                        <div class="caption">
                                            <h6>Péssimo</h6>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-8 col-xs-7 col-sm-8">
                                    <div class="progress progress-striped active">
                                        
                                        <div id="styleMuitoRuin" runat="server" style="" class="progress-bar progress-bar-danger" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-2 col-xs-2 ">
                                    <span class="pull-left text-muted">
                                        <asp:Label ID="labelPctMuitoRuin" CssClass="label label-danger" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                            </div>
                            <%-----------------------------------------------------------------------------%>
                            <div class="row">
                                <div class="col-md-1 col-xs-2 col-sm-1">
                                    <div class="text-center">
                                    <img src="../APP/images/team/Estrela36.png" class="img-circle " alt="Alternate Text" />
                                    <div class="caption">
                                            <h6>Estrelas</h6>
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-8 col-xs-7 col-sm-8">
                                    <div class="progress progress-striped active">
                                        <div id="styleEstrela" runat="server" style="" class="progress-bar progress-bar-striped" role="progressbar" aria-valuenow="50" aria-valuemin="0" aria-valuemax="50">
                                        </div>
                                    </div>
                                </div>
                                <div class="col-md-2 col-xs-2 ">
                                    <span class="pull-left text-muted">
                                        <asp:Label ID="labelPctEstrela" CssClass="label label-primary" runat="server" Text=""></asp:Label>
                                    </span>
                                </div>
                            </div>
                        </a>
                    </div>
                </fieldset>

            </div>
            <br />
            <div>
                <fieldset>
                    <legend>Médias Mensais de Indicações da filial
                        <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important"
                            data-toggle="popover"
                            title="title"
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                    </legend>
                    <div class="row">
                        <div class="col-md-6">
                            <label class="label text-right">Pesquisas no ano de:</label>
                        </div>
                        <div class="col-md-2 col-md-push-4">
                            <asp:DropDownList ID="ddlAnoLinear" class="form-control" runat="server" AutoPostBack="true">
                                <asp:ListItem>2015</asp:ListItem>
                                <asp:ListItem>2016</asp:ListItem>
                                <asp:ListItem>2017</asp:ListItem>
                                <asp:ListItem>2018</asp:ListItem>
                                <asp:ListItem>2019</asp:ListItem>
                                <asp:ListItem value="2020" Text="2020" />
                                <asp:ListItem value="2021" Text="2021" />
                                <asp:ListItem value="2022" Text="2022" />
                                <asp:ListItem value="2023" Text="2023" />
                                <asp:ListItem value="2024" Text="2024" />
                                <asp:ListItem value="2025" Selected="True" Text="2025" />
                            </asp:DropDownList>
                        </div>
                    </div>
                    <asp:Literal ID="divMensagem" runat="server"></asp:Literal>
                    <div id="container" style="min-width: 310px; height: 400px; margin: 0 auto"></div>
                </fieldset>
            </div>
        </div>
    </div>
    <script>
        $(function () {
            Highcharts.setOptions({
                colors: ['#50B432', '#FE1D00']
            });
            $('#container').highcharts({
                chart: {
                    type: 'areaspline'
                },
                title: {
                    text: ''
                },
                legend: {
                    layout: 'vertical',
                    align: 'left',
                    verticalAlign: 'top',
                    x: 150,
                    y: 100,
                    floating: true,
                    borderWidth: 1,
                    backgroundColor: (Highcharts.theme && Highcharts.theme.legendBackgroundColor) || '#FFFFFF'
                },
                xAxis: {
                    categories: [
                                'Jan',
                                'Fev',
                                'Mar',
                                'Abr',
                                'Mai',
                                'Jun',
                                'Jul',
                                'Ago',
                                'Set',
                                'Out',
                                'Nov',
                                'Dez'
                    ]
                },
                yAxis: {
                    title: {
                        text: 'Média'
                    }
                },
                tooltip: {
                    shared: true,
                    valueSuffix: ' Média'
                },
                
                credits: {
                    enabled: false
                },
                plotOptions: {
                    areaspline: {
                        fillOpacity: 0.5
                    },
                    series: {
                        dataLabels: {
                            enabled: true,                            
                            borderColor: '#AAA',
                            y: -23
                        }
                    }
                },
                series: [{
                    name: 'Positiva',
                    data: <%=ChartDataLinearPos %>
                    }, {
                        name: 'Negativa',
                        data: <%=ChartDataLinearNeg %>
                        }]
            });
        });
    </script>
</asp:Content>
