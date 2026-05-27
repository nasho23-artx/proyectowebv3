<%@ Page Title="Revisión de Examen" Language="C#" MasterPageFile="~/Shared/Site.Master" AutoEventWireup="true" CodeBehind="RevisarExamen.aspx.cs" Inherits="SistemaEvaluacionINEA.RevisarExamen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row justify-content-center fade-in">
        <div class="col-lg-8">
            <div class="card shadow-sm border-0 mb-4">
                <div class="card-body text-center p-5">
                    <i class="fa-solid fa-file-circle-check fa-4x text-success mb-3"></i>
                    <h3 class="fw-bold text-dark">¡Examen Completado!</h3>
                    <p class="text-muted">Tus respuestas han sido registradas exitosamente.</p>
                    
                    <div class="display-1 fw-bold text-primary my-4" id="lblCalificacion" runat="server">0.0</div>
                    <p class="fs-5 text-secondary">Calificación Final</p>

                    <div class="mt-4">
                        <asp:Button ID="btnDescargarPDF" runat="server" Text="Descargar PDF Oficial" CssClass="btn btn-danger rounded-pill px-4 fw-bold shadow-sm" OnClick="btnDescargarPDF_Click" />
                        <a href="Default.aspx" class="btn btn-outline-secondary rounded-pill px-4 ms-2">Volver al Inicio</a>
                    </div>
                </div>
            </div>
            
            <!-- Aquí iría el repeater del detalle de respuestas si se quisiera mostrar a detalle -->
        </div>
    </div>
</asp:Content>
