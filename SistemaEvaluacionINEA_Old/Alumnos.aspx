<%@ Page Title="Gestión de Alumnos" Language="C#" MasterPageFile="~/Shared/Site.Master" AutoEventWireup="true" CodeBehind="Alumnos.aspx.cs" Inherits="SistemaEvaluacionINEA.Alumnos" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div class="card shadow-sm border-0 mb-4 fade-in">
        <div class="card-header bg-white py-3 d-flex justify-content-between align-items-center">
            <h5 class="mb-0 fw-bold text-dark"><i class="fa-solid fa-users text-primary me-2"></i> Directorio de Alumnos</h5>
            <button type="button" class="btn btn-primary rounded-pill btn-sm shadow-sm" data-bs-toggle="modal" data-bs-target="#modalAlumno" onclick="nuevoAlumno()">
                <i class="fa-solid fa-plus me-1"></i> Registrar Alumno
            </button>
        </div>
        <div class="card-body">
            <!-- Tabla responsiva -->
            <table id="tblAlumnos" class="table table-hover dt-responsive nowrap w-100 align-middle">
                <thead class="table-light">
                    <tr>
                        <th>ID</th>
                        <th>Nombre Completo</th>
                        <th>CURP</th>
                        <th>Nivel</th>
                        <th>Fecha Registro</th>
                        <th class="text-center">Acciones</th>
                    </tr>
                </thead>
                <tbody>
                    <asp:Repeater ID="rptAlumnos" runat="server">
                        <ItemTemplate>
                            <tr>
                                <td><%# Eval("IdAlumno") %></td>
                                <td class="fw-bold"><%# Eval("NombreCompleto") %></td>
                                <td><span class="badge bg-light text-dark border"><%# Eval("CURP") %></span></td>
                                <td><%# Eval("NombreNivel") %></td>
                                <td><%# Eval("FechaRegistro", "{0:dd/MM/yyyy}") %></td>
                                <td class="text-center">
                                    <!-- Botón para editar (abre modal dinámicamente) -->
                                    <button type="button" class="btn btn-sm btn-outline-primary rounded-circle me-1 btn-edit" 
                                        data-id='<%# Eval("IdAlumno") %>' 
                                        data-nombre='<%# Eval("NombreCompleto") %>' 
                                        data-curp='<%# Eval("CURP") %>' 
                                        data-idnivel='<%# Eval("IdNivel") %>' 
                                        title="Editar">
                                        <i class="fa-solid fa-pen"></i>
                                    </button>
                                </td>
                            </tr>
                        </ItemTemplate>
                    </asp:Repeater>
                </tbody>
            </table>
        </div>
    </div>

    <!-- Modal para Altas/Modificaciones -->
    <div class="modal fade" id="modalAlumno" tabindex="-1" aria-labelledby="modalAlumnoLabel" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content border-0 shadow">
                <div class="modal-header bg-primary text-white">
                    <h5 class="modal-title fw-bold" id="modalAlumnoLabel">Datos del Alumno</h5>
                    <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body p-4">
                    <asp:HiddenField ID="hdfIdAlumno" runat="server" Value="0" />
                    
                    <div class="mb-3">
                        <label class="form-label fw-semibold">Nombre Completo</label>
                        <asp:TextBox ID="txtNombre" runat="server" CssClass="form-control" required="required"></asp:TextBox>
                    </div>
                    
                    <div class="mb-3">
                        <label class="form-label fw-semibold">CURP</label>
                        <asp:TextBox ID="txtCurp" runat="server" CssClass="form-control text-uppercase" MaxLength="18" required="required"></asp:TextBox>
                        <div class="form-text">Exactamente 18 caracteres.</div>
                    </div>

                    <div class="mb-4">
                        <label class="form-label fw-semibold">Nivel Educativo</label>
                        <asp:DropDownList ID="ddlNivel" runat="server" CssClass="form-select">
                            <asp:ListItem Value="1" Text="Inicial"></asp:ListItem>
                            <asp:ListItem Value="2" Text="Primaria"></asp:ListItem>
                            <asp:ListItem Value="3" Text="Secundaria"></asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    
                    <div class="d-grid gap-2">
                        <asp:Button ID="btnGuardar" runat="server" Text="Guardar Cambios" CssClass="btn btn-primary rounded-pill fw-bold shadow-sm" OnClick="btnGuardar_Click" OnClientClick="return validarFormulario();" />
                    </div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ScriptContent" runat="server">
    <script>
        function nuevoAlumno() {
            document.getElementById('<%= hdfIdAlumno.ClientID %>').value = "0";
            document.getElementById('<%= txtNombre.ClientID %>').value = "";
            document.getElementById('<%= txtCurp.ClientID %>').value = "";
            document.getElementById('<%= ddlNivel.ClientID %>').value = "1";
        }

        function editarAlumno(id, nombre, curp, idNivel) {
            document.getElementById('<%= hdfIdAlumno.ClientID %>').value = id;
            document.getElementById('<%= txtNombre.ClientID %>').value = nombre;
            document.getElementById('<%= txtCurp.ClientID %>').value = curp;
            document.getElementById('<%= ddlNivel.ClientID %>').value = idNivel;
            var modal = new bootstrap.Modal(document.getElementById('modalAlumno'));
            modal.show();
        }

        function validarFormulario() {
            var curp = document.getElementById('<%= txtCurp.ClientID %>').value.trim();
            if (curp.length !== 18) {
                showWarningAlert("Validación", "La CURP debe tener exactamente 18 caracteres.");
                return false;
            }
            return true;
        }

        $(document).ready(function() {
            // Manejador de eventos delegado para los botones de editar
            $('#tblAlumnos').on('click', '.btn-edit', function() {
                var id = $(this).data('id');
                var nombre = $(this).data('nombre');
                var curp = $(this).data('curp');
                var idNivel = $(this).data('idnivel');
                editarAlumno(id, nombre, curp, idNivel);
            });
        });
    </script>
</asp:Content>
