<%@ Page Title="" Language="C#" MasterPageFile="~/APP/Master.Master" AutoEventWireup="true" CodeBehind="AgradecimentoPromocaoAPP.aspx.cs" Inherits="CamadaWEB.APP.AgradecimentoPromocaoAPP" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <style>
        

        div#teclas
        {
            border: 1px double rgb(180, 208, 162);
            width: 125px;
            border-radius: 21px;
        }

            div#teclas ul
            {
                width: 120px;
                text-align: center;
                height: 42px;
            }

            div#teclas li
            {
                display: inline;
                border: 1px dotted white;
                padding: 5px;
                line-height: 46px;
                margin: 4px;
            }

                div#teclas li:active
                {
                    background-color: rgba(116, 175, 182, 0.74);
                    zoom: 1.1;
                    margin-top: 2px;
                }



                div#teclas li a
                {
                    text-align: center;
                    font-weight: bold;
                    font-size: 18px;
                    font-family: Verdana, Arial, Helvetica;
                    text-decoration: underline;
                }

                    div#teclas li a.esconde
                    {
                        color: white;
                    }

                    div#teclas li a.mostra
                    {
                        color: white;
                    }

        
    </style>

    <script>
        var campo = 'ContentPlaceHolder1_txtNumeroCel'; //nome do campo que receberá os caracteres do teclado. Normalmente um campo input type="password"

        function init() {

            var teclas = $('teclas').getElementsByTagName('a'); //pego todos os elementos link dentro do div teclas
            var i;
            for (i = 0; i < teclas.length; i++) {
                var click = function (v) {
                    $(campo).value += teclas[v].firstChild.data; //passo o valor do link para o campo do formulário
                    //sorteio();
                };
                addEvent(teclas[i], "click", click.bind(this, i)); //atribuo o evento onclick dos links
                addEvent(teclas[i], "mouseover", esconde); //atribuo o evento onmouseover dos links, fazendo com que os números desapareçam
                addEvent(teclas[i], "mouseout", mostra); //atribuo o evento onmouseout dos links, fazendo com que os números reapareçam
            }
        }


        function esconde() {
            var teclas = $('teclas').getElementsByTagName('a');
            var i;
            for (i = 0; i < teclas.length; i++) {
                teclas[i].className = 'esconde';
            }
        }
        function mostra() {
            var teclas = $('teclas').getElementsByTagName('a');
            var i;
            for (i = 0; i < teclas.length; i++) {
                teclas[i].className = 'mostra';
            }
        }

        function $(e) {
            return document.getElementById(e);
        }
        var $A = Array.from = function (iterable) {
            if (!iterable) return [];
            if (iterable.toArray) {
                return iterable.toArray();
            } else {
                var results = [];
                for (var i = 0; i < iterable.length; i++)
                    results.push(iterable[i]);
                return results;
            }
        };
        Function.prototype.bind = function () {
            var __method = this, args = $A(arguments), object = args.shift();
            return function () {
                return __method.apply(object, args.concat($A(arguments)));
            };
        };
        //Fim do trecho de código criado por Wilker
        function addEvent(obj, evType, fn) {
            if (typeof obj == "string") {
                if (null == (obj = document.getElementById(obj))) {
                    throw new Error("Elemento HTML não encontrado. Não foi possível adicionar o evento.");
                }
            }
            if (obj.attachEvent) {
                return obj.attachEvent(("on" + evType), fn);
            } else if (obj.addEventListener) {
                return obj.addEventListener(evType, fn, true);
            } else {
                throw new Error("Seu browser não suporta adição de eventos.");
            }
        }
        addEvent(window, 'load', init); //adiciono a função init ao evento onload da página

        //function Redirecionar() {
        //    //setTimeout("document.location.href = 'http://www.msdn.com.br';", 10000);
        //    window.setTimeout("location.href = '/APP/IndexAPP.aspx'", 2500)
        //}

    </script>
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
                    <div class="col-md-12 col-sm-12">
                        <div class="alert alert-danger alert-dismissible" role="alert" visible="false" runat="server" id="divAlert">
                            <button type="button" class="close fa-2x" data-dismiss="alert" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                            <strong>Ops!</strong> Insira um número de telefone.
                        
                        </div>
                    </div>
                </div>

                <div class="row" style="padding-bottom:5%;">
                    <div class="col-md-6 col-sm-6 col-xs-12">
                        <div class="form-group">
                            <h3>
                                <label class="col-md-12 col-xs-12 text-left" style="color:white;" for="txtNome">Telefone:</label></h3>
                            <div class="input-group">
                                <asp:TextBox ID="txtNumeroCel" OnTextChanged="txtNumeroCel_TextChanged" Style="height: 43px;"
                                    runat="server" class="form-control  input-md input-sm" MaxLength="10"></asp:TextBox>

                                <span class="input-group-addon">
                                    <asp:LinkButton ID="lbtnLimparTel" runat="server" OnClick="lbtnLimparTel_Click">
                                                <i class="glyphicon glyphicon-chevron-left fa-2x"></i>
                                    </asp:LinkButton>
                                </span>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6 col-sm-6 hidden-xs text-center">
                        <div class="col-md-4 col-sm-4"></div>
                        <div class="col-md-4 col-sm-4">
                            <div id="teclado" class="container">
                                <div id="teclas" onclick="formataTelefone(document.getElementById('ContentPlaceHolder1_txtNumeroCel'),event)">
                                <ul>
                                    <li><a href="#" class="mostra">1</a></li>
                                    <li><a href="#" class="mostra">2</a></li>
                                    <li><a href="#" class="mostra">3</a></li>
                                </ul>
                                <ul>
                                    <li><a href="#" class="mostra">4</a></li>
                                    <li><a href="#" class="mostra">5</a></li>
                                    <li><a href="#" class="mostra">6</a></li>
                                </ul>
                                <ul>
                                    <li><a href="#" class="mostra">7</a></li>
                                    <li><a href="#" class="mostra">8</a></li>
                                    <li><a href="#" class="mostra">9</a></li>
                                </ul>
                                <ul>
                                    <li><a href="#" class="mostra">0</a></li>
                                </ul>
                            </div>
                            </div>
                        </div>
                        <div class="col-md-4 col-sm-4"></div>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12 col-sm-12">
                        <asp:Image ID="imgFinalizar" Visible="false" ImageUrl="~/APP/images/ICONE4.png" runat="server" CssClass="center-block img-responsive" />
                    </div>
                </div>

                
                <div class="row">
                    <div class="col-md-12 col-sm-12">
                        <div class="col-md-6 col-sm-6 col-xs-6">
                            <asp:Button ID="btnRecusar" runat="server" Text="Recusar!" class="btn btn-block btn-lg btn-danger fa-3x" OnClick="btnRecusar_Click" />
                            
                        </div>
                        <div class="col-md-6 col-sm-6 col-xs-6">
                            <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar!" class="btn btn-block btn-success btn-lg fa-3x" OnClick="btnFinalizar_Click" />
                        </div>                        
                    </div>
                </div>
            </div>
        </div>















    <%--<section id="logo-section" class="text-center">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <div class="logo text-center">
                        <h2><b><span>
                            <asp:Label ID="lblDescricao" Style="font-size: 140%;" CssClass="col-md-12 col-sm-12" runat="server" Text="Label"></asp:Label>

                        </span></b></h2>
                    </div>
                </div>
            </div>
        </div>
    </section>
    <br />
    <br />


    <section>
        <div class="col-md-12 col-xs-12">
            <div class="col-md-6 col-md-offset-3        col-xs-12">
                <div class="form-group">
                    <h3>
                        <label class="col-md-6 col-xs-6 text-left" for="txtNome">Telefone:</label></h3>
                    <div class="input-group">
                        <asp:TextBox ID="txtNumeroCel" OnTextChanged="txtNumeroCel_TextChanged" Style="height: 43px;"
                            runat="server" class="form-control  input-md input-sm" MaxLength="10"></asp:TextBox>

                        <span class="input-group-addon">
                            <asp:LinkButton ID="lbtnLimparTel" runat="server" OnClick="lbtnLimparTel_Click">
                                        <i class="glyphicon glyphicon-chevron-left fa-2x"></i>
                            </asp:LinkButton>
                        </span>
                    </div>
                </div>
            </div>
            <div class="col-md-6 col-md-offset-3 col-xs-12">
                <div class="alert alert-danger alert-dismissible" role="alert" visible="false" runat="server" id="divAlert">
                    <button type="button" class="close fa-2x" data-dismiss="alert" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    <strong>Ops!</strong> Insira um número de telefone.
                        
                </div>
            </div>
            <div class="col-md-6 col-md-offset-3 col-xs-12">
                <div class="col-md-6 col-xs-6">
                    <asp:Image ID="imgFinalizar" Visible="false" ImageUrl="~/APP/images/ICONE4.png" runat="server" CssClass="col-md-6 col-xs-6" />
                </div>
                <div class="col-md-6  col-xs-6 pull-right">
                    <div class="form-group">
                    <div id="teclado" class="container">
                        <div id="teclas" onclick="formataTelefone(document.getElementById('ContentPlaceHolder1_txtNumeroCel'),event)">
                            <ul>
                                <li><a href="#" class="mostra">1</a></li>
                                <li><a href="#" class="mostra">2</a></li>
                                <li><a href="#" class="mostra">3</a></li>
                            </ul>
                            <ul>
                                <li><a href="#" class="mostra">4</a></li>
                                <li><a href="#" class="mostra">5</a></li>
                                <li><a href="#" class="mostra">6</a></li>
                            </ul>
                            <ul>
                                <li><a href="#" class="mostra">7</a></li>
                                <li><a href="#" class="mostra">8</a></li>
                                <li><a href="#" class="mostra">9</a></li>
                            </ul>
                            <ul>
                                <li><a href="#" class="mostra">0</a></li>
                            </ul>
                        </div>
                    </div>
                </div>
                </div>
                
            </div>
            <div class="col-md-6 col-md-offset-3        col-xs-12">
                <div class="col-md-6 col-xs-12">
                    <asp:Button ID="btnFinalizar" runat="server" Text="Finalizar!" class=" responsive-2 col-md-12 col-xs-12 btn btn-success fa-3x" OnClick="btnFinalizar_Click" />
                </div>
                <div class="col-md-6 col-xs-12">
                    <asp:Button ID="btnRecusar" runat="server" Text="Recusar!" class="responsive-2 col-md-12 col-xs-12 btn btn-danger fa-3x pull-right" OnClick="btnRecusar_Click" />
                </div>
                
            </div>

        </div>
    </section>
--%>




</asp:Content>
