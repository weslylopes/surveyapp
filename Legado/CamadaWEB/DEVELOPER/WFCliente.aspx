<%@ Page Title="" Language="C#" MasterPageFile="~/DEVELOPER/MasterDeveloper.Master" AutoEventWireup="true" CodeBehind="WFCliente.aspx.cs" Inherits="CamadaWEB.DEVELOPER.WFCliente" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">

    <div class="row">
        <div class="col-md-12">
            <h1 class="page-head-line">Empresas</h1>
        </div>
    </div>

    <div class="row well">
        <fieldset>
            <legend>Cadastro de Empresas</legend>
            <asp:Label ID="lblIdCliente" runat="server" Text="" Visible="false"></asp:Label>
            <div class="col-md-6">

                <!-- Text input-->
                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtNome">Razão Social:</label>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtRazaoSocial" name="txtRazaoSocial" type="text" class="form-control input-md" runat="server" TextMode="SingleLine"></asp:TextBox>
                    </div>
                </div>

                <!-- Text input-->
                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtNomeMae">Nome Fantasia:</label>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtNomeFantasia" name="txtNomeFantasia" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                    </div>
                </div>

                <!-- Text input-->
                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtNomePai">Ramo de Atividade:</label>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtRamoAtividade" name="txtRamoAtividade" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-5">
                        <div class="form-group ">
                            <label class="col-md-12 text-left" for="txtDataNascimento">Data de Cadastro:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtDataCadastro" name="txtDataCadastro" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <%--<div class="col-lg-5">
                    <div class="form-group">
                        <label class="col-md-12 text-left" for="txtCartaoSUS">Cartão SUS:</label>
                        <div class="col-md-12">
                            <asp:TextBox ID="txtCartaoSUS" name="txtCartaoSUS" type="text" placeholder="Digite o número do sus..." class="form-control input-md" runat="server"></asp:TextBox>
                        </div>
                    </div>
                </div>--%>
                </div>
                <!-- Text input-->

                <div class="row">
                    <div class="col-md-4">
                        <div class="form-group">
                            <label class="col-md-11 text-left" for="txtRG">RG:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtRG" name="txtRG" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtCPF">Cpf/Cnpj:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtCpf_cnpj" name="txtCpf_cnpj" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>


                <div class="row">                    
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtIpServidor">IP Servidor:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtIpServidor" name="txtIpServidor" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-4">
                        <div class="form-group">
                            <label class="col-md-11 text-left" for="txtPorta">Porta TCP:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtPorta" name="txtPorta" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
            <div class="col-md-6">

                <!-- Text input-->
                <div class="row">
                    <div class="col-md-7">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtEndereco">Endereço:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtEndereco" name="txtEndereco" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtNumero">Número:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtNumero" name="txtNumero" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                </div>


                <!-- Text input-->


                <!-- Text input-->
                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtBairro">Bairro:</label>
                    <div class="col-md-10">

                        <asp:TextBox ID="txtBairro" name="txtBairro" type="text" class="form-control input-md" runat="server"></asp:TextBox>


                    </div>
                </div>

                <div class="row">
                    <div class="col-md-7">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtCidade">Cidade:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtCidade" name="txtCidade" type="text" class="form-control input-md" runat="server"></asp:TextBox>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-3">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="ddlEstado">Estado:</label>
                            <div class="col-md-12">
                                <asp:DropDownList ID="ddlEstado" name="ddlEstado" class="form-control" runat="server">
                                    <asp:ListItem></asp:ListItem>
                                    <asp:ListItem>AC</asp:ListItem>
                                    <asp:ListItem>AL</asp:ListItem>
                                    <asp:ListItem>AP</asp:ListItem>
                                    <asp:ListItem>AM</asp:ListItem>
                                    <asp:ListItem>BA</asp:ListItem>
                                    <asp:ListItem>CE</asp:ListItem>
                                    <asp:ListItem>DF</asp:ListItem>
                                    <asp:ListItem>ES</asp:ListItem>
                                    <asp:ListItem>GO</asp:ListItem>
                                    <asp:ListItem>MA</asp:ListItem>
                                    <asp:ListItem>MT</asp:ListItem>
                                    <asp:ListItem>MS</asp:ListItem>
                                    <asp:ListItem>MG</asp:ListItem>
                                    <asp:ListItem>PA</asp:ListItem>
                                    <asp:ListItem>PB</asp:ListItem>
                                    <asp:ListItem>PR</asp:ListItem>
                                    <asp:ListItem>PE</asp:ListItem>
                                    <asp:ListItem>PI</asp:ListItem>
                                    <asp:ListItem>RJ</asp:ListItem>
                                    <asp:ListItem>RN</asp:ListItem>
                                    <asp:ListItem>RS</asp:ListItem>
                                    <asp:ListItem>RO</asp:ListItem>
                                    <asp:ListItem>RR</asp:ListItem>
                                    <asp:ListItem>SC</asp:ListItem>
                                    <asp:ListItem>SP</asp:ListItem>
                                    <asp:ListItem>SE</asp:ListItem>
                                    <asp:ListItem>TO</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                </div>
                <!-- Text input-->
                <div class="row">
                    <div class="col-md-5">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="ddlSexo">Status:</label>
                            <div class="col-md-12">
                                <asp:DropDownList ID="ddlStatus" name="ddlStatus" class="form-control" runat="server">
                                    <asp:ListItem Selected="True">ATIVO</asp:ListItem>
                                    <asp:ListItem>INATIVO</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="col-md-5 text-left" for="txtLogin">Login:</label>
                            <div class="col-md-10">
                                <%--                            <input id="txtLogin" name="txtLogin" type="text" />--%>
                                <asp:TextBox ID="txtLogin" runat="server" placeholder="" class="form-control input-md"></asp:TextBox>

                            </div>
                        </div>
                    </div>

                </div>
                <div class="row">
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="txtSenha">Senha:</label>
                                    <div class="col-md-12">
                                        <%--                            <input id="txtSenha" name="txtSenha" type="text" />--%>
                                        <asp:TextBox ID="txtSenha" runat="server" placeholder="" class="form-control input-md"></asp:TextBox>

                                    </div>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="txtConfirmarSenha">Confirmar Senha:</label>
                                    <div class="col-md-12">
                                        <%--                            <input id="txtConfirmarSenha" name="txtConfirmarSenha" type="text" />--%>
                                        <asp:TextBox ID="txtConfirmarSenha" runat="server" placeholder="" class="form-control input-md"></asp:TextBox>

                                    </div>
                                </div>
                            </div>
                        </div>

                <div class="row">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="ddlSexo">Logo:</label>
                            <div class="col-md-12">
                                <asp:FileUpload ID="fupFoto" runat="server" />
                            </div>
                        </div>
                </div>


                <!-- Button (Double) -->
                <div class="form-group">
                    <div class="col-md-10">
                        <div class="pull-right">
                            <asp:Button ID="btnNovo" runat="server" class="btn btn-success" Text="Novo" OnClick="btnNovo_Click" />
                            <asp:Button ID="btnSalvar" runat="server" class="btn btn-primary" Text="Salvar" OnClick="btnSalvar_Click" />
                        </div>
                    </div>
                </div>
            </div>
        </fieldset>

    </div>

    <div class="row well">
        <fieldset>
            <legend>Lista De Clientes</legend>

            <asp:GridView ID="gvCliente" runat="server" AutoGenerateColumns="False"
                CssClass="table table-hover table-striped " OnRowCommand="gvCliente_RowCommand" DataKeyNames="_IdCliente" >
                <Columns>
                    <asp:BoundField DataField="_IdCliente" HeaderText="ID" Visible="false" />
                    <asp:BoundField DataField="_NomeFantasia" HeaderText="Nome" />
                    <asp:BoundField DataField="_RazaoSocial" HeaderText="Razão Social"  ItemStyle-CssClass="  hidden-xs hidden-sm" HeaderStyle-CssClass="  hidden-xs hidden-sm"/>
                    <asp:BoundField DataField="_Cpf_Cnpj" HeaderText="Cpf_Cnpj"  ItemStyle-CssClass="  hidden-xs hidden-sm" HeaderStyle-CssClass="  hidden-xs hidden-sm"/>
                    <asp:BoundField DataField="_Cidade" HeaderText="Cidade" />
                    <asp:BoundField DataField="_Status" HeaderText="Status"  ItemStyle-CssClass="  hidden-xs hidden-sm" HeaderStyle-CssClass="  hidden-xs hidden-sm"/>
                    <asp:ButtonField Text="Selecionar" />
                </Columns>
            </asp:GridView>
        </fieldset>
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
