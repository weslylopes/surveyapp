using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.BO;
using Servidor.MODEL;
using System.IO;
using System.Drawing;
using System.Drawing.Imaging;

namespace CamadaWEB.ADM
{
    public partial class WFFuncionario : System.Web.UI.Page
    {
        DateTime data;
        Filial ObjFilial;
        static string vFoto;
        string imgtext;
        FuncionarioBO objFuncionarioBO = new FuncionarioBO();
        IList<Funcionario> ListaFuncionario = new List<Funcionario>();
        private static string sImgFile;
        private static string sFileName;
        private string sFileNameResize;//nome da imagem apos definicao de tamnho e renomear.
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((((Filial)Session["Filial"])) == null)
                return;
            else
                ObjFilial = ((Filial)Session["Filial"]);
            if (!IsPostBack)
            {
                CarregarGrid();
                CarregaEstado();
                //CarregarFuncoes();
            }
        }

        protected void btnSalvarIncluir_Click(object sender, EventArgs e)
        {
            try
            {
                Funcionario objFuncionario = new Funcionario();

                if (!DateTime.TryParse(txtDataNascimento.Text, out data))
                    throw new Exception("DATA INVÁLIDA!");
                else
                {
                    if (!String.IsNullOrEmpty(lblIdFuncionario.Text))
                        objFuncionario._IdFuncionario = Convert.ToInt32(lblIdFuncionario.Text);

                    objFuncionario._Cidade = ddlCidade.SelectedValue;
                    objFuncionario._Endereco = txtEndereco.Text.ToUpper();
                    objFuncionario._Estado = ddlEstado.SelectedValue;
                    objFuncionario._Profissao = txtProfissao.Text.ToUpper();
                    objFuncionario._Nome = txtNome.Text.ToUpper();
                    objFuncionario._Sobrenome = txtSobrenome.Text.ToUpper();
                    objFuncionario._Profissao = txtProfissao.Text.ToUpper();
                    objFuncionario._RG = txtRG.Text.ToUpper();
                    objFuncionario._Cpf = txtCPF.Text.ToUpper();
                    objFuncionario._Bairro = txtBairro.Text.ToUpper();
                    objFuncionario._DataNascimento = Convert.ToDateTime(txtDataNascimento.Text);
                    objFuncionario._HoraEntrada = ddlHoraEntrada.SelectedValue + ddlMinEntrada.SelectedValue;
                    objFuncionario._HoraSaida = ddlHoraSaida.SelectedValue + ddlMinSaida.SelectedValue;
                    objFuncionario._Status = ddlStatus.SelectedValue;

                    if (!fupFoto.HasFile == false)
                        objFuncionario._Foto = TratarFoto("Normal");
                    else
                        objFuncionario._Foto = vFoto;

                    //verifica se a imagem foi convertida em Base64 no metodo tratarFoto, caso não busca a foto finalizada para realizar
                    if (imgtext == null)
                        objFuncionario._Imgtext = Server.MapPath("/ADM/assets/img/func/ImgFinal/") + objFuncionario._Foto;
                    else
                        objFuncionario._Imgtext = imgtext;

                    objFuncionario._IdFilial = ObjFilial._IdFilial;
                    objFuncionario._Funcao = ddlFuncao.SelectedValue;
                    objFuncionario._IdCliente = ObjFilial._Cliente._IdCliente;

                    objFuncionarioBO.Gravar(objFuncionario);

                    lblMensagemModal.Text = "Funcionário salvo com sucesso!";
                    lblMensagemModal.CssClass = "text-success";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                    LimparCampo();
                    CarregarGrid();
                }
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }

        }

