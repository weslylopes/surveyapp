<%@ Page Title="" Language="C#" MasterPageFile="~/ADM/MasterAdm.Master" AutoEventWireup="true" CodeBehind="WFFuncionario.aspx.cs" Inherits="CamadaWEB.ADM.WFFuncionario" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">

    <script type="text/javascript">
        //apresenta imagem do fileupload na tela antes de salvar 
        function ShowpImagePreview(input) {
            if (input.files && input.files[0]) {
                var reader = new FileReader();
                reader.onload = function (e) { $('#ContentPlaceHolder1_imgFuncionario').attr('src', e.target.result); }
                reader.readAsDataURL(input.files[0]);
            }
        }


        $(function () {
            $('.cropbox').Jcrop({
                bgColor: 'black',
                bgOpacity: .4,
                setSelect: [300, 300, 100, 100],
                aspectRatio: 16 / 16,
                onSelect: updateCoords
            });

        });
        function updateCoords(c) {
            $('#ContentPlaceHolder1_txtX').val(c.x);
            $('#ContentPlaceHolder1_txtY').val(c.y);
            $('#ContentPlaceHolder1_txtW').val(c.w);
            $('#ContentPlaceHolder1_txtH').val(c.h);
        };

    </script>

    <style type="text/css">
        .imgEditGrande {
            width: 580px;
            height: 400px;
            /*position: relative;*/
            /*background-color: black;*/
        }
    </style>

