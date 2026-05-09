<%@ Page Title="" Language="C#" MasterPageFile="~/ADM/MasterAdm.Master" AutoEventWireup="true" CodeBehind="WFPergunta.aspx.cs" Inherits="CamadaWEB.ADM.WFPergunta" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-md-12">
            <div class="alert alert-info">
                <p><i class="fa fa-comment fa-flip-horizontal fa-2x">  </i>...Aqui você tem acesso ao cadastro de perguntas da pesquisa.</p>
                
            </div>
        </div>
    </div>
    <div class="row well">
        <fieldset>
            <legend>Perguntas
                <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
            </legend>
            <asp:Label ID="lblIdPergunta" runat="server" Text="" Visible="false"></asp:Label>
            <!-- Text input-->
            <div class="form-group">
                <label class="col-md-1 text-left" for="txtDescricao">Pergunta:</label>
                <div class="col-md-6">
                    <asp:TextBox ID="txtDescricao"  runat="server" placeholder="Digite descrição da pergunta" class="form-control input-md" TextMode="MultiLine"></asp:TextBox>
                    <label>Observação: Use o símbolo: % no final de cada frase para quebrar linhas.</label>
                </div>
            </div>
            <br />
           
            <div class="form-group">
                <label class="col-md-4 text-left" for="btnSalvarIncluir"></label>
                <div class="col-md-4">
                    <div class="pull-right">
                        <asp:Button ID="btnNovo" runat="server" Text="Novo" class="btn btn-success" OnClick="btnNovo_Click" />
                        <asp:Button ID="btnExcluir" runat="server" Text="Excluir" class="btn btn-danger" OnClick="btnExcluir_Click" />
                        <asp:Button ID="btnSalvarIncluir" runat="server" Text="Salvar" class="btn btn-primary" OnClick="btnSalvarIncluir_Click" />
                    </div>
                </div>
            </div>

        </fieldset>
    </div>

    <div class="row well">
        <fieldset>
            <legend>Lista De Perguntas
                <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important" 
                            data-toggle="popover" 
                            title="title" 
                            data-content="conteudo da mensagem">
                            <i class="fa fa-info-circle"></i>
                        </span>
            </legend>

            <asp:GridView ID="gvPergunta" runat="server" AutoGenerateColumns="False"
                CssClass="table table-hover table-striped " DataKeyNames="_IdPergunta" OnRowCommand="gvPergunta_RowCommand">
                <Columns>

                    <asp:BoundField DataField="_Descricao" HeaderText="Descrição" />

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