        protected void btnExcluir_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(lblIdFuncionario.Text))
                    throw new Exception(" Selecione o funcionário novamente!");
                objFuncionarioBO.Apagar(Convert.ToInt32(lblIdFuncionario.Text));

                lblMensagemModal.Text = "Funcionário excluido com sucesso ! ";
                lblMensagemModal.CssClass = "text-sucsess";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                LimparCampo();
                CarregarGrid();
            }
            catch (Exception ex)
            {
                lblMensagemModal.Text = "Erro Ao excluir o funcionário ! " + ex.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
        }

        protected void btnNovo_Click(object sender, EventArgs e)
        {
            LimparCampo();
        }

        protected void CarregarGrid()
        {
            try
            {
                ListaFuncionario = objFuncionarioBO.TodosFuncionariosFilial(ObjFilial._IdFilial);

                if (ListaFuncionario != null)
                {


                    foreach (var item in ListaFuncionario)
                    {
                        if (item._HoraEntrada == "0")
                            item._HoraEntrada = "00:00";
                        else
                            item._HoraEntrada = item._HoraEntrada.Substring(0, 2) + ":" + item._HoraEntrada.Substring(2, 2);
                        if (item._HoraSaida == "0")
                            item._HoraSaida = "00:00";
                        else
                            item._HoraSaida = item._HoraSaida.Substring(0, 2) + ":" + item._HoraSaida.Substring(2, 2);
                    }

                    gvFuncionario.DataSource = ListaFuncionario;
                    gvFuncionario.DataBind();
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected string TratarFoto(string definicao)
        {
            string retorno = "X";
            if (fupFoto.PostedFile.ContentLength < 8388608)
            {
                try
                {
                    string filename;
                    if (fupFoto.HasFile)
                    {
                        try
                        { //Aqui ele vai filtrar pelo tipo de arquivo 
                            if (fupFoto.PostedFile.ContentType == "image/jpeg"
                                || fupFoto.PostedFile.ContentType == "image/png"
                                || fupFoto.PostedFile.ContentType == "image/gif"
                                || fupFoto.PostedFile.ContentType == "image/bmp")
                            {
                                try
                                { //Obtem o HttpFileCollection 
                                    HttpFileCollection hfc = Request.Files;
                                    for (int i = 0; i < hfc.Count; i++)
                                    {
                                        HttpPostedFile hpf = hfc[i];
                                        if (hpf.ContentLength > 0)
                                        { //Pega o nome do arquivo 
                                            string nome = System.IO.Path.GetFileName(hpf.FileName);
                                            //Pega a extensão do arquivo 
                                            string extensao = Path.GetExtension(hpf.FileName);
                                            //Gera nome novo do Arquivo numericamente 
                                            filename = string.Format("{0:00000000000000}", GerarID());

                                            //atribui o nome do arquivo ao objeto
                                            retorno = filename + i + extensao;

                                            switch (definicao)
                                            {
                                                case "Normal":
                                                    //Caminho a onde será salvo 
                                                    hpf.SaveAs(Server.MapPath("/ADM/assets/img/func/ImgOriginal/") + filename + i + extensao);
                                                    //pega o arquivo já carregado "/Adm/imgUpload/" 
                                                    string pth = Server.MapPath("/ADM/assets/img/func/ImgOriginal/") + filename + i + extensao;
                                                    //Redefine altura e largura da imagem e Salva o arquivo + prefixo
                                                    imgtext = TratarFotos.resizeImageAndSaveCaminho(pth, 170, 170, "ImgOriginal", "ImgFinal");
                                                    break;

                                                case "Recorte":
                                                    //Caminho a onde será salvo 
                                                    hpf.SaveAs(Server.MapPath("/ADM/assets/img/func/ImgOriginal/") + filename + i + extensao);
                                                    sFileNameResize = filename + i + extensao;
                                                    //pega o arquivo já carregado "/Adm/imgUpload/" 
                                                    string pthR = Server.MapPath("/ADM/assets/img/func/ImgOriginal/") + filename + i + extensao;
                                                    //Redefine altura e largura da imagem e Salva o arquivo substituindo o diretorio
                                                    imgtext = TratarFotos.resizeImageAndSaveCaminho(pthR, 600, 400, "ImgOriginal", "EditExibe");
                                                    break;
                                            }
                                        }
                                    }
                                }
                                catch (Exception)
                                {

                                }

                            }
                            else
                            { // Mensagem notifica que é permitido carregar apenas 
                                // as imagens definida la em cima.                                 
                                lblMensagemModal.Text = "É permitido carregar apenas imagens!";
                                lblMensagemModal.CssClass = "text-danger";
                                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

                            }
                        }
                        catch (Exception ex)
                        { // Mensagem notifica quando ocorre erros 
                            lblMensagemModal.Text = "O arquivo não pôde ser carregado. O seguinte erro ocorreu: " + ex.Message;
                            lblMensagemModal.CssClass = "text-danger";
                            ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

                        }
                    }
                }
                catch (Exception ex)
                { // Mensagem notifica quando ocorre erros                     
                    lblMensagemModal.Text = "O arquivo não pôde ser carregado. O seguinte erro ocorreu: " + ex.Message;
                    lblMensagemModal.CssClass = "text-danger";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

                }
            }
            if (retorno == "X")
                retorno = "";
            return retorno;

        }

        public Int64 GerarID()
        {
            try
            {
                DateTime data = new DateTime();
                data = DateTime.Now;
                string s = data.ToString().Replace("/", "").Replace(":", "").Replace(" ", "");
                return Convert.ToInt64(s);
            }
            catch (Exception)
            {
                throw;
            }
        }

        protected void gvFuncionario_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            try
            {
                //if (e.CommandName == "CONSULTAS")                
                int posicaoLinha = int.Parse((string)e.CommandArgument);
                int id = Convert.ToInt32(gvFuncionario.DataKeys[posicaoLinha]["_IdFuncionario"]);
                Funcionario objFuncionario = new Funcionario();
                objFuncionario = objFuncionarioBO.BuscarFuncinarioID(id);

                lblIdFuncionario.Text = objFuncionario._IdFuncionario.ToString();
                txtNome.Text = objFuncionario._Nome;
                txtSobrenome.Text = objFuncionario._Sobrenome;
                txtProfissao.Text = objFuncionario._Profissao;
                txtDataNascimento.Text = objFuncionario._DataNascimento.ToString("dd/MM/yyyy");
                txtRG.Text = objFuncionario._RG;
                txtCPF.Text = objFuncionario._Cpf;
                txtEndereco.Text = objFuncionario._Endereco;
                txtBairro.Text = objFuncionario._Bairro;
                ddlEstado.SelectedValue = objFuncionario._Estado;
                CarregaCidade(objFuncionario._Estado);

                ddlCidade.SelectedValue = objFuncionario._Cidade;                
                ddlFuncao.SelectedValue = objFuncionario._Funcao;
                ddlStatus.Text = objFuncionario._Status;
                imgFuncionario.ImageUrl = "~\\ADM\\assets\\img\\func\\ImgFinal\\" + objFuncionario._Foto;
                vFoto = objFuncionario._Foto;
                if (objFuncionario._HoraEntrada == "0")
                {
                    ddlHoraEntrada.SelectedValue = "00";
                    ddlMinEntrada.SelectedValue = "00";
                }
                else
                {
                    ddlHoraEntrada.SelectedValue = objFuncionario._HoraEntrada.Substring(0, 2);
                    ddlMinEntrada.SelectedValue = objFuncionario._HoraEntrada.Substring(2);
                }
                if (objFuncionario._HoraSaida == "0")
                {
                    ddlHoraSaida.SelectedValue = "23";
                    ddlMinSaida.SelectedValue = "59";
                }
                else
                {
                    ddlHoraSaida.SelectedValue = objFuncionario._HoraSaida.Substring(0, 2);
                    ddlMinSaida.SelectedValue = objFuncionario._HoraSaida.Substring(2,2);
                }
            }
            catch (Exception)
            {

                throw;
            }

        }


        protected void LimparCampo()
        {
            try
            {
                lblIdFuncionario.Text = "";
                txtNome.Text = "";
                txtSobrenome.Text = "";
                txtDataNascimento.Text = "";
                txtRG.Text = "";
                txtCPF.Text = "";
                txtEndereco.Text = "";
                txtBairro.Text = "";
                //txtCidade.Text = "";
                txtProfissao.Text = "";
                //txtCidade.Text = "";
                ddlEstado.SelectedValue = "Selecione";
                //ddlFuncao.SelectedValue = "";
                ddlStatus.SelectedValue = "";
                vFoto = "";
                imgFuncionario.ImageUrl = "~\\ADM\\assets\\img\\func\\ImgSystem\\pessoa.jpg";
                ddlHoraEntrada.SelectedValue = "00";
                ddlMinEntrada.SelectedValue = "00";
                ddlHoraSaida.SelectedValue = "23";
                ddlMinSaida.SelectedValue = "59";
            }
            catch (Exception)
            {

                throw;
            }
        }

        protected void btnEditarImg_Click(object sender, EventArgs e)
        {
            //Verificar se existe algum arquivo
            if (fupFoto.HasFile)
            {
                bool bValido = false;
                string sPath = Server.MapPath("/ADM/assets/img/func/ImgOriginal/"); //caminho onde vai ser salva a imagem
                sFileName = fupFoto.FileName;
                sImgFile = sPath + sFileName;

                //Verifica se é imagem
                string fileExtension = System.IO.Path.GetExtension(sFileName).ToLower();
                foreach (string extension in new string[] { ".gif", ".png", ".jpeg", ".jpg" })
                {
                    if (fileExtension == extension)
                        bValido = true;
                }

                if (bValido)
                {
                    try
                    {
                        //Cria o diretorio se ainda não existir
                        if (!Directory.Exists(sPath))
                            Directory.CreateDirectory(sPath);

                        //Salvar imagem
                        //fupFoto.SaveAs(sImgFile);
                        TratarFoto("Recorte");

                        //recebe nome dado pelo metodo TratarFotos
                        sFileName = sFileNameResize;

                        //redefine o caminho da imagem recortada
                        sImgFile = Server.MapPath("/ADM/assets/img/func/EditExibe/") + sFileName;

                        //atribui a imagem redefinida as zonas para apresentação
                        imgPhoto.ImageUrl = "~\\ADM\\assets\\img\\func\\EditExibe\\" + sFileName;
                        imgFuncionario.ImageUrl = "~\\ADM\\assets\\img\\func\\ImgOriginal\\" + sFileName;

                    }
                    catch (Exception ex)
                    {
                        lblMensagemModal.Text = "Ocorreu o seguinte erro:" + ex;
                        lblMensagemModal.CssClass = "text-danger";
                        ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                    }
                }
                else
                {
                    lblMensagemModal.Text = "O arquivo selecionado não e válido";
                    lblMensagemModal.CssClass = "text-danger";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                }
            }
            else
            {
                lblMensagemModal.Text = "Nenhum arquivo selecionado";
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
            ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpImagem').modal('toggle');</script>");
        }

        protected void btnSaveImgEdit_Click(object sender, EventArgs e)
        {
            //Validando se foi selecionada alguma parte da imagem.
            if (string.IsNullOrEmpty(txtX.Value))
            {
                lblMensagemModal.Text = "Selecione a parte da imagem a ser recortada!";
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
            else
            {
                int x = Convert.ToInt32(txtX.Value);
                int y = Convert.ToInt32(txtY.Value);
                int w = Convert.ToInt32(txtW.Value);
                int h = Convert.ToInt32(txtH.Value);
                //Verificar se a parte selecionada é maior que zero.
                if (w < 1 || h < 1)
                {
                    lblMensagemModal.Text = "Selecione a parte da imagem a ser recortada!";
                    lblMensagemModal.CssClass = "text-danger";
                    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                }
                else
                {
                    //Cortar imagem
                    Rectangle cropRect = new Rectangle(x, y, w, h);
                    Bitmap src = System.Drawing.Image.FromFile(sImgFile) as Bitmap;
                    Bitmap target = new Bitmap(cropRect.Width, cropRect.Height);

                    using (Graphics g = Graphics.FromImage(target))
                    {
                        g.DrawImage(src,
                            new Rectangle(0, 0, target.Width, target.Height), cropRect, GraphicsUnit.Pixel);

                    }

                    //string sFileName = "imagem_recortada.jpg";

                    //Salvar imagem recortada                    
                    target.Save(Server.MapPath("/ADM/assets/img/func/EditTemp/") + sFileName);

                    string pth = Server.MapPath("/ADM/assets/img/func/EditTemp/") + sFileName;
                    //Redefine altura e largura da imagem e Salva substituindo diretorio
                    TratarFotos.resizeImageAndSaveCaminho(pth, 170, 170, "EditTemp", "ImgFinal");

                    //Exibir imagem recortada
                    imgFuncionario.ImageUrl = "~\\ADM\\assets\\img\\func\\ImgFinal\\" + sFileName;
                    vFoto = sFileName;

                    target.Dispose();
                    src.Dispose();
                }
            }
        }


        protected void CarregaEstado()
        {
            ddlEstado.DataSource = Enum.GetNames(typeof(Estado));
            ddlEstado.DataBind();
        }

        private void CarregaCidade(string estado)
        {
            UtilitarioBO objbo = new UtilitarioBO();
            ddlCidade.DataSource = objbo.EnumCidadeList(estado);
            ddlCidade.DataTextField = "Name";
            ddlCidade.DataValueField = "Codigo";
            ddlCidade.DataBind();
        }
        protected void ddlEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            CarregaCidade(ddlEstado.SelectedValue.ToString());
        }

        protected void CarregarFuncoes()
        {
            try
            {                
                FuncaoBO objFuncaoBO = new FuncaoBO();
                ddlFuncao.DataSource = objFuncaoBO.TodosFuncaoFilial(ObjFilial._IdFilial);
                ddlFuncao.DataBind();
            }
            catch (Exception erro)
            {
                throw;
            }

        }
    }
}