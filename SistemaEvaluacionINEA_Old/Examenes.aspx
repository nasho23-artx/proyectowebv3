<%@ Page Title="Banco de Exámenes" Language="C#" MasterPageFile="~/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Examenes.aspx.cs" Inherits="SistemaEvaluacionINEA.Examenes" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm border-0 fade-in">
        <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
            <h5 class="mb-0 fw-bold text-dark"><i class="fa-solid fa-book-open text-success me-2"></i> Exámenes Disponibles</h5>
        </div>
        <div class="card-body">
            <div class="accordion" id="accordionExamenes">
                <asp:Repeater ID="rptExamenes" runat="server" OnItemDataBound="rptExamenes_ItemDataBound">
                    <ItemTemplate>
                        <div class="accordion-item border-0 shadow-sm mb-3 rounded-3 overflow-hidden">
                            <h2 class="accordion-header" id='heading<%# Eval("IdExamen") %>'>
                                <button class="accordion-button collapsed fw-bold" type="button" data-bs-toggle="collapse" data-bs-target='#collapse<%# Eval("IdExamen") %>' aria-expanded="false" aria-controls='collapse<%# Eval("IdExamen") %>'>
                                    <%# Eval("Titulo") %> - <span class="badge bg-primary ms-2"><%# Eval("NombreMateria") %></span>
                                </button>
                            </h2>
                            <div id='collapse<%# Eval("IdExamen") %>' class="accordion-collapse collapse" aria-labelledby='heading<%# Eval("IdExamen") %>' data-bs-parent="#accordionExamenes">
                                <div class="accordion-body bg-light">
                                    <div class="d-flex justify-content-end mb-3 gap-2">
                                        <button type="button" class="btn btn-sm btn-outline-success rounded-pill" onclick="importarPreguntas()"><i class="fa-solid fa-file-import me-1"></i> Importar CSV/JSON</button>
                                        <button type="button" class="btn btn-sm btn-primary rounded-pill"><i class="fa-solid fa-plus me-1"></i> Agregar Pregunta</button>
                                    </div>
                                    <ul class="list-group list-group-flush">
                                        <asp:Repeater ID="rptPreguntas" runat="server">
                                            <ItemTemplate>
                                                <li class="list-group-item bg-transparent border-bottom border-light px-0">
                                                    <strong>Q:</strong> <%# Eval("TextoPregunta") %>
                                                    <span class="badge bg-secondary float-end"><%# Eval("Puntaje") %> pts</span>
                                                </li>
                                            </ItemTemplate>
                                        </asp:Repeater>
                                        <asp:Label ID="lblSinPreguntas" runat="server" CssClass="text-muted small" Visible="false">No hay preguntas registradas.</asp:Label>
                                    </ul>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ScriptContent" runat="server">
    <script>
        function importarPreguntas() {
            Swal.fire({
                title: 'Importar Preguntas',
                text: 'Seleccione un archivo CSV o JSON para importar masivamente.',
                input: 'file',
                inputAttributes: {
                    'accept': '.csv, .json',
                    'aria-label': 'Subir archivo de preguntas'
                },
                showCancelButton: true,
                confirmButtonText: 'Subir',
                cancelButtonText: 'Cancelar'
            }).then((result) => {
                if (result.isConfirmed && result.value) {
                    showSuccessAlert('Simulación', 'Archivo procesado e insertado correctamente.');
                }
            });
        }
    </script>
</asp:Content>
