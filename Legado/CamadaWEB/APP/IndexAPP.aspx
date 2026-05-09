<%@ Page Title="" Language="C#" MasterPageFile="~/APP/Master.Master" AutoEventWireup="true" CodeBehind="IndexAPP.aspx.cs" Inherits="CamadaWEB.APP.IndexAPP" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        @media (max-width: 1003px) {
            #CircContainer {
                position: relative;
            }

            #pOne {
                border-radius: 50px;
                width: 20px;
                height: 20px;
                z-index: 20;
                left: 100px;
                top: 100px;
                background: blue;
                position: absolute;
            }

            #pTwo {
                border-radius: 50px;
                width: 20px;
                height: 20px;
                z-index: 20;
                background: red;
                left: 100px;
                top: 50px;
                position: absolute;
            }

            #pThree {
                border-radius: 50px;
                width: 20px;
                height: 20px;
                background: green;
                left: 100px;
                top: -40px;
                position: absolute;
            }
            
            .circular {                
                z-index: 60;
                position: absolute;
                display: block;
            }
        }

        @media (min-width: 1003px) {

            #CircContainer {
                position: relative;
            }

            #pOne {
                border-radius: 50px;
                width: 20px;
                height: 20px;
                z-index: 20;
                left: 140px;
                top: 100px;
                background: blue;
                position: absolute;
            }

            #pTwo {
                border-radius: 50px;
                width: 20px;
                height: 20px;
                z-index: 20;
                background: red;
                left: 150px;
                top: 50px;
                position: absolute;
            }

            #pThree {
                border-radius: 50px;
                width: 20px;
                height: 20px;
                background: purple;
                left: 140px;
                top: -40px;
                position: absolute;
            }
            
            .circular {                
                z-index: 60;
                position: absolute;
                display: block;
            }
        }
    </style>


    <asp:Literal runat="server" ID="ltlRefresh"></asp:Literal>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="section">
        <div class="container">
            <div class="row">
                <div class="col-md-12">
                    <h3 class="text-center text-success">SISREPORT</h3>
                </div>
            </div>
            <div class="row">

                <div class="col-md-12 hidden-xs">
                    <div class="well well-sm">

                        <h2 class="text-center text-primary  ">
                            <asp:Label ID="lblDescricao" CssClass="anime" SkinID="lblDescricao" runat="server" Text="Label"></asp:Label><br />
                        </h2>
                    </div>
                </div>
                ​

                   

                <div class="col-sx-12 hidden-md hidden-sm hidden-lg">
                    <div class="well well-sm">
                        <h4 class="text-center text-primary">
                            <asp:Label ID="lblDescricaoSX" CssClass="anime" SkinID="lblDescricao" runat="server" Text="Label"></asp:Label><br />
                        </h4>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-4 col-sm-4 hidden-xs"></div>
                <div class="col-md-4 col-sm-4">

                    <div class="row">
                        <div class="col-md-12 col-sm-12">
                            <img id="imgGif" src="images/CliqueAqui.gif" alt="" style="width: 50%;"
                                class="center-block hidden-xs img-responsive" />
                        </div>
                    </div>

                    <div class="row">
                        <div class="col-md-12 col-sm-12 hidden-xs">

                            <div id="CircContainer">
                                <%--<div id="pOne"></div>
                                <div id="pTwo"></div>
                                <div id="pThree"></div>--%>

                                <asp:ImageButton ID="imbIniciar" ImageUrl="images/iniciar.png" runat="server" OnClick="imbIniciar_Click"
                                    class="center-block img-circle img-responsive img-hover circular" />


                            </div>
                            <h2 class="text-center text-primary">Iniciar</h2>
                           
                        </div>
                        <div class="col-xs-12 hidden-lg hidden-md hidden-sm">
                            <asp:ImageButton ID="ImageButton1" Width="50%" ImageUrl="images/iniciar.png" runat="server" OnClick="imbIniciar_Click"
                                class="center-block img-circle img-responsive img-hover" />
                            <h2 class="text-center text-primary">Iniciar</h2>
                        </div>
                    </div>

                </div>
                <div class="col-md-4 col-sm-4 hidden-xs"></div>
            </div>
        </div>
    </div>







</asp:Content>
