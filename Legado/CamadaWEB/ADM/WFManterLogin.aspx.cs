using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using Servidor.BO;
using Servidor.MODEL;
using Newtonsoft.Json;
using MessagingToolkit.QRCode.Codec;
using MessagingToolkit.QRCode.Codec.Data;

namespace CamadaWEB.ADM
{
    public partial class WFManterLogin : System.Web.UI.Page
    {
        Filial ObjFilial;
        FilialBO objFililaBO = new FilialBO();
        Cliente cliente;
        protected void Page_Load(object sender, EventArgs e)
        {
            if ((((Filial)Session["Filial"])) == null)
                return;
            else
                ObjFilial = ((Filial)Session["Filial"]);
            if (!IsPostBack)
            {
                CarregaModuloMobile();
            }
        }

        protected void btnSalvar_Click(object sender, EventArgs e)
        {
            try
            {
                Filial ObjFilial = ((Filial)Session["Filial"]);
                Servidor.MODEL.MLogin objLogin = new Servidor.MODEL.MLogin();//Nome ambíguo da classe
                MLoginBO objLoginBO = new MLoginBO();

                if (String.IsNullOrEmpty(txtLogin.Text))
                    throw new Exception("INFORME O NOME DE LOGIN!");
                if (String.IsNullOrEmpty(txtSenha.Text))
                    throw new Exception("INFORME A SENHA!");
                if (txtSenha.Text != txtConfirmarSenha.Text)
                    throw new Exception("SENHA NÃO CONFERE!");

                objLogin._LoginNome = txtLogin.Text.ToUpper();
                objLogin._Senha = txtSenha.Text;
                objLogin._TipoAcesso = "AVALIACAO";
                objLogin._IdFilial = ObjFilial._IdFilial;
                objLogin._IdCliente = ObjFilial._Cliente._IdCliente;

                objLoginBO.GravarLogin(objLogin, "GRAVAR");

                txtLogin.Text = "";
                txtSenha.Text = "";
                txtConfirmarSenha.Text = "";

                lblMensagemModal.Text = "Login salvo com sucesso!";
                lblMensagemModal.CssClass = "text-success";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
            catch (Exception)
            {
                lblMensagemModal.Text = "ERRO AO GRAVAR LOGIN! ";
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");

            }
            
        }

        protected void btnSalvarConfgMobile_Click(object sender, EventArgs e)
        {
            try
            {
                if (String.IsNullOrEmpty(ObjFilial._Cliente._IpServidor))
                    throw new Exception("MATRIZ NÃO POSSUI ENDEREÇO IP DA API MOBILE!");
                //else if (String.IsNullOrEmpty(ObjFilial._Cliente._Porta))
                //    throw new Exception("MATRIZ NÃO POSSUI PORTA DE CONEXÃO DA API MOBILE!");

                Filial objfilial = new Filial(cliente);
                objfilial = ObjFilial;
                objfilial._Fonte = txtFonte.Text;
                objfilial._Loopexport = ddlLoopexport.SelectedValue;
                objfilial._Loopimport = ddlLoopimport.SelectedValue;

                if (ddlLoopexport.SelectedValue == "true")
                    objfilial._Timeexport = txtTimeexport.Text;
                else
                    objfilial._Timeexport = "0";
            

                if (ddlLoopimport.SelectedValue == "true")
                    objfilial._Timeimport = txtTimeimport.Text;
                else
                    objfilial._Timeimport = "0";
            
            
                objFililaBO.UpdateQrCode(objfilial);
                
                ObjFilial = objFililaBO.BuscarPeloID(ObjFilial._IdFilial);
                Session["FILIAL"] = ObjFilial;

                GerarQrCode();
            }
            catch (Exception erro)
            {
                lblMensagemModal.Text = "FALHA AO GRAVAR INFORMAÇÕES DO QRCODE! <br>" + erro.Message;
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
        }

        protected void GerarQrCode()
        {
            try { 
                

                Qrcode Qr = new Qrcode();
                Qr._IdCLiente = ObjFilial._Cliente._IdCliente;
                Qr._IdFilial = ObjFilial._IdFilial;
                Qr._Fonte = ObjFilial._Fonte;
                Qr._ImportBool = ObjFilial._Loopimport;
                Qr._ExportBool = ObjFilial._Loopexport;
                Qr._TimeImport = ObjFilial._Timeimport;
                Qr._TimeExport = ObjFilial._Timeexport;
                Qr._IpServidor = ObjFilial._Cliente._IpServidor;
                Qr._Porta = ObjFilial._Cliente._Porta;

                string json = JsonConvert.SerializeObject(Qr, Formatting.Indented);

                TratarFotos objTrata = new TratarFotos();
                //try
                //{
                    QRCodeEncoder qe = new QRCodeEncoder();
                    System.Drawing.Bitmap imgBit = qe.Encode(json);
                //}
                //catch (Exception erro)
                //{
                //    lblMensagemModal.Text = erro.Message;
                //    lblMensagemModal.CssClass = "text-danger";
                //    ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
                //}
                

                imgQrCode.ImageUrl = "data:image/gif;base64," + objTrata.ImageToBase64(imgBit, System.Drawing.Imaging.ImageFormat.Gif);
            }
            catch {
                lblMensagemModal.Text = "FALHA AO PREPARAR QRCODE! ";
                lblMensagemModal.CssClass = "text-danger";
                ClientScript.RegisterStartupScript(GetType(), "Show", "<script> $('#modalPopUpAdvertencia').modal('toggle');</script>");
            }
        }

        protected void CarregaModuloMobile()
        {
            txtTimeimport.Text = ObjFilial._Timeimport;
            txtTimeexport.Text = ObjFilial._Timeexport;
            txtFonte.Text = ObjFilial._Fonte;
            ddlLoopexport.SelectedValue = ObjFilial._Loopexport;
            ddlLoopimport.SelectedValue = ObjFilial._Loopimport;
            GerarQrCode();
        }

        private class Qrcode
        {
            public string _ImportBool { get; set; }
            public string _ExportBool { get; set; }
            public string _TimeImport { get; set; }
            public string _TimeExport { get; set; }
            public string _Fonte { get; set; }
            public string _IpServidor { get; set; }
            public string _Porta { get; set; }
            public int _IdFilial { get; set; }
            public int _IdCLiente { get; set; }
        }
    }
}