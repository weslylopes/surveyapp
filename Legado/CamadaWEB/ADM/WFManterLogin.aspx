<%@ Page Title="" Language="C#" MasterPageFile="~/ADM/MasterAdm.Master" AutoEventWireup="true" CodeBehind="WFManterLogin.aspx.cs" Inherits="CamadaWEB.ADM.WFManterLogin" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">




    <div class="row">
        <div class="col-md-12">
            <div class="alert alert-info">
                <p><i class="fa fa-comment fa-flip-horizontal fa-2x"></i>...Aqui você define login e senha para acessar a pesquisa na web e configurar seu aplicativo.</p>

            </div>
        </div>
    </div>
    <div class="row well">
        <div class="col-md-6">
            <fieldset>
                <legend>Módulo Configurador Web
            <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important"
                data-toggle="popover"
                title="title"
                data-content="conteudo da mensagem">
                <i class="fa fa-info-circle"></i>
            </span>
                </legend>

                <div class="form-group">
                    <div class="row" style="margin-bottom: 10px;">
                        <div class="col-md-12">

                            <div class="form-group">
                                <label class="col-md-4 text-right" for="txtLogin">Login:</label>
                                <div class="col-md-4">
                                    <%--                            <input id="txtLogin" name="txtLogin" type="text" />--%>
                                    <asp:TextBox ID="txtLogin" runat="server" placeholder="" class="form-control input-md"></asp:TextBox>

                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row" style="margin-bottom: 10px;">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label class="col-md-4 text-right" for="txtSenha">Senha:</label>
                                <div class="col-md-4">
                                    <%--                            <input id="txtSenha" name="txtSenha" type="text" />--%>
                                    <asp:TextBox ID="txtSenha" runat="server" placeholder="" class="form-control input-md"></asp:TextBox>

                                </div>
                            </div>
                        </div>
                    </div>
                    <div class="row" style="margin-bottom: 10px;">
                        <div class="col-md-12">
                            <div class="form-group">
                                <label class="col-md-4 text-right" for="txtConfirmarSenha">Confirmar Senha:</label>
                                <div class="col-md-4">
                                    <%--                            <input id="txtConfirmarSenha" name="txtConfirmarSenha" type="text" />--%>
                                    <asp:TextBox ID="txtConfirmarSenha" runat="server" placeholder="" class="form-control input-md"></asp:TextBox>

                                </div>
                            </div>
                        </div>
                    </div>
                
                <!-- Button (Double) -->
                <div class="row">
                    <div class="form-group">
                        <div class="col-md-12" >
                            <div class="">
                                <asp:Button ID="btnSalvar" runat="server" class="btn btn-primary center-block" Text="Salvar" OnClick="btnSalvar_Click" />
                            </div>
                        </div>
                    </div>
                </div>
            </div>
            </fieldset>
        </div>
        <div class="col-md-6">

            <fieldset>
                <legend>Módulo Configurador Mobile
            <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important"
                data-toggle="popover"
                title="title"
                data-content="conteudo da mensagem">
                <i class="fa fa-info-circle"></i>
            </span>
                </legend>
                <div class="col-md-12">
                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="col-md-12 text-left" for="ddlLoopimport">Importa:</label>
                                <div class="col-md-12">
                                    <asp:DropDownList ID="ddlLoopimport" name="ddlLoopimport" class="form-control" runat="server">
                                        <asp:ListItem Value="true" Selected="True">ATIVO</asp:ListItem>
                                        <asp:ListItem Value="false">INATIVO</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="col-md-12 text-left" for="txtTimeimport">Min Importação:</label>
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtTimeimport" runat="server" placeholder="ex: 10" class="form-control input-md"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="row">
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="col-md-12 text-left" for="ddlLoopexport">Exporta:</label>
                                <div class="col-md-12">
                                    <asp:DropDownList ID="ddlLoopexport" name="ddlLoopexport" class="form-control" runat="server">
                                        <asp:ListItem Value="true" Selected="True">ATIVO</asp:ListItem>
                                        <asp:ListItem Value="false">INATIVO</asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="col-md-12 text-left" for="txtTimeexport">Min Exportação:</label>
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtTimeexport" runat="server" placeholder="ex: 10" class="form-control input-md"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                    </div>


                    <div class="row">

                        <div class="col-md-6">
                            <br />
                            <asp:Image ID="imgQrCode" runat="server" Width="150px" Height="150px" CssClass="center-block img-responsive" />
                        </div>
                        <div class="col-md-6">
                            <div class="form-group">
                                <label class="col-md-12 text-left" for="txtFonte">Fonte:</label>
                                <div class="col-md-12">
                                    <asp:TextBox ID="txtFonte" runat="server" placeholder="ex: H1" class="form-control input-md"></asp:TextBox>
                                </div>
                            </div>

                            <div class="form-group">
                                <div class="col-md-10" style="margin-top: 20px;">
                                    <div class="pull-right">
                                        <asp:Button ID="btnSalvarConfgMobile" runat="server" class="btn btn-primary" Text="Salvar" OnClick="btnSalvarConfgMobile_Click" />
                                    </div>
                                </div>
                            </div>
                        </div>

                    </div>


                    <!-- Button (Double) -->


                </div>
            </fieldset>
        </div>
    </div>


    <div class="modal fade" id="modalPopUpAdvertencia" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content ModalAdvert">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true"><font><font>×</font></font></button>
                    <h4 class="modal-title" id="H2">Mensagem !
                    </h4>
                </div>
                <div class="modal-body">
                    <div class="row">
                        <div class="col-md-12">
                            <asp:Label ID="lblMensagemModal" class="" runat="server" Text="teste"></asp:Label>
                        </div>
                    </div>



                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-primary" data-dismiss="modal"><font><font>OK</font></font></button>
                </div>
            </div>

        </div>

    </div>
</asp:Content>
