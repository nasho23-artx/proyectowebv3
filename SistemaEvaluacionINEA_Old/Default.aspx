<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="SistemaEvaluacionINEA.Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="row fade-in">
        <div class="col-12 mb-4">
            <h2 class="fw-bold" id="lblBienvenida" runat="server">Bienvenido</h2>
            <p class="text-muted">Sistema de Evaluación Digital INEA</p>
        </div>
    </div>

    <!-- Panel Administrativo -->
    <asp:Panel ID="pnlAdmin" runat="server" Visible="false" CssClass="row g-4 fade-in">
        <div class="col-md-4">
            <div class="card border-primary border-bottom border-3 h-100">
                <div class="card-body">
                    <div class="d-flex align-items-center">
                        <div class="flex-shrink-0 bg-primary bg-opacity-10 text-primary rounded-circle p-3">
                            <i class="fa-solid fa-users fa-2x"></i>
                        </div>
                        <div class="flex-grow-1 ms-3">
                            <h6 class="text-muted mb-1">Total Alumnos</h6>
                            <h3 class="fw-bold mb-0" id="lblTotalAlumnos" runat="server">0</h3>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-success border-bottom border-3 h-100">
                <div class="card-body">
                    <div class="d-flex align-items-center">
                        <div class="flex-shrink-0 bg-success bg-opacity-10 text-success rounded-circle p-3">
                            <i class="fa-solid fa-file-signature fa-2x"></i>
                        </div>
                        <div class="flex-grow-1 ms-3">
                            <h6 class="text-muted mb-1">Exámenes Activos</h6>
                            <h3 class="fw-bold mb-0" id="lblExamenesActivos" runat="server">0</h3>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="col-md-4">
            <div class="card border-warning border-bottom border-3 h-100">
                <div class="card-body">
                    <div class="d-flex align-items-center">
                        <div class="flex-shrink-0 bg-warning bg-opacity-10 text-warning rounded-circle p-3">
                            <i class="fa-solid fa-chart-line fa-2x"></i>
                        </div>
                        <div class="flex-grow-1 ms-3">
                            <h6 class="text-muted mb-1">Promedio General</h6>
                            <h3 class="fw-bold mb-0" id="lblPromedio" runat="server">0.0</h3>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        
        <div class="col-12 mt-4">
            <div class="d-flex gap-2">
                <a href="Alumnos.aspx" class="btn btn-primary rounded-pill px-4"><i class="fa-solid fa-user-plus me-2"></i> Gestionar Alumnos</a>
                <a href="Examenes.aspx" class="btn btn-outline-primary rounded-pill px-4"><i class="fa-solid fa-book me-2"></i> Banco de Exámenes</a>
            </div>
        </div>
    </asp:Panel>

    <!-- Panel Alumno -->
    <asp:Panel ID="pnlAlumno" runat="server" Visible="false" CssClass="row g-4 fade-in">
        <div class="col-lg-8">
            <div class="card h-100">
                <div class="card-header bg-white border-bottom-0 pt-4 pb-0">
                    <h5 class="fw-bold text-dark"><i class="fa-solid fa-clock-rotate-left text-warning me-2"></i> Mis Exámenes Pendientes</h5>
                </div>
                <div class="card-body">
                    <asp:Repeater ID="rptExamenesPendientes" runat="server">
                        <HeaderTemplate>
                            <div class="list-group list-group-flush">
                        </HeaderTemplate>
                        <ItemTemplate>
                            <div class="list-group-item px-0 py-3 d-flex justify-content-between align-items-center border-bottom">
                                <div>
                                    <h6 class="fw-bold mb-1"><%# Eval("Titulo") %></h6>
                                    <span class="badge bg-secondary rounded-pill"><%# Eval("NombreMateria") %></span>
                                </div>
                                <a href="AplicacionExamen.aspx?id=<%# Eval("IdExamen") %>" class="btn btn-sm btn-success rounded-pill px-3">Realizar <i class="fa-solid fa-arrow-right ms-1"></i></a>
                            </div>
                        </ItemTemplate>
                        <FooterTemplate>
                            </div>
                        </FooterTemplate>
                    </asp:Repeater>
                    <asp:Label ID="lblSinExamenes" runat="server" CssClass="text-muted d-block mt-2" Visible="false">No tienes exámenes pendientes.</asp:Label>
                </div>
            </div>
        </div>
        
        <div class="col-lg-4">
            <div class="card bg-inea text-white h-100">
                <div class="card-body text-center d-flex flex-column justify-content-center">
                    <i class="fa-solid fa-award fa-4x mb-3 text-warning"></i>
                    <h4 class="fw-bold">Historial</h4>
                    <p class="small text-white-50">Consulta tus calificaciones y descarga tus comprobantes en PDF.</p>
                    <a href="RevisarExamen.aspx" class="btn btn-light rounded-pill text-primary fw-bold mt-2">Ver Calificaciones</a>
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
