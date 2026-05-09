<%@ Page Title="" Language="C#" MasterPageFile="~/ADM/MasterAdm.Master" AutoEventWireup="true" CodeBehind="WFOrdem.aspx.cs" Inherits="CamadaWEB.ADM.WFOrdem" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-md-12">
            <div class="alert alert-info">
                <p><i class="fa fa-comment fa-flip-horizontal fa-2x">  </i>...Aqui você tem acesso a definição de execução da pesquisa, consulte suporte para mais informações.</p>
                
            </div>
        </div>
    </div>
    <div class="row well">
        <fieldset>
            <legend>Configurar Pesquisa
                <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
            </legend>
            <asp:Label ID="lblIdOrdem" runat="server" Text="" Visible="false"></asp:Label>


            <div class="form-group">
                <label class="col-md-2 text-left" for="ddlFuncionario">Definição:</label>
                <div class="col-md-6">
                    <asp:DropDownList ID="ddlDefinição"  class="form-control" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlDefinição_SelectedIndexChanged">
                        <asp:ListItem Value=""></asp:ListItem>
                        <asp:ListItem Value="Boas Vindas">Boas Vindas</asp:ListItem>
                        <asp:ListItem Value="Selecionar Funcionário">Selecionar Funcionário</asp:ListItem>
                        <asp:ListItem Value="Avaliar Objeto">Avaliar Objeto</asp:ListItem>
                        <asp:ListItem Value="Indicação">Indicação</asp:ListItem>
                        <asp:ListItem Value="Agradecimento">Agradecimento</asp:ListItem>
                        <asp:ListItem Value="Agradecimento com Prémio">Agradecimento com Prémio</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <div class="form-group">
                <label class="col-md-2 text-left" for="ddlPergunta">Texto:</label>
                <div class="col-md-6">
                    <asp:DropDownList ID="ddlPergunta"  class="form-control" runat="server" DataValueField="_IdPergunta" DataTextField="_Descricao">
                        
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <div class="form-group">
                <label class="col-md-2 text-left" for="ddlObjeto">Objeto:</label>
                <div class="col-md-6">
                    <asp:DropDownList ID="ddlObjeto"  class="form-control" runat="server" >
                        <asp:ListItem Value="" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="Atendente">Atendente</asp:ListItem>
                        <asp:ListItem Value="Caixa">Caixa</asp:ListItem>
                        <asp:ListItem Value="Filial">Filial</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <div class="form-group">
                <label class="col-md-2 text-left" for="ddlTipoPesquisa">Tipo da Pesquisa:</label>
                <div class="col-md-6">
                    <asp:DropDownList ID="ddlTipoPesquisa"  class="form-control" runat="server">
                        <asp:ListItem Value="" Selected="True"></asp:ListItem>
                        <asp:ListItem Value="Estrela">Estrela</asp:ListItem>
                        <asp:ListItem Value="Humor">Humor</asp:ListItem>
                        <asp:ListItem Value="SimNao">Sim/não</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>
            <br />
            <div class="form-group">
                <label class="col-md-2 text-left" for="txtOrdem">Ordem de Execução:</label>
                <div class="col-md-1">
                    <asp:TextBox ID="txtOrdem" runat="server" class="form-control input-md"></asp:TextBox>
                </div>
            </div>
            <br />
            <div class="form-group">                
                <div class="col-md-6">
                    <div class="pull-right">
                        <asp:Button ID="btnNovo" runat="server" Text="Novo" class="btn btn-success" />
                        <asp:Button ID="btnExcluir" runat="server" Text="Excluir" class="btn btn-danger" OnClick="btnExcluir_Click" />
                        <asp:Button ID="btnSalvarIncluir" runat="server" Text="Salvar" class="btn btn-primary" OnClick="btnSalvarIncluir_Click" />
                    </div>
                </div>
            </div>

        </fieldset>
    </div>

    <div class="row well">
        <fieldset>
            <legend>Lista Da Ordem
                <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
            </legend>

            <asp:GridView ID="gvOrdem" runat="server"
                CssClass="table table-hover table-striped " AutoGenerateColumns="False" OnRowCommand="gvOrdem_RowCommand" DataKeyNames="IdOrdem" >
                <Columns>
                    <asp:BoundField DataField="IdOrdem" HeaderText="IdOrdem" Visible="false" />
                    <asp:BoundField DataField="Ordem" HeaderText="Ordem" />
                    <asp:BoundField DataField="Definição" HeaderText="Definição" />
                    <asp:BoundField DataField="Texto" HeaderText="Texto" />
                    <asp:BoundField DataField="Objeto" HeaderText="Objeto" />
                    <asp:BoundField DataField="Tipo da Pesquisa" HeaderText="Tipo da Pesquisa" />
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
