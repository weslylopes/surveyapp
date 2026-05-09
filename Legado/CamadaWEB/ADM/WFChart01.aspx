<%@ Page Title="" Language="C#" MasterPageFile="~/ADM/MasterAdm.Master" AutoEventWireup="true" CodeBehind="WFChart01.aspx.cs" Inherits="CamadaWEB.ADM.WFChart01" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script src="assets/js/Chart.js"></script>
    <style>
        @media (min-width: 992px)
        {
            .col-md-6
            {
                width: 49%;
            }
        }
        h6{
            margin-top: 0px !important;
            margin-bottom: 0px !important;
        }
    </style>


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row well well-sm">
        <%--------------------------------------------------------------------------------------%>
        <fieldset>
            <legend>Analítico de Funcionários   
                <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>                         
            </legend>
            <div class="row">
            <div class="col-md-8">
                <div class="col-md-3">
                    <a class="pull-left">
                        <asp:Image ID="imgFuncionario" runat="server" CssClass="img-circle" BorderStyle="Dashed" Width="150px" />
                        <asp:Label ID="lblIdFuncioanrio" runat="server" Text="" Visible="false"></asp:Label>
                    </a>
                </div>
                <div class="col-md-9">
                    <div class="form-group">
                        <label class="col-md-3 text-left" for="txtSobrenome">Nome:</label>
                        <h3><strong>
                            <asp:Label ID="lblNomeFuncioanrio" runat="server" Text=""></asp:Label></strong></h3>
                    </div>
                    <div class="form-group">
                        <label class="col-md-3 text-left" for="txtSobrenome">Profissão:</label>
                        <h4>
                            <asp:Label ID="lblProfissao" runat="server" Text=""></asp:Label></h4>
                    </div>
                    <div class="form-group">
                        <label class="col-md-3 text-left" for="txtSobrenome">Função:</label>
                        <h4>
                            <asp:Label ID="lblFuncao" runat="server" Text=""></asp:Label></h4>
                    </div>

                    <h4 class="media-heading">
                        <strong></strong>
                    </h4>
                </div>

            </div>
            <div class="col-md-4">
                <div class="row">
                    <ul class="nav">
                        <li class="dropdown">
                            <asp:LinkButton ID="lbtSelectFuncionario" runat="server" class="dropdown-toggle pull-right" OnClick="lbtSelectFuncionario_Click">                                   
                                        Selecionar Funcionário <i class="fa fa-user fa-3x"></i> <i class="fa fa-caret-down"></i>
                            </asp:LinkButton>
                        </li>
                    </ul>
                </div>
                

            </div>
            </div>
            <div class="row">
                    <div class="col-md-4">
                        <div class="col-md-4">
                            <label for="dtp_input2" class="control-label text-left">Data Inicial:</label>
                        </div>
                        <div class="col-md-4">
                                <asp:DropDownList ID="ddlDataDiaInicial" class="form-control"  runat="server">
                                    <asp:ListItem Selected="True">01</asp:ListItem>
                                    <asp:ListItem>02</asp:ListItem>
                                    <asp:ListItem>03</asp:ListItem>
                                    <asp:ListItem>04</asp:ListItem>
                                    <asp:ListItem>05</asp:ListItem>
                                    <asp:ListItem>06</asp:ListItem>
                                    <asp:ListItem>07</asp:ListItem>
                                    <asp:ListItem>08</asp:ListItem>
                                    <asp:ListItem>09</asp:ListItem>
                                    <asp:ListItem>10</asp:ListItem>
                                    <asp:ListItem>11</asp:ListItem>
                                    <asp:ListItem>12</asp:ListItem>
                                    <asp:ListItem>13</asp:ListItem>
                                    <asp:ListItem>14</asp:ListItem>
                                    <asp:ListItem>15</asp:ListItem>
                                    <asp:ListItem>16</asp:ListItem>
                                    <asp:ListItem>17</asp:ListItem>
                                    <asp:ListItem>18</asp:ListItem>
                                    <asp:ListItem>19</asp:ListItem>
                                    <asp:ListItem>20</asp:ListItem>
                                    <asp:ListItem>21</asp:ListItem>
                                    <asp:ListItem>22</asp:ListItem>
                                    <asp:ListItem>23</asp:ListItem>
                                    <asp:ListItem>24</asp:ListItem>
                                    <asp:ListItem>25</asp:ListItem>
                                    <asp:ListItem>26</asp:ListItem>
                                    <asp:ListItem>27</asp:ListItem>
                                    <asp:ListItem>28</asp:ListItem>
                                    <asp:ListItem>29</asp:ListItem>
                                    <asp:ListItem>30</asp:ListItem>
                                    <asp:ListItem>31</asp:ListItem>
                                </asp:DropDownList>
                        </div>
                        <div class="col-md-4">
                                <asp:DropDownList ID="ddlDataMesInicial" class="form-control"  runat="server">
                                    <asp:ListItem Selected="True" Value="01">JAN</asp:ListItem>
                                    <asp:ListItem Value="02">FEV</asp:ListItem>
                                    <asp:ListItem Value="03">MAR</asp:ListItem>
                                    <asp:ListItem Value="04">ABR</asp:ListItem>
                                    <asp:ListItem Value="05">MAI</asp:ListItem>
                                    <asp:ListItem Value="06">JUN</asp:ListItem>
                                    <asp:ListItem Value="07">JUL</asp:ListItem>
                                    <asp:ListItem Value="08">AGO</asp:ListItem>
                                    <asp:ListItem Value="09">SET</asp:ListItem>
                                    <asp:ListItem Value="10">OUT</asp:ListItem>
                                    <asp:ListItem Value="11">NOV</asp:ListItem>
                                    <asp:ListItem Value="12">DEZ</asp:ListItem>
                                </asp:DropDownList>
                            
                        </div>
                        

                    </div>
                    <div class="col-md-4">
                        <div class="col-md-4">
                            <label for="dtp_input2" class="control-label text-left">Data Final:</label>
                        </div>
                        
                        <div class="col-md-4">
                                                          
                                <asp:DropDownList ID="ddlDataDiaFinal" class="form-control"  runat="server">
                                    <asp:ListItem>01</asp:ListItem>
                                    <asp:ListItem>02</asp:ListItem>
                                    <asp:ListItem>03</asp:ListItem>
                                    <asp:ListItem>04</asp:ListItem>
                                    <asp:ListItem>05</asp:ListItem>
                                    <asp:ListItem>06</asp:ListItem>
                                    <asp:ListItem>07</asp:ListItem>
                                    <asp:ListItem>08</asp:ListItem>
                                    <asp:ListItem>09</asp:ListItem>
                                    <asp:ListItem>10</asp:ListItem>
                                    <asp:ListItem>11</asp:ListItem>
                                    <asp:ListItem>12</asp:ListItem>
                                    <asp:ListItem>13</asp:ListItem>
                                    <asp:ListItem>14</asp:ListItem>
                                    <asp:ListItem>15</asp:ListItem>
                                    <asp:ListItem>16</asp:ListItem>
                                    <asp:ListItem>17</asp:ListItem>
                                    <asp:ListItem>18</asp:ListItem>
                                    <asp:ListItem>19</asp:ListItem>
                                    <asp:ListItem>20</asp:ListItem>
                                    <asp:ListItem>21</asp:ListItem>
                                    <asp:ListItem>22</asp:ListItem>
                                    <asp:ListItem>23</asp:ListItem>
                                    <asp:ListItem>24</asp:ListItem>
                                    <asp:ListItem>25</asp:ListItem>
                                    <asp:ListItem>26</asp:ListItem>
                                    <asp:ListItem>27</asp:ListItem>
                                    <asp:ListItem>28</asp:ListItem>
                                    <asp:ListItem>29</asp:ListItem>
                                    <asp:ListItem>30</asp:ListItem>
                                    <asp:ListItem Selected="True">31</asp:ListItem>
                                </asp:DropDownList>
                            
                        </div>
                        <div class="col-md-4">
                            
                                <asp:DropDownList ID="ddlDataMesFinal" class="form-control"  runat="server">
                                    <asp:ListItem Value="01">JAN</asp:ListItem>
                                    <asp:ListItem Value="02">FEV</asp:ListItem>
                                    <asp:ListItem Value="03">MAR</asp:ListItem>
                                    <asp:ListItem Value="04">ABR</asp:ListItem>
                                    <asp:ListItem Value="05">MAI</asp:ListItem>
                                    <asp:ListItem Value="06">JUN</asp:ListItem>
                                    <asp:ListItem Value="07">JUL</asp:ListItem>
                                    <asp:ListItem Value="08">AGO</asp:ListItem>
                                    <asp:ListItem Value="09">SET</asp:ListItem>
                                    <asp:ListItem Value="10">OUT</asp:ListItem>
                                    <asp:ListItem Value="11">NOV</asp:ListItem>
                                    <asp:ListItem Selected="True" Value="12">DEZ</asp:ListItem>
                                </asp:DropDownList>
                            
                        </div>
                        

                    </div>
                    <div class="col-md-4">
                        <div class="col-md-8">
                            <div class="col-md-3">
                                <label for="dtp_input2" class="control-label text-left">ANO:</label>                                
                            </div>
                            <div class="col-md-9">
                                <asp:DropDownList ID="ddlDataAno" class="form-control"  runat="server">
                                    <asp:ListItem Selected="True" >2015</asp:ListItem>
                                    <asp:ListItem>2016</asp:ListItem>
                                    <asp:ListItem>2017</asp:ListItem>
                                    <asp:ListItem>2018</asp:ListItem>
                                    <asp:ListItem>2019</asp:ListItem>
                                    <asp:ListItem>2020</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <asp:Button ID="btnFiltraData" CssClass="btn btn-info bottom" runat="server" Text="Filtrar"
                             OnClick="btnFiltraData_Click" />
                        </div>
                        
                    </div>
                </div>

        </fieldset>
        <%----------------------------------------------------------------------------------------%>
    </div>

    

    <div class="row">
        <div class="col-md-6 ">
            <div class="row well">
                <div class="col-md-12">
                    <fieldset>
                        <legend>Indicações por período
                            <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                        </legend>
                        <div id="container4" style="min-width: 310px; max-height: 400px; max-width: 600px; margin: 0 auto"></div>
                    </fieldset>
                </div>

            </div>
            <div class="row well">
                <fieldset>
                    <legend>Média de estrelas linear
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
            <div class="row well">
                <fieldset>
                    <legend>Média de avaliações de Humor
                        <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                    </legend>
                    <ul class="media-list">
                        <li class="media" style="background-color: white;">
                            <div class="media-body">
                                <asp:ListView ID="lsvHumorFunc" runat="server">
                                    <ItemTemplate>

                                        <div class="media-body">
                                            <p class="text-center text-muted">
                                                <span>
                                                    <asp:Label ID="lblFuncaoFunc" runat="server" Text='<%# Eval("_NumPesquisa") %>'></asp:Label>
                                                </span>
                                            </p>
                                            <div>
                                                <a>
                                                    <div class="row">
                                                        <div class="col-md-1">
                                                            <div class="text-center">
                                                                <img src="../APP/images/team/Excelente36.jpg" class="img-circle " alt="Alternate Text" />
                                                                <div class="caption">
                                                                    <h6>Ótimo</h6>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        

                                                        <div class="col-md-8">
                                                            <div class="progress progress-striped active">
                                                                <div id="Div1" runat="server" style='<%# Eval("styleExelente") %>' class="progress-bar progress-bar-info" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <span class="pull-left text-muted">
                                                                <asp:Label ID="lblPctExcelente"  CssClass="label label-info" runat="server" Text='<%# Eval("labelPctExcelente") %>'></asp:Label>
                                                            </span>
                                                        </div>
                                                    </div>
                                                    <%------------------------------------------------------------------------%>
                                                    <div class="row">
                                                        <div class="col-md-1">
                                                            <div class="text-center">
                                                            <img src="../APP/images/team/Bom36.jpg" class="img-circle " alt="Alternate Text" />
                                                            <div class="caption">
                                                                    <h6>Bom</h6>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-8">
                                                            <div class="progress progress-striped active">
                                                                <div id="Div2" runat="server" style='<%# Eval("styleBom") %>' class="progress-bar progress-bar-success" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <span class="pull-left text-muted">
                                                                <asp:Label ID="lblPctBom" runat="server"  CssClass="label label-success" Text='<%# Eval("labelPctBom") %>'></asp:Label>
                                                            </span>
                                                        </div>
                                                    </div>
                                                    <%-------------------------------------------------------------------------------%>
                                                    <div class="row">
                                                        <div class="col-md-1">
                                                            <div class="text-center">
                                                            <img src="../APP/images/team/Medio36.jpg" class="img-circle " alt="Alternate Text" />
                                                            <div class="caption">
                                                                    <h6>Mau</h6>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-8">
                                                            <div class="progress progress-striped active">
                                                                <div id="Div3" runat="server" style='<%# Eval("styleRuin") %>' class="progress-bar progress-bar-warning" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <span class="pull-left text-muted">
                                                                <asp:Label ID="lblPctRuin" runat="server" CssClass="label label-warning" Text='<%# Eval("labelPctRuin") %>'></asp:Label>
                                                            </span>
                                                        </div>
                                                    </div>
                                                    <%-----------------------------------------------------------------------------%>
                                                    <div class="row">
                                                        <div class="col-md-1">
                                                            <div class="text-center">
                                                            <img src="../APP/images/team/MuitoRuin36.jpg" class="img-circle " alt="Alternate Text" />
                                                            <div class="caption">
                                                                    <h6>Péssimo</h6>
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-8">
                                                            <div class="progress progress-striped active">
                                                                <div id="Div4" runat="server" style='<%# Eval("styleMuitoRuin") %>' class="progress-bar progress-bar-danger" role="progressbar" aria-valuenow="60" aria-valuemin="0" aria-valuemax="100">
                                                                </div>
                                                            </div>
                                                        </div>
                                                        <div class="col-md-2">
                                                            <span class="pull-left text-muted">
                                                                <asp:Label ID="lblPctPositivo" runat="server" CssClass="label label-danger" Text='<%# Eval("labelPctMuitoRuin") %>'></asp:Label>
                                                            </span>
                                                        </div>
                                                    </div>
                                                   
                                                </a>
                                            </div>
                                        </div>

                                    </ItemTemplate>
                                </asp:ListView>
                            </div>
                        </li>
                    </ul>
                </fieldset>
            </div>
        </div>

        <div class="col-md-6 pull-right">
            <div class="row well">
                <fieldset>
                    <legend>Média de estrelas por período
                        <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                    </legend>
                    <div id="container3"></div>
                    <div id="sliders">
                        <table>
                            <tr>
                                <td>Ângulo Alpha</td>
                                <td>
                                    <input id="R0" type="range" min="0" max="45" value="15" />
                                    <span id="R0-value" class="value"></span></td>

                                <td></td>
                                <td>Ângulo Beta</td>
                                <td>
                                    <input id="R1" type="range" min="0" max="45" value="15" />
                                    <span id="R1-value" class="value"></span></td>
                            </tr>
                        </table>
                    </div>
                </fieldset>
            </div>
            <div class="row well">
                <fieldset>
                    <legend>Relacionados
                        <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
                    </legend>
                    <ul class="media-list">
                        <asp:ListView ID="lstRelacioandos" runat="server">
                            <ItemTemplate>
                                <li class="media">
                                    <a >
                                        <div class="row">
                                            <div class="col-md-3">
                                                <asp:Image ID="imgFuncionario" ImageUrl='<%# Eval("_Foto","~/ADM/assets/img/func/ImgFinal/{0}") %>' Width="150px" runat="server" CssClass="img-circle" BorderStyle="Dashed" />
                                                <%--<div class="media-body">--%>
                                                <%--</div>
                                                <div class="col-md-4">--%>
                                            </div>
                                            <div class="col-md-8">
                                                <div id='<%# Eval("_IdPizza") %>' style="width: 350px; height: 250px;  margin: 0px 0px 0px 27px"></div>

                                                <%--<h4 class="media-heading">Media heading</h4>
                                                    <p>                                                        
                                                        <span class="pull-right text-muted">
                                                            <asp:Label ID="lblFuncaoFunc" runat="server" Text='<%# Eval("_NumPesquisa") %>'></asp:Label>
                                                        </span>
                                                    </p>--%>
                                            </div>
                                        </div>
                                        <%--</div>--%>
                                    </a>
                                </li>
                                <li class="divider"></li>
                                <script>
                                    $(function () {
                                        var getColor = {
                                            'SIM': '#1D83F7',
                                            'NAO': '#F7371D'
                                        };
                                        $(document).ready(function () {

                                            // Build the chart
                                            $('<%# Eval("_IdPizzaScript") %>').highcharts({
                                                chart: {
                                                    type: 'pie',
                                                    options3d: {
                                                        enabled: true,
                                                        alpha: 45,
                                                        beta: 0
                                                    }
                                                    
                                                },

                                                legend: {
                                                    title: {
                                                        text: 'Total: <%# Eval("_IdTotalIndic") %><br/><span style="font-size: 9px; color: #666; font-weight: normal">(Avaliações)</span>',
                                                        style: {
                                                            fontStyle: 'italic'
                                                        }
                                                    },
                                                    layout: 'vertical',
                                                    align: 'left',
                                                    verticalAlign: 'bottom',
                                                    x: -10,
                                                    y: 0
                                                },

            
                                                title: {
                                                    text: '<%# Eval("_NomeFunc") %>'
                                                },
                                                tooltip: {
                                                    pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                                                },
                   
                                                plotOptions: {
                                                    pie: {
                                                        allowPointSelect: true,
                                                        cursor: 'pointer',
                                                        depth: 35,
                                                        dataLabels: {
                                                            enabled: true,
                                                            format: '<b>{point.name}</b>: {point.y}<br/> {point.percentage:.1f} %  ',
                                                            style: {
                                                                color: (Highcharts.theme &&                       Highcharts.theme.contrastTextColor) || 'black'
                                                            }
                                                        },
                                                        showInLegend: true
                                                    }
                                                },
                                                series: [{
                                                    type: 'pie',
                                                    name: 'Browser share',
                                                    data: [
                                                        {
                                                            name: 'SIM',
                                                            y: <%# Eval("_Sim") %>,
                                                            color: getColor['SIM']
                                                        }, {
                                                            name: 'NÃO',
                                                            y: <%# Eval("_Nao") %>,
                                                            color: getColor['NAO'],
                                                            sliced: true,
                                                            selected: true
                                                        }
                    
                                                    ]
                                                }]
                                            });
                                        });

                                    });
                                </script>
                                
                            </ItemTemplate>
                        </asp:ListView>
                    </ul>
                </fieldset>
            </div>
        </div>
    </div>

    <script>
        
        //----------------------------------------------------------------------------------
        $(function () {
            // Set up the chart
            var chart = new Highcharts.Chart({
                chart: {
                    renderTo: 'container3',
                    type: 'column',
                    margin: 75,
                    options3d: {
                        enabled: true,
                        alpha: 15,
                        beta: 15,
                        depth: 50,
                        viewDistance: 25
                    }
                },
                title: {
                    text: 'Média mensal de estrelas em barras'
                },
                subtitle: {
                    text: 'Fonte: SISREPORT.COM.BR'
                },
                xAxis: {
                    categories: <%=ChartCategoria %>,
                    //categories: [
                    //    'Jan',
                    //    'Fev',
                    //    'Mar',
                    //    'Abr',
                    //    'Mai',
                    //    'Jun',
                    //    'Jul',
                    //    'Ago',
                    //    'Set',
                    //    'Out',
                    //    'Nov',
                    //    'Dez'
                    //],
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
                        depth: 25
                    }
                },
                series: [{
                    name: '<%=ChartName%>',
                    data: <%=ChartData %>
                    //name: 'Population',
                    //data: [29.9, 71.5, 106.4, 129.2, 144.0, 176.0, 135.6, 148.5, 216.4, 194.1, 95.6, 54.4]
                    }]
            });

            function showValues() {
                $('#R0-value').html(chart.options.chart.options3d.alpha);
                $('#R1-value').html(chart.options.chart.options3d.beta);
            }

            // Activate the sliders
            $('#R0').on('change', function () {
                chart.options.chart.options3d.alpha = this.value;
                showValues();
                chart.redraw(false);
            });
            $('#R1').on('change', function () {
                chart.options.chart.options3d.beta = this.value;
                showValues();
                chart.redraw(false);
            });

            showValues();
        });

        //-----------------------------------------------------------------------------
        $(function () {
            var getColor = {
                'SIM': '#1D83F7',
                'NAO': '#F7371D'
            };
            $(document).ready(function () {

                // Build the chart
                $('#container4').highcharts({
                    chart: {
                        type: 'pie',
                        options3d: {
                            enabled: true,
                            alpha: 45,
                            beta: 0
                        }
                    },

                    legend: {
                        title: {
                            text: 'Total: <%=ChartPieTotal %><br/><span style="font-size: 9px; color: #666; font-weight: normal">(Avaliações)</span>',
                            style: {
                                fontStyle: 'italic'
                            }
                        },
                        layout: 'vertical',
                        align: 'right',
                        verticalAlign: 'top',
                        x: -10,
                        y: 100
                    },
            
                    title: {
                        text: 'Média percentual de indicação da empresa'
                    },
                    subtitle: {
                        text: 'Fonte: SISREPORT.COM.BR'
                    },
                    tooltip: {
                        pointFormat: '{series.name}: <b>{point.percentage:.1f}%</b>'
                    },
                   
                    plotOptions: {
                        pie: {
                            allowPointSelect: true,
                            cursor: 'pointer',
                            depth: 35,
                            dataLabels: {
                                enabled: true,
                                format: '<b>{point.name}</b>: {point.y}<br/> {point.percentage:.1f} %  ',
                                style: {
                                    color: (Highcharts.theme &&                       Highcharts.theme.contrastTextColor) || 'black'
                                }
                            },
                            showInLegend: true
                        }
                    },
                    series: [{
                        type: 'pie',
                        name: 'Porcentagem',
                        data: [
                            {
                                name: 'SIM',
                                y: <%=ChartPieSim %>,
                                color: getColor['SIM']
                            }, {
                                name: 'NÃO',
                                y: <%=ChartPieNao %>,
                                color: getColor['NAO'],
                                sliced: true,
                                selected: true
                            }
                    
                        ]
                    }]
                });
            });

        });
            //-------------------------chart linear---------------------------------------------
        $(function () {
            $('#containerLinear').highcharts({
                title: {
                    text: 'Média mensal de estrelas em linha',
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
                    ]
                },
                yAxis: {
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
                plotOptions: {
                    series: {
                        dataLabels: {
                            enabled: true,                            
                            borderColor: '#AAA',
                            y: -23
                        }
                    }
                },
                legend: {
                    layout: 'horizontal',
                    align: 'center',
                    verticalAlign: 'bottom',
                    floating: false,
                    itemMarginTop: 0
                },
                series: [<%=ChartDataLinear %>]   
                
            });
        });
          
    </script>



    <div class="modal fade" id="modalBuscaPaciente" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">

                    <h4>
                        <label>Selecionar Funcionário</label></h4>
                    <div class="form-group" style="height: 37px; margin-bottom: 0px;">
                        <label class="col-md-5 control-label" for="txtBuscaFuncionario">Nome do Funcionario:</label>
                        <div class="col-md-7 col-xs-7">
                            <div class="input-group">
                                <asp:TextBox ID="txtNomeFuncionarioMoldal" runat="server" class="form-control" placeholder="Digite o nome do paciente" name="txtBuscaFuncionario"></asp:TextBox>
                                <span class="input-group-addon">
                                    <asp:LinkButton ID="lbtnBuscarFuncionarioMoldal" runat="server" OnClick="lbtnBuscarFuncionarioMoldal_Click">
                                                <i class="glyphicon glyphicon-search"></i>
                                    </asp:LinkButton>
                                </span>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-body" style="margin-top: -18px;">
                    <div class="list-group">
                        <a href="#" class="list-group-item active"></a>
                        <div class="list-group-item">
                            <div class="row">
                                <div class="col-md-12 column">
                                    <asp:GridView ID="gvFuncionario" AutoGenerateColumns="False" CssClass="table table-hover table-striped "
                                        OnRowCommand="gvFuncionario_RowCommand" DataKeyNames="_IdFuncionario" runat="server">
                                        <Columns>
                                            <asp:BoundField DataField="_IdFuncionario" HeaderText="ID" Visible="false" />
                                            <asp:BoundField DataField="_Nome" HeaderText="Nome" />
                                            <asp:BoundField DataField="_Profissao" HeaderText="Profissão" ItemStyle-CssClass="  hidden-xs hidden-sm" HeaderStyle-CssClass="  hidden-xs hidden-sm" />
                                            <asp:BoundField DataField="_Funcao" HeaderText="Função" ItemStyle-CssClass=" hidden-xs hidden-sm" HeaderStyle-CssClass=" hidden-xs hidden-sm"/>
                                            <asp:ButtonField Text="Selecionar" />
                                        </Columns>
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                        <a href="#" class="list-group-item active"></a>
                    </div>

                </div>
                <div class="modal-footer" style="margin-top: -39px;">
                    <asp:Button ID="btnCancelarBuscaPaciente" class="btn btn-default" runat="server" Text="Cancelar" OnClick="btnCancelarBuscaPaciente_Click" />
                    <%--<button type="button"  data-dismiss="modal"><font><font>Fechar</font></font></button>--%>
                </div>
            </div>

        </div>

    </div>
</asp:Content>
