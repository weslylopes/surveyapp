<%@ Page Title="" Language="C#" MasterPageFile="~/ADM/MasterAdm.Master" AutoEventWireup="true" CodeBehind="WFChart02.aspx.cs" Inherits="CamadaWEB.ADM.WFChart02" %>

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
            <div class="row well">
                <div class="col-md-3">
                    <div class="form-group">
                        <label class="col-md-12 text-left" for="ddlEstado">Ano:</label>
                        <div class="col-md-12">
                            <asp:DropDownList ID="ddlAno" name="ddlAno" class="form-control" runat="server" AutoPostBack="true">
                                <asp:ListItem Value="2015">2015</asp:ListItem>
                                <asp:ListItem Value="2016">2016</asp:ListItem>
                                <asp:ListItem Value="2017">2017</asp:ListItem>
                                <asp:ListItem Value="2018">2018</asp:ListItem>
                                <asp:ListItem Value="2019">2019</asp:ListItem>
                                <asp:ListItem Value="2020">2020</asp:ListItem>
                                <asp:ListItem Value="2021">2021</asp:ListItem>
                                <asp:ListItem Value="2022">2022</asp:ListItem>
                                <asp:ListItem Value="2023">2023</asp:ListItem>
                                <asp:ListItem Value="2024">2024</asp:ListItem>
                                <asp:ListItem Value="2025">2025</asp:ListItem>
                                <asp:ListItem Value="2026">2026</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="col-md-3">
                    <div class="form-group">
                        <label class="col-md-12 text-left" for="ddlEstado">Função:</label>
                        <div class="col-md-12">
                            <asp:DropDownList ID="ddlObjeto" name="ddlObjeto" class="form-control" runat="server" AutoPostBack="true">
                                <asp:ListItem Value="Atendente">Atendente</asp:ListItem>
                                <asp:ListItem Value="Caixa">Caixa</asp:ListItem>
                                <asp:ListItem Value="Todos">Todos</asp:ListItem>
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
            </div>
            
            <div class="row well">
                <div class="col-md-12">
                    <fieldset>
                        <legend>Média de estrelas em Barras
                            <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                        </legend>
                        <div id="containerBarra" style="min-width: 310px; height: 400px; margin: 0 auto"></div>
                    </fieldset>
                </div>

            </div>
            <div class="row well">
                <div class="col-md-12">
                    <fieldset>
                        <legend>Média de Estrelas Linear
                            <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                        </legend>
                        <div id="containerLinear" style="min-width: 310px; height: 400px; margin: 0 auto"></div>
                    </fieldset>
                </div>

            </div>
            <div class="row">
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
                </div>
            <div>
                <div class="col-md-12">
                    <fieldset>
                        <legend>Estatísticas de Funcionários
                            <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                        </legend>
                        <asp:DataList ID="lsvHumorFunci" runat="server" RepeatColumns="2">
                            <ItemTemplate>
                                <div class="well well-small" style="margin-right: 20px">

                                    
                                    <div class="media-body">
                                        
                                        <div class="col-md-12 col-xs-12 well">
                                            <div class="col-md-4 col-xs-12">
                                                <a class="media-left">
                                                    <asp:Image ID="imgFuncionario" ImageUrl='<%# Eval("_Foto","~/ADM/assets/img/func/ImgFinal/{0}") %>' 
                                                        runat="server" CssClass="col-md-12 col-xs-12 col-sm-11 img-circle"  />
                                                </a>
                                            </div>
                                            <div class="col-md-8 col-xs-12">
                                                <p>
                                                    <strong>
                                                        <asp:Label ID="lblNomeFunc" runat="server" Text='<%# Eval("_NomeFunc") %>'></asp:Label>
                                                    </strong>
                                                    <span class="pull-right text-muted">
                                                        <asp:Label ID="lblFuncaoFunc" runat="server" Text='<%# Eval("_NumPesquisa") %>'></asp:Label>
                                                    </span>
                                                </p>
                                        </div>
                                        </div>
                                        <div class="col-md-12 col-xs-12">
                                            <a>
                                                <%-------------------------------------------------------------------------%>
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
                                                            <div id="Div1" runat="server" style='<%# Eval("styleExelente") %>' class="progress-bar progress-bar-info" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2 col-xs-2 ">
                                                        <span class="pull-left text-muted">
                                                            <asp:Label ID="lblPctExcelente" CssClass="label label-info" runat="server" Text='<%# Eval("labelPctExcelente") %>'></asp:Label>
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
                                                            <div id="Div2" runat="server" style='<%# Eval("styleBom") %>' class="progress-bar progress-bar-success" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2 col-xs-2 ">
                                                        <span class="pull-left text-muted">
                                                            <asp:Label ID="lblPctBom" CssClass="label label-success" runat="server" Text='<%# Eval("labelPctBom") %>'></asp:Label>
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
                                                            <div id="Div3" runat="server" style='<%# Eval("styleRuin") %>' class="progress-bar progress-bar-warning" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                                
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2 col-xs-2 ">
                                                        <span class="pull-left text-muted">
                                                            <asp:Label ID="lblPctRuin" CssClass="label label-warning" runat="server" Text='<%# Eval("labelPctRuin") %>'></asp:Label>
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
                                                            <div id="Div4" runat="server" style='<%# Eval("styleMuitoRuin") %>' class="progress-bar progress-bar-danger" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2 col-xs-2 ">
                                                        <span class="pull-left text-muted">
                                                            <asp:Label ID="lblPctPositivo" CssClass="label label-danger" runat="server" Text='<%# Eval("labelPctMuitoRuin") %>'></asp:Label>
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
                                                            <div id="Div5" runat="server" style='<%# Eval("styleEstrela") %>' class="progress-bar progress-bar-striped" role="progressbar" aria-valuenow="50" aria-valuemin="0" aria-valuemax="50">
                                                            </div>
                                                        </div>
                                                    </div>
                                                    <div class="col-md-2 col-xs-2 ">
                                                        <span class="pull-left text-muted">
                                                            <asp:Label ID="lblPctEstrela" CssClass="label label-primary" runat="server" Text='<%# Eval("labelPctEstrela") %>'></asp:Label>
                                                        </span>
                                                    </div>
                                                </div>
                                            </a>
                                        </div>
                                    </div>
                                </div>

                            </ItemTemplate>
                        </asp:DataList>
                    </fieldset>
                </div>

            </div>
        </div>
    </div>

    <script type="text/javascript">
        $(function () {
            $('#containerBarra').highcharts({
                chart: {
                    type: 'column'
                },
                title: {
                    text: 'Média das Estrelas de Funcionários/Mês'
                },
                subtitle: {
                    text: 'Fonte: SISREPORT.COM.BR'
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
                    ],
                    crosshair: true
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Média (m)'
                    }
                },
                tooltip: {
                    headerFormat: '<span style="font-size:10px">{point.key}</span><table>',
                    pointFormat: '<tr><td style="color:{series.color};padding:0">{series.name}: </td>' +
                        '<td style="padding:0"><b>{point.y:.1f} m</b></td></tr>',
                    footerFormat: '</table>',
                    shared: true,
                    useHTML: true
                },
                plotOptions: {
                    column: {
                        pointPadding: 0.1,
                        borderWidth: 0
                    }
                },
                series: [<%=Series1 %>]
                //    {
                //    name: 'Tokyo',
                //    data: [49.9, 71.5, 106.4, 129.2, 144.0, 176.0, 135.6, 148.5, 50, 11]

                //}, {
                //    name: 'New York',
                //    data: [83.6, 78.8, 98.5, 93.4, 106.0, 84.5, 105.0, 104.3, 91.2, 83.5, 106.6, 92.3]

                //}, {
                //    name: 'London',
                //    data: [48.9, 38.8, 39.3, 41.4, 47.0, 48.3, 59.0, 59.6, 52.4, 65.2, 59.3, 51.2]

                //}, {
                //    name: 'Berlin',
                //    data: [42.4, 33.2, 34.5, 39.7, 52.6, 75.5, 57.4, 60.4, 47.6, 39.1, 46.8, 51.1]

                //}
                //]
            });
        });
        //===================================================================================================
        $(function () {
            $('#containerLinear').highcharts({
                title: {
                    text: 'Média das Estrelas de Funcionários/Mês',
                    x: -20 //center
                },
                subtitle: {
                    text: 'Fonte: SISREPORT.COM.BR',
                    x: -20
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
                    ], crosshair: true
                },
                yAxis: {
                    min: 0,
                    title: {
                        text: 'Média (m)'
                    },
                    plotLines: [{
                        value: 0,
                        width: 1,
                        color: '#808080'
                    }]
                },
                tooltip: {
                    valueSuffix: ' Média'
                },
                legend: {
                    layout: 'horizontal',
                    align: 'center',
                    verticalAlign: 'bottom',
                    floating: false,
                    itemMarginTop: 0
                },
                series: [<%=Series2 %>]
                //    [{
                //    name: 'Tokyo',
                //    data: [7.0, 6.9, 9.5, 14.5, 18.2, 21.5, 25.2, 26.5, 23.3, 18.3, 13.9, 9.6]
                //}, {
                //    name: 'New York',
                //    data: [-0.2, 0.8, 5.7, 11.3, 17.0, 22.0, 24.8, 24.1, 20.1, 14.1, 8.6, 2.5]
                //}, {
                //    name: 'Berlin',
                //    data: [-0.9, 0.6, 3.5, 8.4, 13.5, 17.0, 18.6, 17.9, 14.3, 9.0, 3.9, 1.0]
                //}, {
                //    name: 'London',
                //    data: [3.9, 4.2, 5.7, 8.5, 11.9, 15.2, 17.0, 16.6, 14.2, 10.3, 6.6, 4.8]
                //}, {
                //    name: 'teste',
                //    data: [0, 0, 0, 0, 10.9, 12.2, 10.0, 16.6, 0, 0, 0, 0]
                //}]
            });
        });
    </script>
</asp:Content>
