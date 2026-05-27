<%@ Page Title="Portal de Alumnos" Language="C#" MasterPageFile="~/Shared/Site.Master" AutoEventWireup="true" CodeBehind="LoginAlumno.aspx.cs" Inherits="SistemaEvaluacionINEA.LoginAlumno" Async="true" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center align-items-center" style="min-height: 70vh;">
        <div class="col-md-5 col-lg-4">
            <div class="card p-4 shadow-lg border-0 rounded-4 fade-in">
                <div class="text-center mb-4">
                    <div class="bg-success text-white rounded-circle d-inline-flex justify-content-center align-items-center mb-3 shadow" style="width: 70px; height: 70px; font-size: 30px;">
                        <i class="fa-solid fa-user-graduate"></i>
                    </div>
                    <h4 class="fw-bold text-dark">Portal de Alumnos</h4>
                    <p class="text-muted small">Ingresa tu CURP para presentar tus evaluaciones</p>
                </div>
                
                <div class="mb-4">
                    <label class="form-label text-secondary fw-semibold small">CURP</label>
                    <div class="input-group">
                        <span class="input-group-text bg-light border-end-0"><i class="fa-solid fa-id-card text-muted"></i></span>
                        <asp:TextBox ID="txtCurp" runat="server" CssClass="form-control border-start-0 ps-0 text-uppercase" placeholder="18 caracteres" MaxLength="18" required="required"></asp:TextBox>
                    </div>
                    <div class="form-text">Tu CURP es tu única llave de acceso.</div>
                </div>

                <asp:Button ID="btnLoginCurp" runat="server" Text="Ingresar" CssClass="btn btn-success w-100 rounded-pill fw-bold py-2 shadow-sm" OnClick="btnLoginCurp_Click" />
                
                <div class="mt-4 text-center">
                    <a href="Login.aspx" class="text-decoration-none small text-muted">Acceso Administrativo</a>
                </div>
            </div>
        </div>
    </div>

    <script>
        // Validar en cliente que sean 18 caracteres
        document.getElementById('<%= btnLoginCurp.ClientID %>').addEventListener('click', function(e) {
            var curp = document.getElementById('<%= txtCurp.ClientID %>').value.trim();
            if(curp.length !== 18) {
                e.preventDefault();
                showWarningAlert('CURP Inválida', 'La CURP debe tener exactamente 18 caracteres.');
            }
        });
    </script>
</asp:Content>
