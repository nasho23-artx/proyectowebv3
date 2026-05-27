<%@ Page Title="Acceso Administrativo" Language="C#" MasterPageFile="~/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="SistemaEvaluacionINEA.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center align-items-center" style="min-height: 70vh;">
        <div class="col-md-5 col-lg-4">
            <div class="card p-4 shadow-lg border-0 rounded-4 fade-in">
                <div class="text-center mb-4">
                    <div class="bg-inea text-white rounded-circle d-inline-flex justify-content-center align-items-center mb-3 shadow" style="width: 70px; height: 70px; font-size: 30px;">
                        <i class="fa-solid fa-user-shield"></i>
                    </div>
                    <h4 class="fw-bold text-dark">Personal INEA</h4>
                    <p class="text-muted small">Ingresa tus credenciales para acceder</p>
                </div>
                
                <div class="mb-3">
                    <label class="form-label text-secondary fw-semibold small">Usuario</label>
                    <div class="input-group">
                        <span class="input-group-text bg-light border-end-0"><i class="fa-solid fa-user text-muted"></i></span>
                        <asp:TextBox ID="txtUsuario" runat="server" CssClass="form-control border-start-0 ps-0" placeholder="Ej. admin" required="required"></asp:TextBox>
                    </div>
                </div>
                
                <div class="mb-4">
                    <label class="form-label text-secondary fw-semibold small">Contraseña</label>
                    <div class="input-group">
                        <span class="input-group-text bg-light border-end-0"><i class="fa-solid fa-lock text-muted"></i></span>
                        <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control border-start-0 ps-0" TextMode="Password" placeholder="••••••••" required="required"></asp:TextBox>
                    </div>
                </div>

                <asp:Button ID="btnLogin" runat="server" Text="Iniciar Sesión" CssClass="btn btn-primary w-100 rounded-pill fw-bold py-2 shadow-sm" OnClick="btnLogin_Click" />
                
                <div class="mt-4 text-center">
                    <p class="small text-muted mb-0">¿Eres alumno?</p>
                    <a href="LoginAlumno.aspx" class="text-decoration-none fw-bold text-primary">Acceso para Alumnos <i class="fa-solid fa-arrow-right ms-1"></i></a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
