<%@ Page Title="Realizar Examen" Language="C#" MasterPageFile="~/Shared/Site.Master" AutoEventWireup="true" CodeBehind="AplicacionExamen.aspx.cs" Inherits="SistemaEvaluacionINEA.AplicacionExamen" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <asp:HiddenField ID="hdfIdExamen" runat="server" />
    <asp:HiddenField ID="hdfIdAlumno" runat="server" />
    
    <div class="row justify-content-center fade-in" id="examContainer" style="display:none;">
        <div class="col-lg-8">
            <!-- Barra de Progreso -->
            <div class="progress mb-4" style="height: 10px;">
                <div id="progressBar" class="progress-bar bg-success progress-bar-striped progress-bar-animated" role="progressbar" style="width: 0%"></div>
            </div>

            <!-- Contenedor de la Pregunta -->
            <div class="card shadow-lg border-0 rounded-4">
                <div class="card-header bg-inea text-white py-3 rounded-top-4">
                    <div class="d-flex justify-content-between align-items-center">
                        <span class="fw-bold" id="lblPreguntaActual">Pregunta 1 de X</span>
                        <span class="badge bg-light text-dark rounded-pill"><i class="fa-regular fa-clock me-1"></i> En curso</span>
                    </div>
                </div>
                <div class="card-body p-4 p-md-5">
                    <h3 class="question-card mb-4 text-dark" id="lblTextoPregunta">Cargando pregunta...</h3>
                    
                    <div id="opcionesContainer" class="d-grid gap-2">
                        <!-- Las opciones se inyectan via AJAX -->
                    </div>
                </div>
                <div class="card-footer bg-white border-top-0 p-4 d-flex justify-content-between rounded-bottom-4">
                    <button type="button" id="btnAnterior" class="btn btn-outline-secondary rounded-pill px-4" disabled><i class="fa-solid fa-arrow-left me-2"></i>Anterior</button>
                    <button type="button" id="btnSiguiente" class="btn btn-primary rounded-pill px-4">Siguiente<i class="fa-solid fa-arrow-right ms-2"></i></button>
                    <button type="button" id="btnFinalizar" class="btn btn-success rounded-pill px-4" style="display:none;">Finalizar Examen <i class="fa-solid fa-check ms-2"></i></button>
                </div>
            </div>
        </div>
    </div>
    
    <div id="loadingContainer" class="text-center py-5">
        <div class="spinner-border text-primary" role="status" style="width: 3rem; height: 3rem;">
            <span class="visually-hidden">Loading...</span>
        </div>
        <h5 class="mt-3 text-muted">Preparando tu examen...</h5>
    </div>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="ScriptContent" runat="server">
    <script>
        let preguntas = [];
        let indexActual = 0;
        let respuestasAlumno = [];

        $(document).ready(function () {
            let idExamen = $('#<%= hdfIdExamen.ClientID %>').val();
            if (idExamen) {
                cargarExamenAPI(idExamen);
            }
        });

        function cargarExamenAPI(idExamen) {
            $.ajax({
                url: 'api/Preguntas.ashx?action=get&idExamen=' + idExamen,
                type: 'GET',
                dataType: 'json',
                success: function (data) {
                    if (data && data.length > 0) {
                        preguntas = data;
                        $('#loadingContainer').hide();
                        $('#examContainer').fadeIn();
                        mostrarPregunta(0);
                    } else {
                        showErrorAlert('Error', 'El examen no tiene preguntas configuradas.');
                    }
                },
                error: function () {
                    showErrorAlert('Error', 'Fallo al cargar el examen.');
                }
            });
        }

        function mostrarPregunta(index) {
            let p = preguntas[index];
            $('#lblPreguntaActual').text(`Pregunta ${index + 1} de ${preguntas.length}`);
            $('#lblTextoPregunta').text(p.TextoPregunta);
            
            let htmlOpciones = '';
            let respGuardada = respuestasAlumno.find(r => r.IdPregunta === p.IdPregunta);
            
            p.Opciones.forEach(opt => {
                let selectedClass = (respGuardada && respGuardada.IdOpcion === opt.IdOpcion) ? 'option-selected' : 'btn-light border';
                htmlOpciones += `<button type="button" class="btn option-btn ${selectedClass}" onclick="seleccionarOpcion(this, ${p.IdPregunta}, ${opt.IdOpcion})">${opt.TextoOpcion}</button>`;
            });
            $('#opcionesContainer').html(htmlOpciones);

            // Control de botones
            $('#btnAnterior').prop('disabled', index === 0);
            
            if (index === preguntas.length - 1) {
                $('#btnSiguiente').hide();
                $('#btnFinalizar').show();
            } else {
                $('#btnSiguiente').show();
                $('#btnFinalizar').hide();
            }

            actualizarProgreso();
        }

        function seleccionarOpcion(btn, idPregunta, idOpcion) {
            $('.option-btn').removeClass('option-selected').addClass('btn-light border');
            $(btn).removeClass('btn-light border').addClass('option-selected');

            let indexResp = respuestasAlumno.findIndex(r => r.IdPregunta === idPregunta);
            if (indexResp >= 0) {
                respuestasAlumno[indexResp].IdOpcion = idOpcion;
            } else {
                respuestasAlumno.push({ IdPregunta: idPregunta, IdOpcion: idOpcion });
            }
        }

        $('#btnSiguiente').click(function () {
            if (validarRespuestaSeleccionada()) {
                indexActual++;
                mostrarPregunta(indexActual);
            }
        });

        $('#btnAnterior').click(function () {
            indexActual--;
            mostrarPregunta(indexActual);
        });

        $('#btnFinalizar').click(function () {
            if (validarRespuestaSeleccionada()) {
                Swal.fire({
                    title: '¿Finalizar Examen?',
                    text: "Una vez finalizado no podrás cambiar tus respuestas.",
                    icon: 'warning',
                    showCancelButton: true,
                    confirmButtonColor: '#198754',
                    cancelButtonColor: '#6c757d',
                    confirmButtonText: 'Sí, enviar respuestas'
                }).then((result) => {
                    if (result.isConfirmed) {
                        enviarExamen();
                    }
                });
            }
        });

        function validarRespuestaSeleccionada() {
            let pActual = preguntas[indexActual];
            if (!respuestasAlumno.find(r => r.IdPregunta === pActual.IdPregunta)) {
                showWarningAlert('Atención', 'Debes seleccionar una respuesta antes de continuar.');
                return false;
            }
            return true;
        }

        function actualizarProgreso() {
            let porcentaje = ((indexActual + 1) / preguntas.length) * 100;
            $('#progressBar').css('width', porcentaje + '%');
        }

        function enviarExamen() {
            let payload = {
                IdExamen: parseInt($('#<%= hdfIdExamen.ClientID %>').val()),
                IdAlumno: parseInt($('#<%= hdfIdAlumno.ClientID %>').val()),
                Respuestas: respuestasAlumno
            };

            $.ajax({
                url: 'api/Preguntas.ashx?action=post',
                type: 'POST',
                contentType: 'application/json',
                data: JSON.stringify(payload),
                success: function (res) {
                    if (res.success) {
                        window.location.href = 'RevisarExamen.aspx?id=' + res.idCalificacion;
                    } else {
                        showErrorAlert('Error', res.message || 'No se pudo guardar la calificación.');
                    }
                },
                error: function () {
                    showErrorAlert('Error', 'Error de comunicación con el servidor.');
                }
            });
        }
    </script>
</asp:Content>
