using System;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

namespace SistemaEvaluacionINEA.Services
{
    public class PdfGeneratorService
    {
        public byte[] GenerarReporteExamen(string nombreAlumno, string curp, string nombreExamen, decimal calificacionFinal, string detalleRespuestasHtml)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                using (PdfWriter writer = new PdfWriter(ms))
                {
                    using (PdfDocument pdf = new PdfDocument(writer))
                    {
                        Document document = new Document(pdf);
                        
                        // Encabezado
                        Paragraph title = new Paragraph("INSTITUTO NACIONAL PARA LA EDUCACIÓN DE LOS ADULTOS")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(16)
                            .SetBold();
                        document.Add(title);

                        Paragraph subtitle = new Paragraph("UNIDAD TAMAZUNCHALE - REPORTE DE RESULTADOS")
                            .SetTextAlignment(TextAlignment.CENTER)
                            .SetFontSize(12)
                            .SetMarginBottom(20);
                        document.Add(subtitle);

                        // Datos del alumno
                        document.Add(new Paragraph($"Alumno: {nombreAlumno}").SetBold());
                        document.Add(new Paragraph($"CURP: {curp}").SetMarginBottom(10));

                        // Datos del examen
                        document.Add(new Paragraph($"Examen: {nombreExamen}"));
                        document.Add(new Paragraph($"Fecha de Aplicación: {DateTime.Now.ToString("dd/MM/yyyy HH:mm")}"));
                        document.Add(new Paragraph($"Calificación Final: {calificacionFinal.ToString("0.00")}")
                            .SetBold()
                            .SetFontSize(14)
                            .SetMarginBottom(20));

                        // Leyenda institucional
                        document.Add(new Paragraph("Este documento representa un comprobante de la evaluación digital realizada por el alumno.")
                            .SetItalic()
                            .SetFontSize(10)
                            .SetTextAlignment(TextAlignment.JUSTIFIED));

                        // Nota: El detalle de las respuestas se podría renderizar en una tabla si es necesario,
                        // para efectos de este documento se omite el HTML crudo, y se muestra un texto de cierre.
                        
                        document.Close();
                    }
                }
                return ms.ToArray();
            }
        }
    }
}