</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="row">
        <div class="col-md-12">
            <div class="alert alert-info">
                <p><i class="fa fa-comment fa-flip-horizontal fa-2x"></i>...Aqui você tem acesso ao cadastro de funcionários e definição de horário de trabalho.</p>

            </div>
        </div>
    </div>
    <div class="row well">
        <fieldset>
            <legend>Funcionários
                <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important"
                    data-toggle="popover"
                    title="title"
                    data-content="conteudo da mensagem">
                    <i class="fa fa-info-circle"></i>
                </span>
            </legend>

            <div class="col-md-6">
                <asp:Label ID="lblIdFuncionario" runat="server" Text="" Visible="false"></asp:Label>
                <!-- Text input-->
                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtNome">Nome:</label>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtNome" runat="server" placeholder="Digite o nome do funcionário" class="form-control input-md"></asp:TextBox>
                    </div>
                </div>

                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtSobrenome">Sobrenome:</label>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtSobrenome" runat="server" placeholder="Digite o sobrenome do funcionário" class="form-control input-md"></asp:TextBox>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-5">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtDataNascimento">Data de Nascimento:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtDataNascimento" runat="server" placeholder="01/01/2000" class="form-control input-md"></asp:TextBox>
                            </div>
                        </div>
                    </div>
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
                    <!-- Text input-->

                </div>

                <div class="row">
                    <div class="col-md-5">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtRG">RG:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtRG" runat="server" placeholder="999999" class="form-control input-md"></asp:TextBox>

                            </div>
                        </div>
                    </div>
                    <div class="col-md-5">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtCPG">CPF:</label>
                            <div class="col-md-12">
                                <asp:TextBox ID="txtCPF" runat="server" placeholder="999.999.999-99" class="form-control input-md"></asp:TextBox>

                            </div>
                        </div>
                    </div>
                </div>
                <!-- Text input-->


                <!-- Text input-->
                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtEndereco">Endereço:</label>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtEndereco" runat="server" placeholder="Digite o nome da rua / logradouro e número" class="form-control input-md"></asp:TextBox>

                    </div>
                </div>


                <!-- Text input-->
                <div class="form-group">
                    <label class="col-md-5 text-left" for="txtBairro">Bairro:</label>
                    <div class="col-md-10">
                        <asp:TextBox ID="txtBairro" runat="server" placeholder="Digite o nome do bairro" class="form-control input-md"></asp:TextBox>

                    </div>
                </div>
                <div class="row">
                    <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
                    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                        <ContentTemplate>

                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="ddlEstado">Estado:</label>
                                    <div class="col-md-12">
                                        <asp:DropDownList OnSelectedIndexChanged="ddlEstado_SelectedIndexChanged"  ID="ddlEstado" AutoPostBack="true" name="ddlEstado" class="form-control" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-5">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="txtCidade">Cidade:</label>
                                    <div class="col-md-12">
                                        <%--<asp:TextBox ID="txtCidade" runat="server" placeholder="Digite o nome da cidade" class="form-control input-md"></asp:TextBox>--%>
                                        <asp:DropDownList class="form-control" ID="ddlCidade" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="ddlEstado" EventName="SelectedIndexChanged" />
                        </Triggers>
                    </asp:UpdatePanel>
                    <%--<div> 
                        <asp:UpdatePanel ID = "UpdatePanel2" runat = " server "> 
                            <ContentTemplate> 
                                <asp:DropDownList ID =" DropDownList1 "runat =" server " AutoPostBack =" true " > 
                                    <asp:ListItem Value =" 0 "> Escolha ... </ asp:ListItem> 
                                    <asp:ListItem value = "1"> test1 </ asp:ListItem> 
                                    <asp:ListItem value = "2"> Test2 </ asp:ListItem> 
                                </asp:DropDownList> 

                                <asp:DropDownList ID = "DropDownList2" runat = "server" > 
                                </ asp:DropDownList> 
                            </ ContentTemplate> 
                            <Triggers> 
                                <asp:AsyncPostBackTrigger ControlID = "DropDownList1" EventName = "SelectedIndexChanged" /> 
                            </ Triggers> 
                        </ asp:UpdatePanel> 
                        
                    </div> --%>
                </div>
                <!-- Text input-->
            </div>

            <div class="col-md-6">

                <div class="row">

                    <div class="col-md-12">
                        <asp:Image ID="imgFuncionario" ImageUrl="~/ADM/assets/img/func/ImgSystem/pessoa.jpg" runat="server" CssClass="img-circle center-block"
                            BorderStyle="Dashed" Style="border-style: Dashed; height: 250px; margin-bottom: 5%;" />
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-7">
                        <div class="form-group">
                            <!-- File Button -->

                            <asp:Button ID="btnEditarImg" runat="server" Text="Editar" class="btn btn-info pull-right" OnClick="btnEditarImg_Click" />
                            <label class="col-md-5 text-left" for="filebutton">Foto:</label>
                            <div class="col-md-12">
                                <asp:FileUpload ID="fupFoto" onChange="ShowpImagePreview(this);" runat="server" class="" BackColor="WhiteSmoke" Font-Size="Larger" Font-Strikeout="False" ForeColor="Black" Height="40px" />

                            </div>

                        </div>
                    </div>
                </div>



                <div class="row">
                    <div class="col-md-6">


                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtProfissao">Profissão:</label>
                            <div class="col-md-12">
                                <%--                            <input id="txtProfissao" name="txtProfissao" type="text" />--%>
                                <asp:TextBox ID="txtProfissao" runat="server" placeholder="Digite a profissão" class="form-control input-md"></asp:TextBox>

                            </div>
                        </div>
                    </div>
                    <div class="col-md-6">
                        <div class="form-group">
                            <label class="col-md-12 text-left" for="txtCrm">Função:</label>
                            <div class="col-md-12">
                                <%--<asp:DropDownList ID="ddlFuncao" name="ddlFuncao" class="form-control" runat="server" DataValueField="_IdFuncao" DataTextField="_Nome">
                                 </asp:DropDownList>--%>
                                <asp:DropDownList ID="ddlFuncao" name="ddlFuncao" class="form-control" runat="server" >
                                    <asp:ListItem Value="Atendente" Text="Atendente"></asp:ListItem>
                                    <asp:ListItem Value="Caixa" Text="Caixa"></asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                        </div>
                    </div>


                </div>
                <br class="hidden-sm hidden-xs" />
                <div class="row">
                    <div class="col-md-6">
                        <fieldset style="padding: .35em .625em .75em; margin: 0 2px; border: 1px solid #c0c0c0;">
                            <legend>Entrada:</legend>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="txtProfissao">Hora:</label>
                                    <div class="col-md-12">
                                        <asp:DropDownList ID="ddlHoraEntrada" name="ddlFuncao" class="form-control" runat="server" Style="min-width: 69px;">
                                            <asp:ListItem Value="00" Selected="True">00</asp:ListItem>
                                            <asp:ListItem Value="01">01</asp:ListItem>
                                            <asp:ListItem Value="02">02</asp:ListItem>
                                            <asp:ListItem Value="03">03</asp:ListItem>
                                            <asp:ListItem Value="04">04</asp:ListItem>
                                            <asp:ListItem Value="05">05</asp:ListItem>
                                            <asp:ListItem Value="06">06</asp:ListItem>
                                            <asp:ListItem Value="07">07</asp:ListItem>
                                            <asp:ListItem Value="08">08</asp:ListItem>
                                            <asp:ListItem Value="09">09</asp:ListItem>
                                            <asp:ListItem Value="10">10</asp:ListItem>
                                            <asp:ListItem Value="11">11</asp:ListItem>
                                            <asp:ListItem Value="12">12</asp:ListItem>
                                            <asp:ListItem Value="13">13</asp:ListItem>
                                            <asp:ListItem Value="14">14</asp:ListItem>
                                            <asp:ListItem Value="15">15</asp:ListItem>
                                            <asp:ListItem Value="16">16</asp:ListItem>
                                            <asp:ListItem Value="17">17</asp:ListItem>
                                            <asp:ListItem Value="18">18</asp:ListItem>
                                            <asp:ListItem Value="19">19</asp:ListItem>
                                            <asp:ListItem Value="20">20</asp:ListItem>
                                            <asp:ListItem Value="21">21</asp:ListItem>
                                            <asp:ListItem Value="22">22</asp:ListItem>
                                            <asp:ListItem Value="23">23</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="txtProfissao">Minuto:</label>
                                    <div class="col-md-12">
                                        <asp:DropDownList ID="ddlMinEntrada" name="ddlFuncao" class="form-control" runat="server" Style="min-width: 69px;">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem Value="00" Selected="True">00</asp:ListItem>
                                            <asp:ListItem Value="10">10</asp:ListItem>
                                            <asp:ListItem Value="20">20</asp:ListItem>
                                            <asp:ListItem Value="30">30</asp:ListItem>
                                            <asp:ListItem Value="40">40</asp:ListItem>
                                            <asp:ListItem Value="59">50</asp:ListItem>


                                        </asp:DropDownList>
                                    </div>

                                </div>
                            </div>
                        </fieldset>
                    </div>


                    <div class="col-md-6">
                        <fieldset style="padding: .35em .625em .75em; margin: 0 2px; border: 1px solid #c0c0c0;">
                            <legend>Saida:</legend>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="txtProfissao">Hora:</label>
                                    <div class="col-md-12">
                                        <asp:DropDownList ID="ddlHoraSaida" name="ddlFuncao" class="form-control" runat="server" Style="min-width: 69px;">
                                            <asp:ListItem Value="00">00</asp:ListItem>
                                            <asp:ListItem Value="01">01</asp:ListItem>
                                            <asp:ListItem Value="02">02</asp:ListItem>
                                            <asp:ListItem Value="03">03</asp:ListItem>
                                            <asp:ListItem Value="04">04</asp:ListItem>
                                            <asp:ListItem Value="05">05</asp:ListItem>
                                            <asp:ListItem Value="06">06</asp:ListItem>
                                            <asp:ListItem Value="07">07</asp:ListItem>
                                            <asp:ListItem Value="08">08</asp:ListItem>
                                            <asp:ListItem Value="09">09</asp:ListItem>
                                            <asp:ListItem Value="10">10</asp:ListItem>
                                            <asp:ListItem Value="11">11</asp:ListItem>
                                            <asp:ListItem Value="12">12</asp:ListItem>
                                            <asp:ListItem Value="13">13</asp:ListItem>
                                            <asp:ListItem Value="14">14</asp:ListItem>
                                            <asp:ListItem Value="15">15</asp:ListItem>
                                            <asp:ListItem Value="16">16</asp:ListItem>
                                            <asp:ListItem Value="17">17</asp:ListItem>
                                            <asp:ListItem Value="18">18</asp:ListItem>
                                            <asp:ListItem Value="19">19</asp:ListItem>
                                            <asp:ListItem Value="20">20</asp:ListItem>
                                            <asp:ListItem Value="21">21</asp:ListItem>
                                            <asp:ListItem Value="22">22</asp:ListItem>
                                            <asp:ListItem Value="23" Selected="True">23</asp:ListItem>
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-6">
                                <div class="form-group">
                                    <label class="col-md-12 text-left" for="txtProfissao">Minuto:</label>
                                    <div class="col-md-12">
                                        <asp:DropDownList ID="ddlMinSaida" name="ddlFuncao" class="form-control" runat="server" Style="min-width: 69px;">
                                            <asp:ListItem></asp:ListItem>
                                            <asp:ListItem Value="00">00</asp:ListItem>
                                            <asp:ListItem Value="10">10</asp:ListItem>
                                            <asp:ListItem Value="20">20</asp:ListItem>
                                            <asp:ListItem Value="30">30</asp:ListItem>
                                            <asp:ListItem Value="40">40</asp:ListItem>
                                            <asp:ListItem Value="59" Selected="True">59</asp:ListItem>


                                        </asp:DropDownList>
                                    </div>

                                </div>
                            </div>
                        </fieldset>
                    </div>
                </div>

            </div>




            <div class="form-group">
                <label class="col-md-4 text-left" for="btnSalvarIncluir"></label>
                <div class="col-md-12">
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
            <legend>Lista De Funcionários
                <span class="badge badge-info pull-right" style="background-color: #35ACE2 !important"
                    data-toggle="popover"
                    title="title"
                    data-content="conteudo da mensagem">
                    <i class="fa fa-info-circle"></i>
                </span>
            </legend>

            <asp:GridView ID="gvFuncionario" runat="server" AutoGenerateColumns="False"
                CssClass="table table-hover table-striped " OnRowCommand="gvFuncionario_RowCommand" DataKeyNames="_IdFuncionario">
                <Columns>
                    <asp:BoundField DataField="_IdFuncionario" HeaderText="ID" Visible="false" />
                    <asp:BoundField DataField="_Nome" HeaderText="Nome" />
                    <asp:BoundField DataField="_Funcao" HeaderText="Função" ItemStyle-CssClass="  hidden-xs hidden-sm" HeaderStyle-CssClass="  hidden-xs hidden-sm" />
                    <asp:BoundField DataField="_Status" HeaderText="Status" />
                    <asp:BoundField DataField="_HoraEntrada" HeaderText="Entrada" ItemStyle-CssClass="  hidden-xs hidden-sm" HeaderStyle-CssClass="  hidden-xs hidden-sm" />
                    <asp:BoundField DataField="_HoraSaida" HeaderText="Saida" ItemStyle-CssClass="  hidden-xs hidden-sm" HeaderStyle-CssClass="  hidden-xs hidden-sm" />
                    <asp:BoundField DataField="_Profissao" HeaderText="Profissão" ItemStyle-CssClass="  hidden-xs " HeaderStyle-CssClass="  hidden-xs " />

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

    <div class="modal fade" id="modalPopUpImagem" role="dialog" aria-labelledby="largeModal" aria-hidden="true">
        <div class="modal-dialog modal-lg">
            <div class="modal-content ModalAdvert">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-hidden="true"><font><font>×</font></font></button>
                    <h4 class="modal-title">Editor de Imagem
                    </h4>
                </div>
                <div class="modal-body">

                    <div class="row">
                        <div class="col-md-12">

                            <asp:Image CssClass="cropbox" ID="imgPhoto" runat="server" />



                            <%--variaveis para recorte de imagem--%>
                            <asp:HiddenField ID="txtX" runat="server" />
                            <asp:HiddenField ID="txtY" runat="server" />
                            <asp:HiddenField ID="txtW" runat="server" />
                            <asp:HiddenField ID="txtH" runat="server" />
                        </div>
                    </div>

                </div>
                <div class="modal-footer">
                    <div class="form-group">
                        <div class="col-md-12">
                            <div class="pull-right">
                                <asp:Button ID="btnSaveImgEdit" runat="server" class="btn btn-primary" Text="Salvar" OnClick="btnSaveImgEdit_Click" />
                                <button type="button" class="btn btn-danger" data-dismiss="modal"><font><font>Fechar</font></font></button>
                            </div>
                        </div>
                    </div>
                </div>

            </div>
        </div>
    </div>
</asp:Content>
